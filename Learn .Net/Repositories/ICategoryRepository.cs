using Learn_.Net.Models;

namespace Learn_.Net.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int id);

        System.Threading.Tasks.Task AddAsync(Category category);

        System.Threading.Tasks.Task UpdateAsync(Category category);

        System.Threading.Tasks.Task DeleteAsync(Category category);

    }
}
