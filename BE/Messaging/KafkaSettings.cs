namespace BE.Messaging;

/// <summary>
/// OOPS Concept - Encapsulation:
/// Configuration settings for Kafka Broker, consumer group, topic routing, 
/// batch processing, Dead Letter Queue (DLQ), and cryptographic settings.
/// </summary>
public class KafkaSettings
{
    public string BootstrapServers { get; set; } = "localhost:9092";
    public string GroupId { get; set; } = "zwigy-backend-group";
    public string OrderEventsTopic { get; set; } = "zwigy-order-events";
    public string OrderEventsDlqTopic { get; set; } = "zwigy-order-events-dlq";
    
    // Batching & Concurrency Controls
    public int BatchSize { get; set; } = 10;
    public int BatchTimeoutMs { get; set; } = 1000;
    public int MaxDegreeOfParallelism { get; set; } = 4;
    public int MaxRetryAttempts { get; set; } = 3;
    
    // 256-bit (32 bytes) Base64 Encryption Key for payload security demonstration
    // Stored securely in real projects using Azure Key Vault / AWS Secrets Manager / Environment Variables
    public string EncryptionKeyBase64 { get; set; } = "MDEyMzQ1Njc4OWFiY2RlZjAxMjM0NTY3ODlhYmNkZWY=";
}
