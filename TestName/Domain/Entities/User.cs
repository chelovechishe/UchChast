using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class User
    {
        public long Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Admin";
    }
}