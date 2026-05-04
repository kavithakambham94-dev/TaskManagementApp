using System.ComponentModel.DataAnnotations;

namespace TaskManagementApp.Dtos
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(100, ErrorMessage = "Assigned person cannot exceed 100 characters.")]
        public string AssignedPerson { get; set; } = string.Empty;

        [Required(ErrorMessage = "Due date is required.")]
        public DateTime DueDate { get; set; }
    }

}
