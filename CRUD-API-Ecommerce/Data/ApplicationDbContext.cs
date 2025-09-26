using CRUD_API_Ecommerce.Model;
using Microsoft.EntityFrameworkCore;

namespace CRUD_API_Ecommerce.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(p => p.UserId)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Product>()
                .Property(p => p.ProductId)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Order>()
                .Property(p => p.OrderId)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<Category>()
                .Property(p => p.CategoryId)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<OrderItem>()
                .Property(p => p.OrderItemId)
                .HasDefaultValueSql("NEWID()");
        }
    }
}
