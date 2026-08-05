namespace BE.Common;

public enum UserRole
{
    Admin,
    Hotel,
    User,
    DeliveryPartner
}

public enum OrderStatus
{
    Placed,
    Preparing,
    OutForDelivery,
    Delivered,
    Cancelled
}
