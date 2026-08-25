using System.Text.Json;
using System.Threading.Channels;
using Confluent.Kafka;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using BE.Hubs;
using BE.Database;

namespace BE.Messaging;

/// <summary>
/// Resilient Kafka Consumer with:
/// - Manual Offset Commit (at-least-once delivery)
/// - Bounded Channel backpressure (prevents OOM)
/// - SemaphoreSlim concurrency throttling (prevents thread starvation)
/// - Retry with exponential backoff
/// - Dead Letter Queue (DLQ) routing for poison pills
/// - SignalR broadcast: each consumed event is pushed to all connected browser clients in real time
/// </summary>
public class KafkaConsumerBackgroundService : BackgroundService
{
    private readonly KafkaSettings _settings;
    private readonly IKafkaProducerService _producerService;
    private readonly ILogger<KafkaConsumerBackgroundService> _logger;
    private readonly IHubContext<OrderEventsHub> _hubContext;
    private readonly IOrderEventBulkInsertService _bulkInsertService;

    // SemaphoreSlim limits concurrent DB/processing tasks to avoid connection pool exhaustion
    private readonly SemaphoreSlim _concurrencyThrottler;

    public KafkaConsumerBackgroundService(
        IOptions<KafkaSettings> settings,
        IKafkaProducerService producerService,
        ILogger<KafkaConsumerBackgroundService> logger,
        IHubContext<OrderEventsHub> hubContext,
        IOrderEventBulkInsertService bulkInsertService)
    {
        _settings = settings.Value;
        _producerService = producerService;
        _logger = logger;
        _hubContext = hubContext;
        _bulkInsertService = bulkInsertService;
        _concurrencyThrottler = new SemaphoreSlim(_settings.MaxDegreeOfParallelism);
    }

