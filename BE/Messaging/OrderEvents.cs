using BE.Models;

namespace BE.Messaging;

public record OrderEvent(
    string EventType,
    Guid OrderId,
    string Status,
    DateTime Timestamp,
    OrderDto OrderDetails
);
