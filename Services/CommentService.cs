using Microsoft.EntityFrameworkCore;
using TaskManagment.Api.Data;
using TaskManagment.Api.DTOs.Comments;
using TaskManagment.Api.Models;

namespace TaskManagment.Api.Services
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;

        public CommentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CommentResponseDto>> GetCommentsByTaskIdAsync(int taskId)
        {
            return await _context.Comments
                .AsNoTracking()
                .Where(c => c.TaskId == taskId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentResponseDto
                {
                    Id = c.Id,
                    TaskId = c.TaskId,
                    UserId = c.UserId,
                    UserName = c.User != null ? c.User.Name : "User",
                    Message = c.Message,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<CommentResponseDto?> CreateCommentAsync(int taskId, CreateCommentDto dto, int userId)
        {
            // Verify task exists
            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == taskId);
            if (!taskExists)
            {
                return null;
            }

            // Ensure valid user
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                var defaultUser = await _context.Users.FirstOrDefaultAsync();
                if (defaultUser != null)
                {
                    userId = defaultUser.Id;
                }
            }

            var comment = new Comment
            {
                TaskId = taskId,
                UserId = userId,
                Message = dto.Message,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return await _context.Comments
                .AsNoTracking()
                .Where(c => c.Id == comment.Id)
                .Select(c => new CommentResponseDto
                {
                    Id = c.Id,
                    TaskId = c.TaskId,
                    UserId = c.UserId,
                    UserName = c.User != null ? c.User.Name : "User",
                    Message = c.Message,
                    CreatedAt = c.CreatedAt
                })
                .FirstOrDefaultAsync();
        }
    }
}
