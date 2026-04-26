using System.ComponentModel.DataAnnotations;

namespace ChatApp.Dtos
{
    public class EditMessageDto
    {
        [Required, MaxLength(500)]
        public string Content { get; set; }
    }
}
