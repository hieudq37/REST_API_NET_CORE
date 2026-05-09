using Learn_.Net.Models;
using Task = Learn_.Net.Models.Task;

namespace Learn_.Net.Repositories
{
    public interface IExportRepositories
    {
        Task<List<Task>> ExportAsync(int userId);
    }
}
