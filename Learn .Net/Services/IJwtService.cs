using Learn_.Net.Models;

namespace Learn_.Net.Services
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user);

        string GenerateRefreshToken();
    }
}
