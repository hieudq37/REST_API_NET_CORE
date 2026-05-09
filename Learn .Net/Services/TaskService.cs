using AutoMapper;
using Learn_.Net.DTOs;
using Learn_.Net.Repositories;

namespace Learn_.Net.Services
{
    public class TaskService :  ITaskService
    {
        private readonly ITaskRepository _repo;

        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResult<TaskDTO>> GetAllAsync(int userId, int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var total = await _repo.CountAsync(userId);

            var tasks = await _repo.GetAllAsync(userId, pageNumber, pageSize);

            var items = _mapper.Map<List<TaskDTO>>(tasks);

            return new PagedResult<TaskDTO>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = total,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize),  //ceiling là mần tròn lên
                Items = items
            };
        }

        public async Task<TaskDTO?> GetByIdAsync(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null)
                return null;
            return _mapper.Map<TaskDTO>(task);
        }

        public async Task CreateAsync(CreateTaskDTO dto, int userId)
        {
            var task = _mapper.Map<Models.Task>(dto);

            task.UserId = userId;

            await _repo.AddAsync(task);
        }

        public async Task UpdateAsync(int id, UpdateTaskDTO dto)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null)
            {
                throw new KeyNotFoundException("Task không tồn tại");
            }
            task = _mapper.Map(dto, task);
            await _repo.UpdateAsync(task);
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null)
            {
                throw new KeyNotFoundException("Task không tồn tại");
            }
            await _repo.DeleteAsync(task);
        }

        public async Task QuickUpdateAsync(int id, QuickUpdateTaskDTO dto)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null)
            {
                throw new KeyNotFoundException("Task không tồn tại");
            }


            bool dueDateChanged = task.DueDate?.Date != dto.DueDate.Date;

            if (dueDateChanged && string.IsNullOrWhiteSpace(dto.Reason))
                throw new ArgumentException("Khi thay đổi DueDate phải nhập lý do");

            _mapper.Map(dto, task);

            await _repo.QuickUpdateAsync(task);
        }
    }
}
