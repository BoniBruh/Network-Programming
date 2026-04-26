using System;
using System.ComponentModel.DataAnnotations;

namespace DatabaseFirst.Models
{
    public class Task
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }
    }
}
