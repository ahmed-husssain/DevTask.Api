using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.Api.DTOs.Common;
using TaskManagment.Api.DTOs.Tasks;
using TaskManagment.Api.Services;

namespace TaskManagment.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet("tasks")]
        public async Task<ActionResult<PagedResult<TaskResponseDto>>> GetTasks(
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] string? sortBy,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _taskService.GetTasksAsync(status, priority, sortBy, page, pageSize);
            return Ok(result);
        }

        [HttpGet("tasks/{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetTask(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound(new { message = $"Task with ID {id} not found." });
            }

            return Ok(task);
        }

        [HttpPost("projects/{projectId}/tasks")]
        public async Task<ActionResult<TaskResponseDto>> CreateTask(int projectId, [FromBody] CreateTaskDto dto)
        {
            var created = await _taskService.CreateTaskAsync(projectId, dto);
            if (created == null)
            {
                return NotFound(new { message = $"Project with ID {projectId} not found." });
            }

            return CreatedAtAction(nameof(GetTask), new { id = created.Id }, created);
        }

        [HttpPut("tasks/{id}")]
        public async Task<ActionResult<TaskResponseDto>> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
        {
            var updated = await _taskService.UpdateTaskAsync(id, dto);
            if (updated == null)
            {
                return NotFound(new { message = $"Task with ID {id} not found." });
            }

            return Ok(updated);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("tasks/{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var deleted = await _taskService.DeleteTaskAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = $"Task with ID {id} not found." });
            }

            return Ok(new { message = "Task deleted successfully." });
        }
    }
}
