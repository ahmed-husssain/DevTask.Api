using System.ComponentModel.DataAnnotations;

namespace TaskManagment.Api.DTOs.Tasks
{
    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(150, ErrorMessage = "Title cannot exceed 150 characters")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; } = string.Empty;

        public int? AssignedTo { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High")]
        public string Priority { get; set; } = "Medium";

        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(Todo|InProgress|Completed)$", ErrorMessage = "Status must be Todo, InProgress, or Completed")]
        public string Status { get; set; } = "Todo";

        public DateTime? DueDate { get; set; }
    }
}
