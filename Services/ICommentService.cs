using TaskManagment.Api.DTOs.Comments;

namespace TaskManagment.Api.Services
{
    public interface ICommentService
    {
        Task<List<CommentResponseDto>> GetCommentsByTaskIdAsync(int taskId);
        Task<CommentResponseDto?> CreateCommentAsync(int taskId, CreateCommentDto dto, int userId);
    }
}
