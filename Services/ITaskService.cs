using MiniProjectManager.API.DTOs;
using MiniProjectManager.API.Models;

namespace MiniProjectManager.API.Services
{
    public interface ITaskService
    {
        Task<TaskResponseDto> CreateTaskAsync(TaskDto dto, int projectId);
        Task<TaskResponseDto?> ToggleTaskAsync(int id, int userId);
        Task DeleteTaskAsync(int id, int userId);
    }
}