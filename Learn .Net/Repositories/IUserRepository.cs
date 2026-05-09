using Learn_.Net.Models;
using Task = System.Threading.Tasks.Task;

namespace Learn_.Net.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByRefreshTokenAsync(string refreshToekn);

        Task AddAsync(User user);

        Task SaveAsync();



    }
}
