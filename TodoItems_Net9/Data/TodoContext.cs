using Microsoft.EntityFrameworkCore;
using TodoItems_Net9.Models;

namespace TodoItems_Net9.Data
{
    public class TodoContext : DbContext
    {
        public TodoContext(DbContextOptions<TodoContext> options)
            : base(options)
        {
        }

        public DbSet<TodoItem> LTPE_TodoItems { get; set; } = null!;
    }
}
