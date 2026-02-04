using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.Domains
{
    public class Users
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; }

        [Range(1, 120)]
        public int Age { get; set; }

        [Required]
        [MaxLength(100)]
        public string Country { get; set; }

        [Required]
        [Phone]
        public long PhoneNumber { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }
    }

}
