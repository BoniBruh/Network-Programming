using Microsoft.EntityFrameworkCore;
using MessagesApi.Models;

namespace MessagesApi.Data
{
    public class MessagesDbContext : DbContext
    {
        public MessagesDbContext(DbContextOptions<MessagesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Message> Messages { get; set; }
    }
}
