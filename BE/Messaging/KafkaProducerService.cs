using System.Text.Json;
using BE.Models;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace BE.Messaging;

/// <summary>
/// INTERVIEW TOPIC: 3. KAFKA PRODUCER, 4. CONCURRENCY, 7. ENCRYPTION
/// High-throughput singleton Kafka Producer.
/// 
/// Key Architectures:
/// 1. Singleton Lifecycle: A single Producer instance is thread-safe and should be shared across the entire app.
/// 2. Partition Key Hashing: Message Key (OrderId) ensures strict per-order event ordering.
/// 3. Resilient Error Handling: Distinguishes between ProduceException and general Exceptions.
/// 4. Dead Letter Queue (DLQ): Sends poison-pill/unrecoverable messages to a dedicated DLQ topic.
/// </summary>
public class KafkaProducerService : IKafkaProducerService, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaSettings _settings;
    private readonly ILogger<KafkaProducerService> _logger;

    public KafkaProducerService(IOptions<KafkaSettings> settings, ILogger<KafkaProducerService> logger)
    {
        _settings = settings.Value;
        _logger = logger;

        // Producer Configuration optimized for High Volume & Reliability
        var config = new ProducerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            MessageTimeoutMs = 5000,             // Fail fast if broker is unreachable
            Acks = Acks.All,                     // Ensures all in-sync replicas acknowledge (zero data loss)
            EnableIdempotence = true,            // Exactly-once semantics per producer session (prevents duplicates)
            CompressionType = CompressionType.Snappy, // Snappy compression reduces network bandwidth by ~60%
            LingerMs = 20,                       // Micro-batching: wait up to 20ms to batch messages for high throughput
            BatchSize = 32 * 1024                // 32 KB producer buffer batch size
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    /// <summary>
    /// Publishes domain order events to the main order events topic.
    /// Key = OrderId (Ensures partition affinity - all updates for Order X go to the same partition).
    /// </summary>
    public async Task PublishOrderEventAsync(string eventType, OrderDto order)
    {
        var orderEvent = new OrderEvent(
            eventType,
            order.Id,
            order.Status.ToString(),
            DateTime.UtcNow,
            order
        );

        var serializedEvent = JsonSerializer.Serialize(orderEvent);

        try
        {
            var message = new Message<string, string>
            {
                Key = order.Id.ToString(), // Ensures all updates for the same order land on the same partition
                Value = serializedEvent
            };

            _logger.LogInformation("[KafkaProducer] Publishing event '{EventType}' for Order ID: {OrderId}", eventType, order.Id);

            var result = await _producer.ProduceAsync(_settings.OrderEventsTopic, message);

            _logger.LogInformation("[KafkaProducer] Event '{EventType}' published successfully to partition {Partition} at offset {Offset}", 
                eventType, result.Partition.Value, result.Offset.Value);
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError(ex, "[KafkaProducer] Delivery failure for event '{EventType}' on Order ID: {OrderId}. Error: {Reason}", 
                eventType, order.Id, ex.Error.Reason);
            throw; // Re-throw or send to local fallback table / Outbox table
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[KafkaProducer] Unexpected error publishing event '{EventType}' for Order ID: {OrderId}", 
                eventType, order.Id);
            throw;
        }
    }

    /// <summary>
    /// Dead Letter Queue (DLQ) Publisher:
    /// When a consumer repeatedly fails to process a corrupted or fatal message, 
    /// it forwards the poison message to this DLQ topic to avoid blocking partition consumption.
    /// </summary>
    public async Task PublishToDlqAsync(string originalTopic, string rawMessageKey, string rawMessageValue, string exceptionReason)
    {
        try
        {
            var dlqPayload = JsonSerializer.Serialize(new
            {
                OriginalTopic = originalTopic,
                FailedAt = DateTime.UtcNow,
                Reason = exceptionReason,
                Key = rawMessageKey,
                RawValue = rawMessageValue
            });

            var message = new Message<string, string>
            {
                Key = rawMessageKey,
                Value = dlqPayload
            };

            await _producer.ProduceAsync(_settings.OrderEventsDlqTopic, message);
            _logger.LogWarning("[KafkaProducer] Message routed to DLQ topic '{DlqTopic}' for Key: {Key}", _settings.OrderEventsDlqTopic, rawMessageKey);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "[KafkaProducer] CRITICAL: Failed to publish message to DLQ topic '{DlqTopic}'", _settings.OrderEventsDlqTopic);
        }
    }

    public void Dispose()
    {
        // Flush remaining buffered messages before process termination (max 10 sec)
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
    }
}
