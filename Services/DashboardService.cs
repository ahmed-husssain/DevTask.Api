using Microsoft.EntityFrameworkCore;
using TaskManagment.Api.Data;
using TaskManagment.Api.DTOs.Dashboard;

namespace TaskManagment.Api.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardResponseDto> GetDashboardStatsAsync()
        {
            var totalProjects = await _context.Projects.CountAsync();
            var activeProjects = await _context.Projects.CountAsync(p => p.Status == "Active");
            var completedProjects = await _context.Projects.CountAsync(p => p.Status == "Completed");

            var totalTasks = await _context.Tasks.CountAsync();
            var completedTasks = await _context.Tasks.CountAsync(t => t.Status == "Completed");
            var pendingTasks = await _context.Tasks.CountAsync(t => t.Status != "Completed");

            return new DashboardResponseDto
            {
                TotalProjects = totalProjects,
                ActiveProjects = activeProjects,
                CompletedProjects = completedProjects,
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                PendingTasks = pendingTasks
            };
        }
    }
}
