using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();  // unique ID like Students/FDMC primary key 

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        // For a course project we’ll keep it simple (no hashing).
        // In real life: store a hashed password!
        [Required]
        [MaxLength(100)]
        public string Password { get; set; }

        [MaxLength(200)]
        public string ProfilePictureUrl { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
