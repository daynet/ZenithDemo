using Microsoft.EntityFrameworkCore;
using ZenithDemo.DAL.Model;

namespace ZenithDemo.DAL
{
    public class ZenithDbContextcs : DbContext
    {
        public ZenithDbContextcs(DbContextOptions<ZenithDbContextcs> options) : base(options)
        {
            
        }

        public DbSet<Customer> customers { get; set; }
         public DbSet<Order> orders { get; set; }

        // optional: model configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Fluent API configurations (if needed)
        }
    }
}
