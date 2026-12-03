using BE.Models;

namespace BE.Services;

public interface IAdminService
{
    // Controller को Dashboard Stats डेटा देने का Method
    Task<AdminDashboardStatsDto> GetDashboardStatsAsync();
}
