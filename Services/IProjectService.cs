using TaskManagment.Api.DTOs.Common;
using TaskManagment.Api.DTOs.Projects;

namespace TaskManagment.Api.Services
{
    public interface IProjectService
    {
        Task<PagedResult<ProjectResponseDto>> GetProjectsAsync(int page = 1, int pageSize = 10);
        Task<ProjectResponseDto?> GetProjectByIdAsync(int id);
        Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto dto, int userId);
        Task<ProjectResponseDto?> UpdateProjectAsync(int id, UpdateProjectDto dto);
        Task<bool> DeleteProjectAsync(int id);
    }
}
