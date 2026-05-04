using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementApp.Data;
using TaskManagementApp.Dtos;
using TaskManagementApp.Models;
using TaskManagementApp.Services;
using Xunit;

namespace TaskManagementApp.Tests
{
    public class TaskServiceTests
    {
        private ApplicationDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                 .UseInMemoryDatabase(Guid.NewGuid().ToString())
                 .Options;
            return new ApplicationDbContext(options);
        }

        // -------CREATE----------

        [Fact]
        public async Task CreateTask_WithValidData_ShouldReturnCreatedTask()
        {
            //Arrange
            using var context = CreateInMemoryContext();
            var service = new TaskService(context);
            var dto = new CreateTaskDto
            {
                Title = "Fix Bugs",
                AssignedPerson = "John",
                DueDate = DateTime.UtcNow.AddDays(5)
            };

            //Act
            var result = await service.CreateTaskAsync(dto);

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Fix Bugs", result.Title);
            Assert.Equal("John", result.AssignedPerson);
            Assert.Equal("New", result.Status);
        }

        [Fact]
        public async Task CreateTask_WithPastDueDate_ShouldThrowArgumentException()
        {
            //Arrange
            using var context = CreateInMemoryContext();
            var service = new TaskService(context);
            var dto = new CreateTaskDto
            {
                Title = "Old Task",
                AssignedPerson = "Bob",
                DueDate = DateTime.UtcNow.AddDays(-1)  //PAST DATE
            };

            //Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateTaskAsync(dto));

        }

        [Fact]
        public async Task CreateTask_WithTodayDueDate_ShouldThrowArgumentException()
        {
            //Arrange
            using var context = CreateInMemoryContext();
            var service = new TaskService(context);
            var dto = new CreateTaskDto
            {
                Title = "Same Day Task",
                AssignedPerson = "David",
                DueDate = DateTime.UtcNow.Date  //Today date
            };

            //Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateTaskAsync(dto));

        }

        //---GET------


        [Fact]
        public async Task GetAllTasks_WhenTasksExist_ShouldReturnAll()
        {
            //Arrange
            using var context = CreateInMemoryContext();
            context.Tasks.AddRange(
                new TaskItem { Title = "Task1", AssignedPerson = "John", DueDate = DateTime.UtcNow.AddDays(3), Status = TaskManagementApp.Models.TaskStatus.New, CreatedAt = DateTime.UtcNow },
                new TaskItem { Title = "Task2", AssignedPerson = "Bob", DueDate = DateTime.UtcNow.AddDays(7), Status = TaskManagementApp.Models.TaskStatus.InProgress, CreatedAt = DateTime.UtcNow }
                );
            await context.SaveChangesAsync();

            var service = new TaskService(context);

            //Act
            var tasks = (await service.GetAllTasksAsync()).ToList();

            //Assert
            Assert.Equal(2, tasks.Count);

        }

        [Fact]
        public async Task GetTaskById_WithValidId_ShouldReturnTask()
        {
            //Arrange
            using var context = CreateInMemoryContext();

            var task = new TaskItem { Title = "Test1", AssignedPerson = "Sam", DueDate = DateTime.UtcNow.AddDays(4), Status = TaskManagementApp.Models.TaskStatus.New, CreatedAt = DateTime.UtcNow };
               context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var service = new TaskService(context);

            //Act
            var result = await service.GetTaskByIdAsync(task.Id);

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Test1", result.Title);

        }

        [Fact]
        public async Task GetTaskById_WithInValidId_ShouldReturnNull()
        {
            //Arrange
            using var context = CreateInMemoryContext();

            var service = new TaskService(context);

            //Act
            var result = await service.GetTaskByIdAsync(99);

            //Assert
            Assert.Null(result);
        }


        //----Update----------------

        [Fact]
        public async Task UpdateTask_WithValidData_ShouldReturnUpdateTask()
        {
            //Arrange
            using var context = CreateInMemoryContext();

            var task = new TaskItem { Title = "Old Title", AssignedPerson = "Olivia", DueDate = DateTime.UtcNow.AddDays(2), Status = TaskManagementApp.Models.TaskStatus.New, CreatedAt = DateTime.UtcNow };
            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var service = new TaskService(context);
            var dto = new UpdateTaskDto
            {
                Title = "New Title",
                AssignedPerson = "Olivia",
                DueDate = DateTime.UtcNow.AddDays(10),
                Status = TaskManagementApp.Models.TaskStatus.InProgress
            };

            //Act
            var result = await service.UpdateTaskAsync(task.Id, dto);

            //Assert
            Assert.NotNull(result);
            Assert.Equal("New Title", result.Title);
            Assert.Equal("InProgress", result.Status);

        }


        [Fact]
        public async Task UpdateTask_WithInValidId_ShouldReturnNull()
        {
            //Arrange
            using var context = CreateInMemoryContext();
            var service = new TaskService(context);
            var dto = new UpdateTaskDto { Title = "SomeX", AssignedPerson = "SomeY", DueDate = DateTime.UtcNow.AddDays(5), Status = TaskManagementApp.Models.TaskStatus.New};


            //Act
            var result = await service.UpdateTaskAsync(99, dto);

            //Assert
            Assert.Null(result);
        }

        //---Delete---------------

        [Fact]
        public async Task DeleteTask_WithValidId_ShouldReturnTrue()
        {
            //Arrange
            using var context = CreateInMemoryContext();

            var task = new TaskItem { Title = "DeleteTask", AssignedPerson = "Noah", DueDate = DateTime.UtcNow.AddDays(3), Status = TaskManagementApp.Models.TaskStatus.New, CreatedAt = DateTime.UtcNow };
            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var service = new TaskService(context);

            //Act
            var result = await service.DeleteTaskAsync(task.Id);

            //Assert
            Assert.True(result);
            Assert.Equal(0, context.Tasks.Count());
        }


        [Fact]
        public async Task DeleteTask_WithInValidId_ShouldReturnFalse()
        {
            //Arrange
            using var context = CreateInMemoryContext();
            var service = new TaskService(context);

            //Act
            var result = await service.DeleteTaskAsync(99);

            //Assert
            Assert.False(result);
            Assert.Equal(0, context.Tasks.Count());
        }

        }

    }

