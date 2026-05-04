using System.ComponentModel.DataAnnotations;

namespace TaskManagementApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string AssignedPerson { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.New;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }


}
