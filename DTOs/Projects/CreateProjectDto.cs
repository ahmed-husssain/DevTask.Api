using System.ComponentModel.DataAnnotations;

namespace TaskManagment.Api.DTOs.Projects
{
    public class CreateProjectDto
    {
        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(100, ErrorMessage = "Project name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;

        public DateTime? Deadline { get; set; }
    }
}
