using BE.Models;

namespace BE.Messaging;

/// <summary>
/// INTERVIEW TOPIC: 2. OOPS ABSTRACTION & POLYMORPHISM
/// Defines the contract for publishing domain events and Dead Letter Queue messages.
/// By injecting this interface, caller classes (OrderService) depend on abstraction, not concrete implementation.
/// </summary>
public interface IKafkaProducerService
{
    Task PublishOrderEventAsync(string eventType, OrderDto order);
    Task PublishToDlqAsync(string originalTopic, string rawMessageKey, string rawMessageValue, string exceptionReason);
}
