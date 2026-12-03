using BE.Models;

namespace BE.Repositories;

public interface IAdminRepository
{
    // यह मेथड डेटाबेस से सारा जॉइन्ड डेटा फेच करके AdminDashboardStatsDto रिटर्न करेगा
    Task<AdminDashboardStatsDto> GetDashboardStatsAsync();
}
