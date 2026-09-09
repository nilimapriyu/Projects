using BE.Models;
using BE.Repositories;

namespace BE.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;

    // Repository को Constructor Injection के ज़रिए Inject कर रहे हैं
    public AdminService(IAdminRepository adminRepository)
    {
        _adminRepository = adminRepository;
    }

    public async Task<AdminDashboardStatsDto> GetDashboardStatsAsync()
    {
        // Repository से डेटाबेस का Multi-Table Data मँगाकर रिटर्न कर रहे हैं
        return await _adminRepository.GetDashboardStatsAsync();
    }
}
