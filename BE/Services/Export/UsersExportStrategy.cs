using System.Text;
using BE.Common;
using BE.Repositories;
using BE.Services.Export;

namespace BE.Services.Export;

public class UsersExportStrategy : IExportStrategy
{
    private readonly IUserRepository _userRepo;
    public string EntityType => "users";

    // UsersExportStrategy.cs mein yeh constructor add karein:
    public UsersExportStrategy(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }
    public async Task<(byte[] FileBytes, string FileName)> GenerateCsvAsync()
    {
        var users = await _userRepo.GetAllAsync();
        var sb = new StringBuilder();
        sb.AppendLine("UserId,Name,Email,Role,PhoneNumber,CreatedAt");
        foreach (var u in users)
        {
            sb.AppendLine($"{u.Id},{CsvBuilder.Escape(u.Name)},{u.Email},{u.Role},{u.PhoneNumber},{u.CreatedAt:yyyy-MM-dd}");
        }
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return (bytes, $"Users_Export_{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}
