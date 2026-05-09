using Learn_.Net.Data;
using Learn_.Net.Models;
using Learn_.Net.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Task = System.Threading.Tasks.Task;

namespace Learn_.Net.Test.RepositoriesTest
{
    public class CategoryRepositoryTest
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllCategories()
        {
            // Arrange
            var context = GetDbContext();

            context.Categories.AddRange(
                new Category { Name = "Work" },
                new Category { Name = "Study" }
            );

            await context.SaveChangesAsync();

            var repo = new CategoryRepository(context);

            // Act
            var result = await repo.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetByIdAsync_WhenCategoryExists_ShouldReturnCategory()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category
            {
                Name = "Work"
            };

            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var repo = new CategoryRepository(context);

            // Act
            var result = await repo.GetByIdAsync(category.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Work", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WhenCategoryNotExists_ShouldReturnNull()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new CategoryRepository(context);

            // Act
            var result = await repo.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_ShouldAddCategory()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new CategoryRepository(context);

            var category = new Category
            {
                Name = "Study"
            };

            // Act
            await repo.AddAsync(category);

            // Assert
            var result = await context.Categories
                .FirstOrDefaultAsync(x => x.Name == "Study");

            Assert.NotNull(result);
            Assert.Equal("Study", result.Name);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateCategory()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category
            {
                Name = "Old Name"
            };

            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var repo = new CategoryRepository(context);

            // Act
            category.Name = "New Name";

            await repo.UpdateAsync(category);

            // Assert
            var result = await context.Categories
                .FirstOrDefaultAsync(x => x.Id == category.Id);

            Assert.NotNull(result);
            Assert.Equal("New Name", result.Name);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveCategory()
        {
            // Arrange
            var context = GetDbContext();

            var category = new Category
            {
                Name = "Delete Me"
            };

            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var repo = new CategoryRepository(context);

            // Act
            await repo.DeleteAsync(category);

            // Assert
            var result = await context.Categories
                .FirstOrDefaultAsync(x => x.Id == category.Id);

            Assert.Null(result);
        }

    }
}
