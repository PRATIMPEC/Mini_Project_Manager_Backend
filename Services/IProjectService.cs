using MiniProjectManager.API.DTOs;
using MiniProjectManager.API.Models;

namespace MiniProjectManager.API.Services
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectResponseDto>> GetProjectsAsync(int userId);
        Task<ProjectResponseDto> CreateProjectAsync(ProjectDto dto, int userId);
        Task<ProjectResponseDto?> GetProjectAsync(int id, int userId);
        Task DeleteProjectAsync(int id, int userId);
    }
}