using System.ComponentModel.DataAnnotations;

namespace TaskManagment.Api.DTOs.Comments
{
    public class CreateCommentDto
    {
        [Required(ErrorMessage = "Message is required")]
        [MaxLength(1000, ErrorMessage = "Message cannot exceed 1000 characters")]
        public string Message { get; set; } = string.Empty;
    }
}
