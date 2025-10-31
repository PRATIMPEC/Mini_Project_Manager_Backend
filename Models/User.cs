using System.ComponentModel.DataAnnotations;

namespace MiniProjectManager.API.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty; // In production, hash this
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}