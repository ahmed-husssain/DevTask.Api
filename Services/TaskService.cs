using Microsoft.EntityFrameworkCore;
using TaskManagment.Api.Data;
using TaskManagment.Api.DTOs.Common;
using TaskManagment.Api.DTOs.Tasks;
using TaskManagment.Api.Models;

namespace TaskManagment.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<TaskResponseDto>> GetTasksAsync(
            string? status = null,
            string? priority = null,
            string? sortBy = null,
            int page = 1,
            int pageSize = 10)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 50 ? 10 : pageSize;

            var query = _context.Tasks.AsNoTracking();

            // Filtering
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(t => t.Status.ToLower() == status.Trim().ToLower());
            }

            if (!string.IsNullOrWhiteSpace(priority))
            {
                query = query.Where(t => t.Priority.ToLower() == priority.Trim().ToLower());
            }

            // Sorting
            query = sortBy?.ToLower() switch
            {
                "duedate" => query.OrderBy(t => t.DueDate),
                "duedatedesc" => query.OrderByDescending(t => t.DueDate),
                "title" => query.OrderBy(t => t.Title),
                "priority" => query.OrderBy(t => t.Priority),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            var totalItems = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TaskResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    ProjectId = t.ProjectId,
                    ProjectName = t.Project != null ? t.Project.Name : string.Empty,
                    AssignedTo = t.AssignedTo,
                    AssigneeName = t.Assignee != null ? t.Assignee.Name : null,
                    Priority = t.Priority,
                    Status = t.Status,
                    DueDate = t.DueDate,
                    CreatedAt = t.CreatedAt,
                    TotalComments = t.Comments.Count
                })
                .ToListAsync();

            return new PagedResult<TaskResponseDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };
        }

        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            return await _context.Tasks
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TaskResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    ProjectId = t.ProjectId,
                    ProjectName = t.Project != null ? t.Project.Name : string.Empty,
                    AssignedTo = t.AssignedTo,
                    AssigneeName = t.Assignee != null ? t.Assignee.Name : null,
                    Priority = t.Priority,
                    Status = t.Status,
                    DueDate = t.DueDate,
                    CreatedAt = t.CreatedAt,
                    TotalComments = t.Comments.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<TaskResponseDto?> CreateTaskAsync(int projectId, CreateTaskDto dto)
        {
            // Verify project exists
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == projectId);
            if (!projectExists)
            {
                return null;
            }

            // Verify assignee if provided
            if (dto.AssignedTo.HasValue)
            {
                var userExists = await _context.Users.AnyAsync(u => u.Id == dto.AssignedTo.Value);
                if (!userExists)
                {
                    dto.AssignedTo = null;
                }
            }

            var taskItem = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                ProjectId = projectId,
                AssignedTo = dto.AssignedTo,
                Priority = dto.Priority,
                Status = "Todo",
                DueDate = dto.DueDate,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(taskItem);
            await _context.SaveChangesAsync();

            return (await GetTaskByIdAsync(taskItem.Id))!;
        }

        public async Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem == null)
            {
                return null;
            }

            // Verify assignee if provided
            if (dto.AssignedTo.HasValue)
            {
                var userExists = await _context.Users.AnyAsync(u => u.Id == dto.AssignedTo.Value);
                if (!userExists)
                {
                    dto.AssignedTo = null;
                }
            }

            taskItem.Title = dto.Title;
            taskItem.Description = dto.Description;
            taskItem.AssignedTo = dto.AssignedTo;
            taskItem.Priority = dto.Priority;
            taskItem.Status = dto.Status;
            taskItem.DueDate = dto.DueDate;

            await _context.SaveChangesAsync();

            return await GetTaskByIdAsync(id);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem == null)
            {
                return false;
            }

            _context.Tasks.Remove(taskItem);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
