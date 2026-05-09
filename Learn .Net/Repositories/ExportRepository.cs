using Learn_.Net.Data;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace Learn_.Net.Repositories
{
    public class ExportRepository: IExportRepositories
    {
        private readonly AppDbContext _context;

        public ExportRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Models.Task>> ExportAsync(int userId)
        {
            return await _context.Tasks.Include(x => x.Category).Where(x => x.UserId == userId).OrderByDescending(x => x.Id).ToListAsync();
        }

    }
}
