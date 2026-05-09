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
    public class UserRepositoryTest
    {
        private AppDbContext GetDbContext()
        {
            //tạo db fake trong ram
            var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAsync_ShouldAddUser()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new UserRepository(context);

            var user = new User
            {
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = "123456",
                Role = "User"
            };

            // Act
            await repo.AddAsync(user);

            // Assert
            var result = await context.Users.FirstOrDefaultAsync(x => x.Email == "hieu@gmail.com");

            Assert.NotNull(result);
            Assert.Equal("Hieu", result.Name);
            Assert.Equal("hieu@gmail.com", result.Email);
        }

        [Fact]
        public async Task GetByEmailAsync_WhenEmailExists_ShouldReturnUser()
        {
            // Arrange
            var context = GetDbContext();

            context.Users.Add(new User
            {
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = "123456",
                Role = "User"
            });

            await context.SaveChangesAsync();

            var repo = new UserRepository(context);

            // Act
            var result = await repo.GetByEmailAsync("hieu@gmail.com");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Hieu", result.Name);
            Assert.Equal("hieu@gmail.com", result.Email);
        }

        [Fact]
        public async Task GetByEmailAsync_WhenEmailNotExists_ShouldReturnNull()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new UserRepository(context);

            // Act
            var result = await repo.GetByEmailAsync("notfound@gmail.com");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByRefreshTokenAsync_WhenTokenExists_ShouldReturnUser()
        {
            // Arrange
            var context = GetDbContext();

            context.Users.Add(new User
            {
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = "123456",
                Role = "User",
                ReFreshToken = "abc123"
            });

            await context.SaveChangesAsync();

            var repo = new UserRepository(context);

            // Act
            var result = await repo.GetByRefreshTokenAsync("abc123");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("hieu@gmail.com", result.Email);
            Assert.Equal("abc123", result.ReFreshToken);
        }

        [Fact]
        public async Task GetByRefreshTokenAsync_WhenTokenNotExists_ShouldReturnNull()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new UserRepository(context);

            // Act
            var result = await repo.GetByRefreshTokenAsync("wrong-token");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task SaveAsync_ShouldSaveChangedUser()
        {
            // Arrange
            var context = GetDbContext();

            var user = new User
            {
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = "123456",
                Role = "User",
                ReFreshToken = "old-token"
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var repo = new UserRepository(context);

            // Act
            user.ReFreshToken = "new-token";
            await repo.SaveAsync();

            // Assert
            var result = await context.Users.FirstOrDefaultAsync(x => x.Email == "hieu@gmail.com");

            Assert.NotNull(result);
            Assert.Equal("new-token", result.ReFreshToken);
        }
    }
}