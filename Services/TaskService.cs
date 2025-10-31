using Microsoft.EntityFrameworkCore;
using MiniProjectManager.API.Data;
using MiniProjectManager.API.DTOs;
using MiniProjectManager.API.Models;

namespace MiniProjectManager.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TaskResponseDto> CreateTaskAsync(TaskDto dto, int projectId)
        {
            var task = new TaskItem { Title = dto.Title, DueDate = dto.DueDate, ProjectId = projectId };
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return new TaskResponseDto { Id = task.Id, Title = task.Title, DueDate = task.DueDate, IsCompleted = task.IsCompleted, ProjectId = task.ProjectId };
        }

        public async Task<TaskResponseDto?> ToggleTaskAsync(int id, int userId)
        {
            var task = await _context.Tasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id && t.Project.UserId == userId);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                await _context.SaveChangesAsync();
                return new TaskResponseDto { Id = task.Id, Title = task.Title, DueDate = task.DueDate, IsCompleted = task.IsCompleted, ProjectId = task.ProjectId };
            }
            return null;
        }

        public async Task DeleteTaskAsync(int id, int userId)
        {
            var task = await _context.Tasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id && t.Project.UserId == userId);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }
}