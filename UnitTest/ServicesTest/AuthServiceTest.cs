using AutoMapper;
using Learn_.Net.DTOs;
using Learn_.Net.Models;
using Learn_.Net.Repositories;
using Learn_.Net.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Learn_.Net.Test.ServicesTest
{
    public class AuthServiceTest
    {
        private readonly Mock<IUserRepository> _repoMock;

        private readonly Mock<IJwtService> _jwtMock;

        private readonly Mock<IMapper> _mapperMock;

        private readonly AuthService _service;

        public AuthServiceTest()
        {
            _repoMock = new Mock<IUserRepository>();

            _jwtMock = new Mock<IJwtService>();

            _mapperMock = new Mock<IMapper>();

            _service = new AuthService(
                _repoMock.Object,
                _jwtMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task RegisterAsync_EmailAlreadyExists_ThrowsKeyNotFoundException()
        {
            // Arrange
            var dto = new RegisterDTO
            {
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = "123456"
            };

            var existingUser = new User
            {
                Id = 1,
                Name = "Hieu",
                Email = "hieu@gmail.com"
            };

            _repoMock.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync(existingUser);

            // Act
            var action = async () => await _service.RegisterAsync(dto);

            // Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(action);

            _repoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async System.Threading.Tasks.Task RegisterAsync_ValidData_AddsUser()
        {
            // Arrange
            var dto = new RegisterDTO
            {
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = "123456"
            };

            var user = new User
            {
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = "hashed-password"
            };

            _repoMock.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync((User?)null);

            _mapperMock.Setup(m => m.Map<User>(dto))
                       .Returns(user);

            _repoMock.Setup(r => r.AddAsync(user))
                     .Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.RegisterAsync(dto);

            // Assert
            _mapperMock.Verify(m => m.Map<User>(dto), Times.Once);
            _repoMock.Verify(r => r.AddAsync(user), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginAsync_UserNotFound_ThrowsException()
        {
            // Arrange
            var dto = new LoginDTO
            {
                Email = "notfound@gmail.com",
                Password = "123456"
            };

            _repoMock.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync((User?)null);

            // Act
            var action = async () => await _service.LoginAsync(dto);

            // Assert
            await Assert.ThrowsAsync<Exception>(action);

            _jwtMock.Verify(j => j.GenerateAccessToken(It.IsAny<User>()), Times.Never);
            _jwtMock.Verify(j => j.GenerateRefreshToken(), Times.Never);
            _repoMock.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginAsync_WrongPassword_ThrowsException()
        {
            // Arrange
            var dto = new LoginDTO
            {
                Email = "hieu@gmail.com",
                Password = "wrong-password"
            };

            var user = new User
            {
                Id = 1,
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("correct-password")
            };

            _repoMock.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync(user);

            // Act
            var action = async () => await _service.LoginAsync(dto);

            // Assert
            await Assert.ThrowsAsync<Exception>(action);

            _jwtMock.Verify(j => j.GenerateAccessToken(It.IsAny<User>()), Times.Never);
            _jwtMock.Verify(j => j.GenerateRefreshToken(), Times.Never);
            _repoMock.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginAsync_ValidAccount_ReturnsLoginResponse()
        {
            // Arrange
            var dto = new LoginDTO
            {
                Email = "hieu@gmail.com",
                Password = "123456"
            };

            var user = new User
            {
                Id = 1,
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("123456")
            };

            _repoMock.Setup(r => r.GetByEmailAsync(dto.Email))
                     .ReturnsAsync(user);

            _jwtMock.Setup(j => j.GenerateAccessToken(user))
                    .Returns("fake-access-token");

            _jwtMock.Setup(j => j.GenerateRefreshToken())
                    .Returns("fake-refresh-token");

            _repoMock.Setup(r => r.SaveAsync())
                     .Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            var result = await _service.LoginAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("fake-access-token", result.AccessToken);
            Assert.Equal("fake-refresh-token", result.RefreshToken);
            Assert.Equal("Hieu", result.Name);

            Assert.Equal("fake-refresh-token", user.ReFreshToken);
            Assert.True(user.RefreshTokenExpiryTime > DateTime.Now);

            _jwtMock.Verify(j => j.GenerateAccessToken(user), Times.Once);
            _jwtMock.Verify(j => j.GenerateRefreshToken(), Times.Once);
            _repoMock.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task RefreshTokenAsync_InvalidToken_ThrowsException()
        {
            // Arrange
            var dto = new RefreshTokenDTO
            {
                RefreshToken = "invalid-token"
            };

            _repoMock.Setup(r => r.GetByRefreshTokenAsync(dto.RefreshToken))
                     .ReturnsAsync((User?)null);

            // Act
            var action = async () => await _service.RefreshTokenAsync(dto);

            // Assert
            await Assert.ThrowsAsync<Exception>(action);

            _jwtMock.Verify(j => j.GenerateAccessToken(It.IsAny<User>()), Times.Never);
            _jwtMock.Verify(j => j.GenerateRefreshToken(), Times.Never);
            _repoMock.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Fact]
        public async System.Threading.Tasks.Task RefreshTokenAsync_ExpiredToken_ThrowsException()
        {
            // Arrange
            var dto = new RefreshTokenDTO
            {
                RefreshToken = "old-refresh-token"
            };

            var user = new User
            {
                Id = 1,
                Name = "Hieu",
                Email = "hieu@gmail.com",
                ReFreshToken = "old-refresh-token",
                RefreshTokenExpiryTime = DateTime.Now.AddDays(-1)
            };

            _repoMock.Setup(r => r.GetByRefreshTokenAsync(dto.RefreshToken))
                     .ReturnsAsync(user);

            // Act
            var action = async () => await _service.RefreshTokenAsync(dto);

            // Assert
            await Assert.ThrowsAsync<Exception>(action);

            _jwtMock.Verify(j => j.GenerateAccessToken(It.IsAny<User>()), Times.Never);
            _jwtMock.Verify(j => j.GenerateRefreshToken(), Times.Never);
            _repoMock.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Fact]
        public async System.Threading.Tasks.Task RefreshTokenAsync_ValidToken_ReturnsNewLoginResponse()
        {
            // Arrange
            var dto = new RefreshTokenDTO
            {
                RefreshToken = "old-refresh-token"
            };

            var user = new User
            {
                Id = 1,
                Name = "Hieu",
                Email = "hieu@gmail.com",
                ReFreshToken = "old-refresh-token",
                RefreshTokenExpiryTime = DateTime.Now.AddDays(1)
            };

            _repoMock.Setup(r => r.GetByRefreshTokenAsync(dto.RefreshToken))
                     .ReturnsAsync(user);

            _jwtMock.Setup(j => j.GenerateAccessToken(user))
                    .Returns("new-access-token");

            _jwtMock.Setup(j => j.GenerateRefreshToken())
                    .Returns("new-refresh-token");

            _repoMock.Setup(r => r.SaveAsync())
                     .Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            var result = await _service.RefreshTokenAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("new-access-token", result.AccessToken);
            Assert.Equal("new-refresh-token", result.RefreshToken);
            Assert.Equal("Hieu", result.Name);

            Assert.Equal("new-refresh-token", user.ReFreshToken);
            Assert.True(user.RefreshTokenExpiryTime > DateTime.Now);

            _jwtMock.Verify(j => j.GenerateAccessToken(user), Times.Once);
            _jwtMock.Verify(j => j.GenerateRefreshToken(), Times.Once);
            _repoMock.Verify(r => r.SaveAsync(), Times.Once);
        }
    }

}
