using System.ComponentModel.DataAnnotations;

namespace Learn_.Net.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string Role { get; set; } = "";

        public string Password { get; set; } = "";
        
        public bool IsActive { get; set; }

        public DateTime? RefreshTokenExpiryTime { get; set; }

        public string? ReFreshToken { get; set; }

        public ICollection<Task>? Tasks { get; set; }

    }
}
