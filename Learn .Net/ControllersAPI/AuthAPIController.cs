using Learn_.Net.DTOs;
using Learn_.Net.Repositories;
using Learn_.Net.Services;
using Microsoft.AspNetCore.Mvc;

namespace Learn_.Net.ControllersAPI
{
    [ApiController]
    [Route("api/auth")]
    public class AuthAPIController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthAPIController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            try
            {
                await _service.RegisterAsync(dto);
                return Ok(new { message = "Đăng ký thành công" });
            }
            catch(Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            try
            {
                var result = await _service.LoginAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(RefreshTokenDTO dto)
        {
            try
            {
                var result = await _service.RefreshTokenAsync(dto);
                return Ok(result);
            }
            catch(Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }


    }
}
