namespace Learn_.Net.Repositories
{
    public interface ITaskRepository
    {
        Task<List<Learn_.Net.Models.Task>> GetAllAsync(int userId, int pageNumber, int pageSize);
        Task<Learn_.Net.Models.Task?> GetByIdAsync(int id);

        Task AddAsync(Learn_.Net.Models.Task task);

        Task UpdateAsync(Learn_.Net.Models.Task task);

        Task DeleteAsync(Learn_.Net.Models.Task task);

        Task QuickUpdateAsync(Learn_.Net.Models.Task task);

        Task<int> CountAsync(int userId);

    }
}
