using Microsoft.EntityFrameworkCore;

namespace MiniHTTP.App.Models
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=StudentsDb;Trusted_Connection=True;");
            }
        }
    }
}
