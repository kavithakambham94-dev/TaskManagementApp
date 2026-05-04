using TaskManagementApp.Data;
using TaskManagementApp.Dtos;
using TaskManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace TaskManagementApp.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync()
        {
            var tasks = await _context.Tasks.OrderByDescending(t => t.CreatedAt).ToListAsync();
            return tasks.Select(MapToDto);

        }

        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            return task is null ? null : MapToDto(task);
        }

        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto)
        {
            if (dto.DueDate.Date <= DateTime.UtcNow.Date)
                throw new ArgumentException("Due date must be a future date..");

            var task = new TaskItem
            {
                Title = dto.Title.Trim(),
                AssignedPerson = dto.AssignedPerson.Trim(),
                DueDate = dto.DueDate,
                Status = Models.TaskStatus.New,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return MapToDto(task);
        }


        public async Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task is null) return null;

            if (dto.DueDate.Date <= DateTime.UtcNow.Date)
                throw new ArgumentException("Due Date must be a future date..");

            task.Title = dto.Title.Trim();
            task.AssignedPerson = dto.AssignedPerson.Trim();
            task.DueDate = dto.DueDate;
            task.Status = dto.Status;

            await _context.SaveChangesAsync();
            return MapToDto(task);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task is null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;

        }

        private static TaskResponseDto MapToDto(TaskItem task) => new()
        {
            Id = task.Id,
            Title = task.Title,
            AssignedPerson = task.AssignedPerson,
            DueDate = task.DueDate,
            Status = task.Status.ToString(),
            CreatedAt = task.CreatedAt
        };

    }


}
