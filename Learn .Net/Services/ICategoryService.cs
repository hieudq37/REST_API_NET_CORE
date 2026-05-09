using Learn_.Net.DTOs;
using Learn_.Net.Models;

namespace Learn_.Net.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllAsync();

        Task<CategoryDTO?> GetByIdAsync(int id);

        System.Threading.Tasks.Task CreateAsync(CreateCategoryDTO dto);

        System.Threading.Tasks.Task UpdateAsync(int id, UpdateCategoryDTO dto);

        System.Threading.Tasks.Task DeleteAsync(int id);
    }
}
