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
    public class CategoryServiceTest
    {
        private readonly Mock<ICategoryRepository> _repoMock;

        private readonly Mock<IMapper> _mapperMock;

        private readonly CategoryService _service;

        public CategoryServiceTest()
        {
            _repoMock = new Mock<ICategoryRepository>();
            _mapperMock = new Mock<IMapper>();

            _service = new CategoryService(
                _repoMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task GetAllAsync_ReturnsCategoryDTOList()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Work" },
                new Category { Id = 2, Name = "Study" }
            };

            var categoryDtos = new List<CategoryDTO>
            {
                new CategoryDTO { Id = 1, Name = "Work" },
                new CategoryDTO { Id = 2, Name = "Study" }
            };

            _repoMock.Setup(r => r.GetAllAsync())
                     .ReturnsAsync(categories);

            _mapperMock.Setup(m => m.Map<List<CategoryDTO>>(categories))
                       .Returns(categoryDtos);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Work", result[0].Name);
            Assert.Equal("Study", result[1].Name);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetByIdAsync_CategoryExists_ReturnsCategoryDTO()
        {
            // Arrange
            var category = new Category
            {
                Id = 1,
                Name = "Work"
            };

            var categoryDto = new CategoryDTO
            {
                Id = 1,
                Name = "Work"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(category);

            _mapperMock.Setup(m => m.Map<CategoryDTO>(category))
                       .Returns(categoryDto);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Work", result.Name);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetByIdAsync_CategoryNotFound_ReturnsNull()
        {
            // Arrange
            _repoMock.Setup(r => r.GetByIdAsync(99))
                     .ReturnsAsync((Category?)null);

            // Act
            var result = await _service.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async System.Threading.Tasks.Task CreateAsync_ValidData_AddsCategory()
        {
            // Arrange
            var dto = new CreateCategoryDTO
            {
                Name = "Work"
            };

            var category = new Category
            {
                Name = "Work"
            };

            _mapperMock.Setup(m => m.Map<Category>(dto))
                       .Returns(category);

            //gọi với bất kỳ Category nào thì cũng Oke
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Category>()))
                     .Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.CreateAsync(dto);

            // Assert
            //Object truyền vào phải là Category và khớp Name
            _repoMock.Verify(r => r.AddAsync(It.Is<Category>(
                c => c.Name == "Work"
            )), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateAsync_CategoryExists_UpdatesCategory()
        {
            // Arrange
            var category = new Category
            {
                Id = 1,
                Name = "Old Name"
            };

            var dto = new UpdateCategoryDTO
            {
                Name = "New Name"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(category);

            _mapperMock.Setup(m => m.Map(dto, category))
                       .Callback<UpdateCategoryDTO, Category>((src, dest) =>
                       {
                           dest.Name = src.Name;
                       });

            _repoMock.Setup(r => r.UpdateAsync(category))
                     .Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.UpdateAsync(1, dto);

            // Assert
            Assert.Equal("New Name", category.Name);

            _mapperMock.Verify(m => m.Map(dto, category), Times.Once);
            _repoMock.Verify(r => r.UpdateAsync(category), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateAsync_CategoryNotFound_ThrowsKeyNotFoundException()
        {
            // Arrange
            var dto = new UpdateCategoryDTO
            {
                Name = "New Name"
            };

            _repoMock.Setup(r => r.GetByIdAsync(99))
                     .ReturnsAsync((Category?)null);

            // Act
            var action = async () => await _service.UpdateAsync(99, dto);

            // Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(action);

            //ko bh gọi
            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Category>()), Times.Never);
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteAsync_CategoryExists_DeletesCategory()
        {
            // Arrange
            var category = new Category
            {
                Id = 1,
                Name = "Work"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(category);

            _repoMock.Setup(r => r.DeleteAsync(category))
                     .Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.DeleteAsync(1);

            // Assert
            _repoMock.Verify(r => r.DeleteAsync(category), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteAsync_CategoryNotFound_ThrowsKeyNotFoundException()
        {
            // Arrange
            _repoMock.Setup(r => r.GetByIdAsync(99))
                     .ReturnsAsync((Category?)null);

            // Act
            var action = async () => await _service.DeleteAsync(99);

            // Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(action);

            _repoMock.Verify(r => r.DeleteAsync(It.IsAny<Category>()), Times.Never);
        }
    }
}
