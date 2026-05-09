using AutoMapper;
using Learn_.Net.DTOs;
using Learn_.Net.Models;
using Learn_.Net.Repositories;
using Task = System.Threading.Tasks.Task;

namespace Learn_.Net.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;

        private readonly IJwtService _jwt;

        private readonly IMapper _mapper;

        public AuthService(IUserRepository repo, IJwtService jwt, IMapper mapper)
        {
            _repo = repo;
            _jwt = jwt;
            _mapper = mapper;
        }

        public async Task RegisterAsync(RegisterDTO dto)
        {
            var checkUser = await _repo.GetByEmailAsync(dto.Email);

            if (checkUser != null)
                throw new KeyNotFoundException("Email đã tồn tại");

            var user = _mapper.Map<User>(dto);
            await _repo.AddAsync(user);
        }

        public async  Task<LoginResponseDTO> LoginAsync (LoginDTO dto)
        {
            var user = await _repo.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("Không tồn tại user này");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

            if (!isPasswordValid)
                throw new Exception("Sai thông tin đăng nhập");

            var accsessToken = _jwt.GenerateAccessToken(user);
            var refreshToken = _jwt.GenerateRefreshToken();

            user.ReFreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);

            await _repo.SaveAsync();

            return new LoginResponseDTO
            {
                AccessToken = accsessToken,
                RefreshToken = refreshToken,
                Name = user.Name

            };
        }

        public async Task<LoginResponseDTO> RefreshTokenAsync(RefreshTokenDTO dto)
        {
            var user = await _repo.GetByRefreshTokenAsync(dto.RefreshToken);

            if (user == null)
                throw new Exception("RefreshToken không hợp lệ");

            if (user.RefreshTokenExpiryTime < DateTime.Now)
                throw new Exception("RefreshToken hết hạn");

            var newAccessToken = _jwt.GenerateAccessToken(user);
            var newRefreshToken = _jwt.GenerateRefreshToken();

            user.ReFreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);

            await _repo.SaveAsync();

            return new LoginResponseDTO
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                Name = user.Name
            };
        }
    }
}
