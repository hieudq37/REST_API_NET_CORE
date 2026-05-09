namespace Learn_.Net.DTOs
{
    public class RegisterDTO
    {
        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string Role { get; set; } = "";

        public string Password { get; set; } = "";

        public bool IsActive { get; set; }

        public string PasswordConfirm { get; set; } = "";
    }

    public class LoginDTO
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class LoginResponseDTO
    {
        public string AccessToken { get; set; } = "";

        public string RefreshToken { get; set; } = "";

        public string Name { get; set; } = "";
    }

    public class RefreshTokenDTO
    {
        public string RefreshToken { get; set; } = "";
    }


}
