using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.Api.DTOs.Comments;
using TaskManagment.Api.Services;

namespace TaskManagment.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/tasks/{taskId}/comments")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CommentResponseDto>>> GetComments(int taskId)
        {
            var comments = await _commentService.GetCommentsByTaskIdAsync(taskId);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<ActionResult<CommentResponseDto>> CreateComment(int taskId, [FromBody] CreateCommentDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userId = int.TryParse(userIdClaim, out var id) ? id : 1;

            var created = await _commentService.CreateCommentAsync(taskId, dto, userId);
            if (created == null)
            {
                return NotFound(new { message = $"Task with ID {taskId} not found." });
            }

            return StatusCode(StatusCodes.Status201Created, created);
        }
    }
}
