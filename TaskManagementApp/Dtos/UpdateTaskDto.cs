using System.ComponentModel.DataAnnotations;

namespace TaskManagementApp.Dtos
{
    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;


        [Required(ErrorMessage = "Assigned person is required.")]
        [MaxLength(100)]
        public string AssignedPerson { get; set; } = string.Empty;


        [Required(ErrorMessage = "Due date is required.")]
        public DateTime DueDate { get; set; }

        [Required]
        public Models.TaskStatus Status { get; set; }

    }
}
