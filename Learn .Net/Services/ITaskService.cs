using Learn_.Net.DTOs;

namespace Learn_.Net.Services
{
    public interface ITaskService
    {
        Task<PagedResult<TaskDTO>> GetAllAsync(int userId, int pageNumber, int pageSize);

        Task<TaskDTO?> GetByIdAsync(int id);

        Task CreateAsync(CreateTaskDTO dTO, int userId);

        Task UpdateAsync(int id, UpdateTaskDTO dTO);

        Task DeleteAsync(int id);

        Task QuickUpdateAsync(int id, QuickUpdateTaskDTO dto);

    }
}
