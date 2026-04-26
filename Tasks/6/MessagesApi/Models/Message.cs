using System;

namespace MessagesApi.Models
{
    public class Message
    {
        public Guid Id { get; set; }          
        public string Content { get; set; }   
        public string User { get; set; }   
        public DateTime CreatedOn { get; set; } 
    }
}