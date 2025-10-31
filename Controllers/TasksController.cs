using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniProjectManager.API.DTOs;
using MiniProjectManager.API.Services;
using System.Security.Claims;

namespace MiniProjectManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost("projects/{projectId}")]
        public async Task<IActionResult> CreateTask(int projectId, [FromBody] TaskDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            // Verify project belongs to user (simple check via service if extended)
            var task = await _taskService.CreateTaskAsync(dto, projectId);
            return CreatedAtAction(nameof(ToggleTask), new { taskId = task.Id }, task);
        }

        [HttpPut("{taskId}")]
        public async Task<IActionResult> ToggleTask(int taskId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var task = await _taskService.ToggleTaskAsync(taskId, userId);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpDelete("{taskId}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _taskService.DeleteTaskAsync(taskId, userId);
            return NoContent();
        }
    }
}