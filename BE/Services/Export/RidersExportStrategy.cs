using System.Text;
using BE.Common;
using BE.Repositories;

namespace BE.Services.Export;

public class RidersExportStrategy : IExportStrategy
{
    private readonly IUserRepository _userRepository;

    public string EntityType => "riders";

    public RidersExportStrategy(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<(byte[] FileBytes, string FileName)> GenerateCsvAsync()
    {
        var allUsers = await _userRepository.GetAllAsync();
        var riders = allUsers.Where(u => u.Role == UserRole.DeliveryPartner);

        var sb = new StringBuilder();
        // CSV Header
        sb.AppendLine("RiderId,Name,Email,Phone,VehicleNumber,IsAvailable");

        foreach (var rider in riders)
        {
            var profile = await _userRepository.GetDeliveryProfileAsync(rider.Id);

            var riderId = rider.Id;
            var name = CsvBuilder.Escape(rider.Name);
            var email = rider.Email;
            var phone = rider.PhoneNumber ?? "N/A";
            var vehicleNumber = CsvBuilder.Escape(profile?.VehicleNumber ?? "N/A");
            var isAvailable = profile != null && profile.IsAvailable ? "Yes" : "No";

            sb.AppendLine($"{riderId},{name},{email},{phone},{vehicleNumber},{isAvailable}");
        }

        // UTF-8 BOM so Excel opens special characters properly
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        var fileName = $"Zwigy_Riders_{DateTime.UtcNow:yyyyMMdd}.csv";

        return (bytes, fileName);
    }
}
