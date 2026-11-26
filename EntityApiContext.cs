using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class EntityApiContext : DbContext
    {
        public EntityApiContext(DbContextOptions<EntityApiContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<OrderHistory> OrderHistories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("roles");
                entity.HasKey(e => e.ID_roles);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(e => e.ID_users);
                entity.Property(e => e.Usersname).HasColumnName("usersname");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("categories");
                entity.HasKey(e => e.ID_categories);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("products");
                entity.HasKey(e => e.ID_products);
                entity.Property(e => e.Price).HasPrecision(10, 2);
                entity.Property(e => e.Discription).HasColumnType("TEXT");
            });

            modelBuilder.Entity<Cart>(entity =>
            {
                entity.ToTable("carts");
                entity.HasKey(e => e.ID_carts);
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.ToTable("cartItems");
                entity.HasKey(e => e.ID_cartItems);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("orders");
                entity.HasKey(e => e.ID_orders);
                entity.Property(e => e.Total_amount).HasPrecision(10, 2);
                entity.Property(e => e.Status).HasMaxLength(32).HasDefaultValue("Created");
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.ToTable("orderItems");
                entity.HasKey(e => e.ID_orderItems);
                entity.Property(e => e.Price_per_unit).HasPrecision(10, 2);
                entity.Property(e => e.Total_price).HasPrecision(10, 2);

                entity.HasOne(e => e.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(e => e.Order_id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Product)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(e => e.Product_id)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<OrderHistory>(entity =>
            {
                entity.ToTable("orderHistories");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ActionType).HasMaxLength(32);

                entity.HasOne(e => e.Order)
                      .WithMany(o => o.History)
                      .HasForeignKey(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}