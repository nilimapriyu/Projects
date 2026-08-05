namespace BE.Common;

public static class Constants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Hotel = "Hotel";
        public const string User = "User";
        public const string DeliveryPartner = "DeliveryPartner";
    }

    public static class OrderStatuses
    {
        public const string Placed = "Placed";
        public const string Preparing = "Preparing";
        public const string OutForDelivery = "OutForDelivery";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";
    }

    public static class TokenSettings
    {
        public const int AccessTokenExpiryMinutes = 5;
        public const int RefreshTokenExpiryDays = 7;
    }

    public static class UploadSettings
    {
        public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
        public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    }
}
