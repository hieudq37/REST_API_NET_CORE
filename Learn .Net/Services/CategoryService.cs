using AutoMapper;
using Learn_.Net.DTOs;
using Learn_.Net.Models;
using Learn_.Net.Repositories;

namespace Learn_.Net.Services
{
    public class CategoryService: ICategoryService
    {
        private readonly ICategoryRepository _repo;

        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<CategoryDTO>> GetAllAsync()
        {
            var categories = await _repo.GetAllAsync();
            return _mapper.Map<List<CategoryDTO>>(categories);
        }

        public async Task<CategoryDTO?> GetByIdAsync(int id)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null)
                return null;
            return _mapper.Map<CategoryDTO>(category);
        }

        public async System.Threading.Tasks.Task CreateAsync(CreateCategoryDTO dto)
        {
            var category = _mapper.Map<Category>(dto);
            await _repo.AddAsync(category);
        }

        public async System.Threading.Tasks.Task UpdateAsync(int id, UpdateCategoryDTO dto)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null)
                throw new KeyNotFoundException("Category không tồn tại");
            _mapper.Map(dto, category);
            await _repo.UpdateAsync(category);

        }
        
        public async System.Threading.Tasks.Task DeleteAsync(int id)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null)
                throw new KeyNotFoundException("Category không tồn tại");
            await _repo.DeleteAsync(category);
        }

    }
}
