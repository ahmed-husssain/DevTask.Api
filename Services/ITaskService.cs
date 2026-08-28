using TaskManagment.Api.DTOs.Common;
using TaskManagment.Api.DTOs.Tasks;

namespace TaskManagment.Api.Services
{
    public interface ITaskService
    {
        Task<PagedResult<TaskResponseDto>> GetTasksAsync(
            string? status = null,
            string? priority = null,
            string? sortBy = null,
            int page = 1,
            int pageSize = 10);

        Task<TaskResponseDto?> GetTaskByIdAsync(int id);
        Task<TaskResponseDto?> CreateTaskAsync(int projectId, CreateTaskDto dto);
        Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto dto);
        Task<bool> DeleteTaskAsync(int id);
    }
}
