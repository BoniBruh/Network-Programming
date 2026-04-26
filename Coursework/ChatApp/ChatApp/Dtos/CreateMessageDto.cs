using System;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Dtos
{
    public class CreateMessageDto
    {
        [Required, MaxLength(500)]
        public string Content { get; set; }

        [Required]
        public Guid UserId { get; set; }
    }
}
