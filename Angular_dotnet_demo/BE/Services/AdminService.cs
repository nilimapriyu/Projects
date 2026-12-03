using BE.Models;
using BE.Repositories;

namespace BE.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;

    public AdminService(IAdminRepository adminRepository)
    {
        _adminRepository = adminRepository;
    }

    public async Task<AdminDashboardStatsDto> GetDashboardStatsAsync()
    {
        return await _adminRepository.GetDashboardStatsAsync();
    }
}
