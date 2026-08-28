using TaskManagment.Api.DTOs.Dashboard;

namespace TaskManagment.Api.Services
{
    public interface IDashboardService
    {
        Task<DashboardResponseDto> GetDashboardStatsAsync();
    }
}
