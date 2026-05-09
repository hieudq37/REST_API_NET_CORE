using AutoMapper;
using Learn_.Net.DTOs;
using Learn_.Net.Repositories;
using Learn_.Net.Services;
using Moq;
using Xunit;

namespace Learn_.Net.Test.ServicesTest
{
    public class TaskServiceTest
    {
        private readonly Mock<ITaskRepository> _repoMock;

        private readonly Mock<IMapper> _mapperMock;

        private readonly TaskService _service;

        public TaskServiceTest()
        {
            _repoMock = new Mock<ITaskRepository>();
            _mapperMock = new Mock<IMapper>();

            _service = new TaskService(
                _repoMock.Object,
                _mapperMock.Object
             );
        }

        [Fact]
        public async Task GetAllAsync_TasksExits_ReturnPagedResult()
        {

            //arrange
            int userId = 1;
            int pageNumber = 1;
            int pageSize = 10;

            var tasks = new List<Models.Task>
            {
                new Models.Task { Id = 1, Title = "Task 1", UserId = userId },
                new Models.Task { Id = 2, Title = "Task 2", UserId = userId }
            };

            var taskDtos = new List<TaskDTO>
            {
                new TaskDTO { Id = 1, Title = "Task 1" },
                new TaskDTO { Id = 2, Title = "Task 2" }
            };

            //gọi đếm thì trả về 2
            _repoMock.Setup(r => r.CountAsync(userId)).ReturnsAsync(2);

            _repoMock.Setup(r => r.GetAllAsync(userId, pageNumber, pageSize)).ReturnsAsync(tasks);

            _mapperMock.Setup(m => m.Map<List<TaskDTO>>(tasks)).Returns(taskDtos);

            //act (service thật)
            var result = await _service.GetAllAsync(userId, pageNumber, pageSize);

            //assert (kiểm tra)
            Assert.NotNull(result);
            Assert.Equal(1, result.PageNumber);
            Assert.Equal(10, result.PageSize);
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(1, result.TotalPages);
            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task GetByIdAsync_TaskExits_ReturnTask()
        {
            //arrange
            var task = new Models.Task
            {
                Id = 1,
                Title = "Test Task"
            };

            var taskDTO = new TaskDTO
            {
                Id = 1,
                Title = "Test Task"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

            _mapperMock.Setup(m => m.Map<TaskDTO>(task)).Returns(taskDTO);

            //act
            var result = await _service.GetByIdAsync(1);

            //assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Task", result.Title);
        }

        [Fact]
        public async Task CreateAsync_ValidData_CreateTask()
        {
            //arrange
            var dto = new CreateTaskDTO
            {
                Title = "New Task",
                Description = "Desc",
                CategoryId = 1,
                DueDate = DateTime.Now.AddDays(1)
            };

            var task = new Learn_.Net.Models.Task
            {
                Title = dto.Title,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                DueDate = dto.DueDate
            };

            _mapperMock.Setup(m => m.Map<Models.Task>(dto)).Returns(task);

            //IsAny là cái nào cx đk, k cần check noi dung
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Models.Task>())).Returns(Task.CompletedTask);

            //act
            await _service.CreateAsync(dto, 10);

            //assert
            Assert.Equal(10, task.UserId);

            _repoMock.Verify(r => r.AddAsync(It.Is<Models.Task>(t => t.Title == "New Task" && t.UserId == 10)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdateTask()
        {
            //arrange
            var task = new Models.Task
            {
                Id = 1,
                Title = "Old"
            };

            var dto = new UpdateTaskDTO
            {
                Title = "New"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

            _mapperMock.Setup(m => m.Map(dto, task)).Returns(task);

            //act
            await _service.UpdateAsync(1, dto);

            //assert
            _mapperMock.Verify(m => m.Map(dto, task),Times.Once);

            _repoMock.Verify(r => r.UpdateAsync(task), Times.Once);

        }

        [Fact]
        public async Task DeleteAsync_TaskNotFound_ReturnThrow()
        {
            //arrange
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Models.Task?) null);

            //act
            //tạo hàm nhưng chưa chạy
            var action = async () => await _service.DeleteAsync(1);

            //assert
            await Assert.ThrowsAsync<KeyNotFoundException>(action);
        }

        [Fact]
        public async Task DeleteAsync_TaskExits_DeleteTask()
        {
            //arrange
            var task = new Models.Task
            {
                Id = 1,
                Title = "Anh yêu em"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

            //act
             await _service.DeleteAsync(1);

            //assert
            _repoMock.Verify(r => r.DeleteAsync(task), Times.Once);
       
        }

        [Fact]
        public async Task QuickUpdateAsync_DueDateChangeWithReason_QuickUpdate()
        {
            //arrange
            var task = new Learn_.Net.Models.Task
            {
                Id = 1,
                Title = "Task",
                DueDate = new DateTime(2026, 5, 10),
                IsCompleted = false
            };

            var dto = new QuickUpdateTaskDTO
            {
                DueDate = new DateTime(2026, 5, 20),
                IsCompleted = true,
                Reason = "Đổi deadline"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

            _mapperMock.Setup(m => m.Map(dto, task)).Returns(task);

            _repoMock.Setup(r => r.QuickUpdateAsync(task)).Returns(Task.CompletedTask);

            //act
            await _service.QuickUpdateAsync(1, dto);

            //assert
            _mapperMock.Verify(m => m.Map(dto, task), Times.Once);

            _repoMock.Verify(r => r.QuickUpdateAsync(task), Times.Once);
        }

        [Fact]
        public async Task QuickUpdateAsync_TaskNotFound_ThrowsKeyNotFoundException()
        {
            // Arrange
            var dto = new QuickUpdateTaskDTO
            {
                DueDate = DateTime.Now.AddDays(1),
                IsCompleted = true,
                Reason = "Test"
            };

            _repoMock.Setup(r => r.GetByIdAsync(99))
                     .ReturnsAsync((Learn_.Net.Models.Task?)null);

            // Act
            var action = async () => await _service.QuickUpdateAsync(99, dto);

            // Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(action);

            _repoMock.Verify(r => r.QuickUpdateAsync(It.IsAny<Learn_.Net.Models.Task>()), Times.Never);
        }

        [Fact]
        public async Task GetAllAsync_Total25PageSize10_TotalPages3()
        {
            // Arrange
            int userId = 1;
            int pageNumber = 1;
            int pageSize = 10;

            var tasks = new List<Learn_.Net.Models.Task>();

            var taskDtos = new List<TaskDTO>();

            _repoMock.Setup(r => r.CountAsync(userId))
                     .ReturnsAsync(25);

            _repoMock.Setup(r => r.GetAllAsync(userId, pageNumber, pageSize))
                     .ReturnsAsync(tasks);

            _mapperMock.Setup(m => m.Map<List<TaskDTO>>(tasks))
                       .Returns(taskDtos);

            // Act
            var result = await _service.GetAllAsync(userId, pageNumber, pageSize);

            // Assert
            Assert.Equal(25, result.TotalCount);
            Assert.Equal(3, result.TotalPages);
        }

        [Fact]
        public async Task GetAllAsync_InvalidPageNumberAndLargePageSize_NormalizesValues()
        {
            // Arrange
            int userId = 1;

            var tasks = new List<Learn_.Net.Models.Task>();

            var taskDtos = new List<TaskDTO>();

            _repoMock.Setup(r => r.CountAsync(userId))
                     .ReturnsAsync(0);

            _repoMock.Setup(r => r.GetAllAsync(userId, 1, 100))
                     .ReturnsAsync(tasks);

            _mapperMock.Setup(m => m.Map<List<TaskDTO>>(tasks))
                       .Returns(taskDtos);

            // Act
            var result = await _service.GetAllAsync(userId, -5, 999);

            // Assert
            Assert.Equal(1, result.PageNumber);
            Assert.Equal(100, result.PageSize);

            _repoMock.Verify(r => r.GetAllAsync(userId, 1, 100), Times.Once);
        }
    }
}
