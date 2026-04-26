using System.ComponentModel.DataAnnotations;

namespace ChatApp.Dtos
{
    public class RegisterUserDto
    {
        [Required, MaxLength(50)]
        public string UserName { get; set; }

        [Required, MaxLength(100)]
        public string Password { get; set; }

        [MaxLength(200)]
        public string ProfilePictureUrl { get; set; }
    }
}