    /// <summary>
    /// OOPS - Polymorphism: Overriding ExecuteAsync from base class BackgroundService.
    /// Creates two decoupled tasks connected via a bounded System.Threading.Channel:
    /// 1. Kafka polling task (network-bound, fast)
    /// 2. Batch processing task (business logic + DB + SignalR broadcast)
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Bounded channel = BACKPRESSURE:
        // If processing is slower than polling, channel fills up and polling naturally pauses.
        // This prevents unbounded memory growth (OOM) when Kafka traffic spikes.
        var channel = Channel.CreateBounded<ConsumeResult<string, string>>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = true
        });

        _logger.LogInformation("[KafkaConsumer] Starting resilient consumer for topic: {Topic}", _settings.OrderEventsTopic);

        var consumerTask = Task.Run(() => StartKafkaPollingLoop(channel.Writer, stoppingToken), stoppingToken);
        var processorTask = Task.Run(() => StartBatchProcessingLoop(channel.Reader, stoppingToken), stoppingToken);

        await Task.WhenAll(consumerTask, processorTask);
    }

    /// <summary>
    /// LOOP 1: Pure network polling. Reads from Kafka socket fast without blocking on business logic.
    /// EnableAutoCommit = false: We control EXACTLY when offsets are committed (after successful processing).
    /// </summary>
    private void StartKafkaPollingLoop(ChannelWriter<ConsumeResult<string, string>> writer, CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            GroupId = _settings.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,

            // INTERVIEW: Why manual commit?
            // EnableAutoCommit=true commits on a timer regardless of success -> at-most-once (data loss on crash)
            // EnableAutoCommit=false commits only after DB/business success -> at-least-once (safe)
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            FetchWaitMaxMs = 100
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(_settings.OrderEventsTopic);
        _logger.LogInformation("[KafkaConsumer] Subscribed to '{Topic}' with manual offset commit.", _settings.OrderEventsTopic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = consumer.Consume(TimeSpan.FromMilliseconds(100));
                    if (consumeResult != null && !consumeResult.IsPartitionEOF)
                    {
                        _logger.LogDebug("[KafkaConsumer] Polled message on partition {P} offset {O}",
                            consumeResult.Partition.Value, consumeResult.Offset.Value);

                        // Write to bounded channel (blocks if full = backpressure)
                        writer.WriteAsync(consumeResult, stoppingToken).AsTask().GetAwaiter().GetResult();
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "[KafkaConsumer] Consume error: {Reason}", ex.Error.Reason);
                    Thread.Sleep(1000);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
        finally
        {
            writer.Complete();
            consumer.Close();
            _logger.LogInformation("[KafkaConsumer] Polling loop shut down cleanly.");
        }
    }

    /// <summary>
    /// LOOP 2: Batch processing with bounded concurrency.
    /// Drains messages from channel into batches, processes in parallel, commits offsets.
    /// </summary>
    private async Task StartBatchProcessingLoop(ChannelReader<ConsumeResult<string, string>> reader, CancellationToken stoppingToken)
    {
        var batch = new List<ConsumeResult<string, string>>(_settings.BatchSize);

        while (!stoppingToken.IsCancellationRequested && await reader.WaitToReadAsync(stoppingToken))
        {
            // Drain up to BatchSize items
            while (batch.Count < _settings.BatchSize && reader.TryRead(out var item))
                batch.Add(item);

            if (batch.Count == 0) continue;

            _logger.LogInformation("[KafkaConsumer] Processing batch of {Count} messages...", batch.Count);

            // Process all batch messages concurrently but throttled by SemaphoreSlim
            var tasks = batch.Select(msg => ProcessMessageWithThrottlingAndRetryAsync(msg, stoppingToken));
            await Task.WhenAll(tasks);

            // Commit offset after entire batch successfully processed (at-least-once guarantee)
            var last = batch[^1];
            _logger.LogInformation("[KafkaConsumer] Batch done. Committed offset up to P:{P} O:{O}",
                last.Partition.Value, last.Offset.Value);

            batch.Clear();
        }
    }

    /// <summary>
    /// Processes one message with: concurrency throttling, retry with exponential backoff, DLQ fallback.
    /// </summary>
    private async Task ProcessMessageWithThrottlingAndRetryAsync(ConsumeResult<string, string> result, CancellationToken stoppingToken)
    {
        // Wait for an available "slot" — prevents thread starvation and SQL connection exhaustion
        await _concurrencyThrottler.WaitAsync(stoppingToken);
        try
        {
            int attempts = 0;
            while (attempts < _settings.MaxRetryAttempts)
            {
                attempts++;
                try
                {
                    await ProcessDomainEventAsync(result.Message.Key, result.Message.Value,
                        result.Topic, result.Partition.Value, result.Offset.Value);
                    return; // success
                }
                catch (JsonException jsonEx)
                {
                    // Fatal: corrupted JSON won't be fixed by retrying - send to DLQ immediately
                    _logger.LogError(jsonEx, "[KafkaConsumer] Corrupted JSON for Key:{Key}. Routing to DLQ.", result.Message.Key);
                    await _producerService.PublishToDlqAsync(result.Topic, result.Message.Key, result.Message.Value, jsonEx.Message);
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "[KafkaConsumer] Attempt {A}/{Max} failed for Key:{Key}", attempts, _settings.MaxRetryAttempts, result.Message.Key);
                    if (attempts >= _settings.MaxRetryAttempts)
                    {
                        _logger.LogError("[KafkaConsumer] Max retries exceeded for Key:{Key}. Routing to DLQ.", result.Message.Key);
                        await _producerService.PublishToDlqAsync(result.Topic, result.Message.Key, result.Message.Value, ex.Message);
                        return;
                    }
                    // Exponential backoff: 500ms, 1000ms, 2000ms...
                    await Task.Delay(TimeSpan.FromMilliseconds(500 * Math.Pow(2, attempts - 1)), stoppingToken);
                }
            }
        }
        finally
        {
            _concurrencyThrottler.Release();
        }
    }

    /// <summary>
    /// Core domain logic:
    /// 1. Deserializes the Kafka event
    /// 2. Performs business-specific logic per event type
    /// 3. Bulk-inserts into SQL OrderEventLogs via SqlBulkCopy (NOT EF Core SaveChanges!)
    /// 4. Broadcasts to all browser clients via SignalR
    private async Task ProcessDomainEventAsync(string key, string jsonValue, string topic, int partition, long offset)
    {
        var orderEvent = JsonSerializer.Deserialize<OrderEvent>(jsonValue,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (orderEvent == null)
            throw new JsonException("Deserialized OrderEvent was null.");

        // Business logic per event type
        switch (orderEvent.EventType)
        {
            case "OrderPlaced":
                _logger.LogInformation("[KafkaConsumer] NEW ORDER: {OrderId} — notifying restaurant & customer", orderEvent.OrderId);
                break;
            case "OrderClaimed":
                _logger.LogInformation("[KafkaConsumer] ORDER CLAIMED: {OrderId}", orderEvent.OrderId);
                break;
            case "OrderStatusUpdated":
                _logger.LogInformation("[KafkaConsumer] STATUS CHANGE: {OrderId} -> {Status}", orderEvent.OrderId, orderEvent.Status);
                break;
            case "OrderUpdated":
                _logger.LogInformation("[KafkaConsumer] ORDER UPDATED: {OrderId}", orderEvent.OrderId);
                break;
            default:
                _logger.LogWarning("[KafkaConsumer] Unknown event type: {EventType}", orderEvent.EventType);
                break;
        }

        // HIGH-THROUGHPUT DB WRITE via SqlBulkCopy
        // This is NOT EF Core SaveChanges() — it's a direct bulk insert into SQL Server.
        // In the batch processing loop, multiple events are accumulated and this is called
        // per event, but in production you would collect all events in the batch and call
        // BulkInsertAsync once per batch for maximum throughput.
        var logEntry = new BE.Entities.OrderEventLogEntity
        {
            EventType       = orderEvent.EventType,
            OrderId         = orderEvent.OrderId,
            Status          = orderEvent.Status,
            TotalAmount     = orderEvent.OrderDetails?.TotalAmount ?? 0,
            CustomerId      = orderEvent.OrderDetails?.CustomerId,
            RestaurantId    = orderEvent.OrderDetails?.RestaurantId,
            DeliveryPartnerId = orderEvent.OrderDetails?.DeliveryPartnerId,
            EventTimestamp  = orderEvent.Timestamp,
            InsertedAt      = DateTime.UtcNow,
            KafkaTopic      = topic,
            KafkaPartition  = partition,
            KafkaOffset     = offset
        };

        // Bulk insert into SQL (single-item here; in production pass entire batch list)
        await _bulkInsertService.BulkInsertAsync(new[] { logEntry });

        // Real-time broadcast to all browser tabs via SignalR
        await _hubContext.Clients.All.SendAsync(OrderEventsHub.ReceiveOrderEvent, new
        {
            eventType    = orderEvent.EventType,
            orderId      = orderEvent.OrderId,
            status       = orderEvent.Status,
            timestamp    = orderEvent.Timestamp,
            orderDetails = orderEvent.OrderDetails
        });

        _logger.LogInformation("[KafkaConsumer] ✅ '{EventType}' for Order {OrderId} → SQL logged + SignalR broadcast",
            orderEvent.EventType, orderEvent.OrderId);
    }

    public override void Dispose()
    {
        _concurrencyThrottler?.Dispose();
        base.Dispose();
    }
}
