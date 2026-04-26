using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models
{
    public class TasksContext : DbContext
    {
        public TasksContext(DbContextOptions<TasksContext> options)
            : base(options)
        {
        }

        // IMPORTANT: DbSet name MUST be Tasks (plural), not Task
        public DbSet<Task> Tasks { get; set; } = null!;
    }
}
