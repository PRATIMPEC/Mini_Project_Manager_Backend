using Microsoft.EntityFrameworkCore;
using MiniProjectManager.API.Data;
using MiniProjectManager.API.DTOs;
using MiniProjectManager.API.Models;

namespace MiniProjectManager.API.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;

        public ProjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetProjectsAsync(int userId)
        {
            var projects = await _context.Projects
                .Where(p => p.UserId == userId)
                .Include(p => p.Tasks)
                .Select(p => new ProjectResponseDto { Id = p.Id, Title = p.Title, Description = p.Description, CreatedAt = p.CreatedAt })
                .ToListAsync();
            return projects;
        }

        public async Task<ProjectResponseDto> CreateProjectAsync(ProjectDto dto, int userId)
        {
            var project = new Project { Title = dto.Title, Description = dto.Description, UserId = userId };
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return new ProjectResponseDto { Id = project.Id, Title = project.Title, Description = project.Description, CreatedAt = project.CreatedAt };
        }

        public async Task<ProjectResponseDto?> GetProjectAsync(int id, int userId)
        {
            var project = await _context.Projects
                .Where(p => p.Id == id && p.UserId == userId)
                .Include(p => p.Tasks)
                .Select(p => new ProjectResponseDto { Id = p.Id, Title = p.Title, Description = p.Description, CreatedAt = p.CreatedAt })
                .FirstOrDefaultAsync();
            return project;
        }

        public async Task DeleteProjectAsync(int id, int userId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }
    }
}