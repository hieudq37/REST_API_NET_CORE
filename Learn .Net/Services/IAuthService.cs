using Learn_.Net.DTOs;

namespace Learn_.Net.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDTO dto);

        Task<LoginResponseDTO> LoginAsync(LoginDTO dto);

        Task<LoginResponseDTO> RefreshTokenAsync(RefreshTokenDTO dto);
    }
}
