using Learn_.Net.Data;
using Learn_.Net.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskModel = Learn_.Net.Models.Task; // set Task thành TaskModel

namespace Learn_.Net.Repositories
{
    public class TaskRepository: ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository (AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskModel>> GetAllAsync(int userId, int pageNumber, int pageSize)
        {
            return await _context.Tasks.Include(x => x.Category).Where(x=>x.UserId==userId)
                .OrderByDescending(x=>x.Id).Skip((pageNumber-1) * pageSize).Take(pageSize).ToListAsync(); 
        }

        public async Task<TaskModel?> GetByIdAsync(int id)
        {
            return await _context.Tasks
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async System.Threading.Tasks.Task AddAsync(TaskModel task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task UpdateAsync(TaskModel task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task DeleteAsync(TaskModel task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task QuickUpdateAsync(TaskModel task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync(int userId)
        {
            return await _context.Tasks.Where(x => x.UserId == userId).CountAsync();
        }
    }
}
