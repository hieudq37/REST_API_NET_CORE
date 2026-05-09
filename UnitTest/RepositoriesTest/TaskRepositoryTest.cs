using Learn_.Net.Data;
using Learn_.Net.Models;
using Learn_.Net.Repositories;
using Microsoft.EntityFrameworkCore;
using TaskModel = Learn_.Net.Models.Task;
using System;
using System.Collections.Generic;
using System.Text;

namespace Learn_.Net.Test.RepositoriesTest
{
    public class TaskRepositoryTest
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetAllAsync_ShouldReturnTasksByUserId()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category { Name = "Work" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            context.Tasks.AddRange(
                new TaskModel
                {
                    Title = "Task User 1",
                    Description = "Desc 1",
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = 1,
                    CategoryId = category.Id
                },
                new TaskModel
                {
                    Title = "Task User 2",
                    Description = "Desc 2",
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = 2,
                    CategoryId = category.Id
                }
            );

            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            var result = await repo.GetAllAsync(userId: 1, pageNumber: 1, pageSize: 10);

            // Assert
            Assert.Single(result);
            Assert.Equal("Task User 1", result[0].Title);
            Assert.Equal(1, result[0].UserId);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetAllAsync_ShouldReturnTasksWithCategory()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category { Name = "Study" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            context.Tasks.Add(new TaskModel
            {
                Title = "Learn EF Core",
                Description = "Test Include",
                DueDate = DateTime.Now,
                IsCompleted = false,
                UserId = 1,
                CategoryId = category.Id
            });

            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            var result = await repo.GetAllAsync(userId: 1, pageNumber: 1, pageSize: 10);

            // Assert
            Assert.Single(result);
            Assert.NotNull(result[0].Category);
            Assert.Equal("Study", result[0].Category!.Name);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetAllAsync_ShouldApplyPaging()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category { Name = "Work" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            for (int i = 1; i <= 5; i++)
            {
                context.Tasks.Add(new TaskModel
                {
                    Title = $"Task {i}",
                    Description = $"Desc {i}",
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = 1,
                    CategoryId = category.Id
                });
            }

            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            var result = await repo.GetAllAsync(userId: 1, pageNumber: 2, pageSize: 2);

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetAllAsync_ShouldOrderByIdDescending()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category { Name = "Work" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            context.Tasks.AddRange(
                new TaskModel
                {
                    Title = "Old Task",
                    Description = "Desc",
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = 1,
                    CategoryId = category.Id
                },
                new TaskModel
                {
                    Title = "New Task",
                    Description = "Desc",
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = 1,
                    CategoryId = category.Id
                }
            );

            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            var result = await repo.GetAllAsync(userId: 1, pageNumber: 1, pageSize: 10);

            // Assert
            Assert.Equal("New Task", result[0].Title);
            Assert.Equal("Old Task", result[1].Title);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetByIdAsync_WhenTaskExists_ShouldReturnTask()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category { Name = "Work" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var task = new TaskModel
            {
                Title = "Test Task",
                Description = "Desc",
                DueDate = DateTime.Now,
                IsCompleted = false,
                UserId = 1,
                CategoryId = category.Id
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            var result = await repo.GetByIdAsync(task.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result!.Title);
            Assert.NotNull(result.Category);
            Assert.Equal("Work", result.Category!.Name);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetByIdAsync_WhenTaskNotExists_ShouldReturnNull()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new TaskRepository(context);

            // Act
            var result = await repo.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async System.Threading.Tasks.Task AddAsync_ShouldAddTask()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category { Name = "Work" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            var task = new TaskModel
            {
                Title = "New Task",
                Description = "Desc",
                DueDate = DateTime.Now,
                IsCompleted = false,
                UserId = 1,
                CategoryId = category.Id
            };

            // Act
            await repo.AddAsync(task);

            // Assert
            var result = await context.Tasks.FirstOrDefaultAsync(x => x.Title == "New Task");

            Assert.NotNull(result);
            Assert.Equal(1, result!.UserId);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateAsync_ShouldUpdateTask()
        {
            // Arrange
            var context = GetDbContext();

            var task = new TaskModel
            {
                Title = "Old Title",
                Description = "Old Desc",
                DueDate = DateTime.Now,
                IsCompleted = false,
                UserId = 1
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            task.Title = "New Title";
            task.Description = "New Desc";

            await repo.UpdateAsync(task);

            // Assert
            var result = await context.Tasks.FirstOrDefaultAsync(x => x.Id == task.Id);

            Assert.NotNull(result);
            Assert.Equal("New Title", result!.Title);
            Assert.Equal("New Desc", result!.Description);
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteAsync_ShouldRemoveTask()
        {
            // Arrange
            var context = GetDbContext();

            var task = new TaskModel
            {
                Title = "Delete Me",
                Description = "Desc",
                DueDate = DateTime.Now,
                IsCompleted = false,
                UserId = 1
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            await repo.DeleteAsync(task);

            // Assert
            var result = await context.Tasks.FirstOrDefaultAsync(x => x.Id == task.Id);

            Assert.Null(result);
        }

        [Fact]
        public async System.Threading.Tasks.Task QuickUpdateAsync_ShouldUpdateStatusAndDueDate()
        {
            // Arrange
            var context = GetDbContext();

            var oldDueDate = DateTime.Now;
            var newDueDate = DateTime.Now.AddDays(3);

            var task = new TaskModel
            {
                Title = "Quick Update Task",
                Description = "Desc",
                DueDate = oldDueDate,
                IsCompleted = false,
                UserId = 1
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            task.IsCompleted = true;
            task.DueDate = newDueDate;
            task.ReasonUpdate = "Change deadline";

            await repo.QuickUpdateAsync(task);

            // Assert
            var result = await context.Tasks.FirstOrDefaultAsync(x => x.Id == task.Id);

            Assert.NotNull(result);
            Assert.True(result!.IsCompleted);
            Assert.Equal(newDueDate, result.DueDate);
            Assert.Equal("Change deadline", result.ReasonUpdate);
        }

        [Fact]
        public async System.Threading.Tasks.Task CountAsync_ShouldReturnTotalTasksByUserId()
        {
            // Arrange
            var context = GetDbContext();

            context.Tasks.AddRange(
                new TaskModel
                {
                    Title = "Task 1",
                    Description = "Desc",
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = 1
                },
                new TaskModel
                {
                    Title = "Task 2",
                    Description = "Desc",
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = 1
                },
                new TaskModel
                {
                    Title = "Task 3",
                    Description = "Desc",
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = 2
                }
            );

            await context.SaveChangesAsync();

            var repo = new TaskRepository(context);

            // Act
            var result = await repo.CountAsync(userId: 1);

            // Assert
            Assert.Equal(2, result);
        }

    }
}
