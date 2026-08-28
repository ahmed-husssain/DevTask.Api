using Microsoft.EntityFrameworkCore;
using TaskManagment.Api.Data;
using TaskManagment.Api.DTOs.Common;
using TaskManagment.Api.DTOs.Projects;
using TaskManagment.Api.Models;

namespace TaskManagment.Api.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;

        public ProjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ProjectResponseDto>> GetProjectsAsync(int page = 1, int pageSize = 10)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 50 ? 10 : pageSize;

            var query = _context.Projects.AsNoTracking();
            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProjectResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CreatedBy = p.CreatedBy,
                    CreatorName = p.Creator != null ? p.Creator.Name : "System",
                    CreatedAt = p.CreatedAt,
                    Deadline = p.Deadline,
                    Status = p.Status,
                    TotalTasks = p.Tasks.Count
                })
                .ToListAsync();

            return new PagedResult<ProjectResponseDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };
        }

        public async Task<ProjectResponseDto?> GetProjectByIdAsync(int id)
        {
            return await _context.Projects
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProjectResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CreatedBy = p.CreatedBy,
                    CreatorName = p.Creator != null ? p.Creator.Name : "System",
                    CreatedAt = p.CreatedAt,
                    Deadline = p.Deadline,
                    Status = p.Status,
                    TotalTasks = p.Tasks.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto dto, int userId)
        {
            // Ensure at least one valid user exists if database is completely empty
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                var defaultUser = await _context.Users.FirstOrDefaultAsync();
                if (defaultUser == null)
                {
                    defaultUser = new User
                    {
                        Name = "Admin",
                        Email = "admin@devtask.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                        Role = "Admin",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Users.Add(defaultUser);
                    await _context.SaveChangesAsync();
                }
                userId = defaultUser.Id;
            }

            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                Deadline = dto.Deadline,
                Status = "Planning"
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return (await GetProjectByIdAsync(project.Id))!;
        }

        public async Task<ProjectResponseDto?> UpdateProjectAsync(int id, UpdateProjectDto dto)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return null;
            }

            project.Name = dto.Name;
            project.Description = dto.Description;
            project.Deadline = dto.Deadline;
            project.Status = dto.Status;

            await _context.SaveChangesAsync();

            return await GetProjectByIdAsync(id);
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return false;
            }

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
