using System.ComponentModel.DataAnnotations;

namespace TaskManagment.Api.DTOs.Projects
{
    public class UpdateProjectDto
    {
        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(100, ErrorMessage = "Project name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;

        public DateTime? Deadline { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(Planning|Active|Completed|Cancelled)$", ErrorMessage = "Status must be Planning, Active, Completed, or Cancelled")]
        public string Status { get; set; } = "Planning";
    }
}
