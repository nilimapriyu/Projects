namespace BE.Services.Export;

public interface IExportStrategy
{
    string EntityType { get; } // "users", "riders", "restaurants", "orders"
    Task<(byte[] FileBytes, string FileName)> GenerateCsvAsync();
}
