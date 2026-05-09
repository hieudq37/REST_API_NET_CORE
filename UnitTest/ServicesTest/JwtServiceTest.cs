using Learn_.Net.Models;
using Learn_.Net.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Learn_.Net.Test.ServicesTest
{
    public class JwtServiceTest
    {
        private readonly JwtService _service;

        private readonly IConfiguration _config;

        public JwtServiceTest()
        {
            var inMemorySettings = new Dictionary<string, string>
                {
                    {"Jwt:Key", "THIS_IS_SECRET_KEY_123456789123456"},
                    {"Jwt:Issuer", "LearnNetAPI"},
                    {"Jwt:Audience", "LearnNetClient"},
                    {"Jwt:DurationInMinutes", "15"}
                };

            _config = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings!)
                .Build();

            _service = new JwtService(_config);
        }

        [Fact]
        public void GenerateAccessToken_ReturnsValidToken()
        {
            // Arrange
            var user = new User
            {
                Id = 1,
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Role = "Admin"
            };

            // Act
            var token = _service.GenerateAccessToken(user);

            // Assert
            Assert.NotNull(token);
            Assert.False(string.IsNullOrWhiteSpace(token));

            var handler = new JwtSecurityTokenHandler();

            var jwtToken = handler.ReadJwtToken(token);

            Assert.Equal("LearnNetAPI", jwtToken.Issuer);

            Assert.Contains(jwtToken.Claims,
                c => c.Type == ClaimTypes.NameIdentifier
                && c.Value == "1");

            Assert.Contains(jwtToken.Claims,
                c => c.Type == ClaimTypes.Email
                && c.Value == "hieu@gmail.com");

            Assert.Contains(jwtToken.Claims,
                c => c.Type == ClaimTypes.Role
                && c.Value == "Admin");

            Assert.Contains(jwtToken.Claims,
                c => c.Type == ClaimTypes.Name
                && c.Value == "Hieu");
        }

        [Fact]
        public void GenerateAccessToken_HasExpiration()
        {
            // Arrange
            var user = new User
            {
                Id = 1,
                Name = "Hieu",
                Email = "hieu@gmail.com",
                Role = "User"
            };

            // Act
            var token = _service.GenerateAccessToken(user);

            // Assert
            var handler = new JwtSecurityTokenHandler();

            var jwtToken = handler.ReadJwtToken(token);

            Assert.NotEqual(default(DateTime), jwtToken.ValidTo);

            Assert.True(jwtToken.ValidTo > DateTime.UtcNow);
        }

        [Fact]
        public void GenerateRefreshToken_ReturnsToken()
        {
            // Act
            var token = _service.GenerateRefreshToken();

            // Assert
            Assert.NotNull(token);
            Assert.False(string.IsNullOrWhiteSpace(token));
        }

        [Fact]
        public void GenerateRefreshToken_ReturnsDifferentTokens()
        {
            // Act
            var token1 = _service.GenerateRefreshToken();
            var token2 = _service.GenerateRefreshToken();

            // Assert
            Assert.NotEqual(token1, token2);
        }

        [Fact]
        public void GenerateRefreshToken_ReturnsBase64String()
        {
            // Act
            var token = _service.GenerateRefreshToken();

            // Assert
            var exception = Record.Exception(() =>
            {
                Convert.FromBase64String(token);
            });

            Assert.Null(exception);
        }

    }
}
