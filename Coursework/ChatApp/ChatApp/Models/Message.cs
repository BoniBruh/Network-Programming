using System;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    public class Message
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(500)]
        public string Content { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        // FK to User
        [Required]
        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}
