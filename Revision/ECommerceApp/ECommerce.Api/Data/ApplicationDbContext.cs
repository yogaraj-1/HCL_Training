using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Product> Products { get; set; } = null!;

        public DbSet<User> Users { get; set; } = null!;

        public DbSet<Cart> Carts => Set<Cart>();

        public DbSet<CartItem> CartItems => Set<CartItem>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category configuration
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.CategoryId);

                entity.Property(c => c.CategoryName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasIndex(c => c.CategoryName)
                      .IsUnique();

                entity.Property(c => c.Description)
                      .HasMaxLength(500);

                entity.Property(c => c.IsActive)
                      .IsRequired()
                      .HasDefaultValue(true);
            });

            // Product configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.ProductId);

                entity.Property(p => p.ProductName)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(p => p.Description)
                      .HasMaxLength(500);

                entity.Property(p => p.Price)
                      .HasPrecision(10, 2)
                      .IsRequired();

                entity.Property(p => p.IsActive)
                      .IsRequired()
                      .HasDefaultValue(true);

                // Price must be greater than zero
                entity.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_Products_Price",
                        "[Price] > 0"));

                // One-to-many relationship
                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);

                entity.Property(u => u.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.HasIndex(u => u.Email)
                      .IsUnique();

                entity.Property(u => u.PasswordHash)
                      .IsRequired()
                      .HasMaxLength(500);

                entity.Property(u => u.Role)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(u => u.IsActive)
                      .IsRequired()
                      .HasDefaultValue(true);

                entity.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_Users_Role",
                        "[Role] IN ('Admin', 'Customer')"
                    ));
            });

            // Cart configuration
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasKey(c => c.CartId);

                entity.HasOne(c => c.User)
                    .WithOne()
                    .HasForeignKey<Cart>(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(c => c.UserId)
                    .IsUnique();
            });

            // CartItem configuration
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasKey(ci => ci.CartItemId);

                entity.HasOne(ci => ci.Cart)
                    .WithMany(c => c.CartItems)
                    .HasForeignKey(ci => ci.CartId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ci => ci.Product)
                    .WithMany()
                    .HasForeignKey(ci => ci.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(ci => ci.Quantity)
                    .IsRequired();

                entity.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_CartItems_Quantity",
                        "[Quantity] > 0"));

                entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
                    .IsUnique();
            });

            // Product search indexes
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductName);

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.CategoryId);

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Price);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Stock)
                    .IsRequired()
                    .HasDefaultValue(0);

                entity.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_Products_Stock",
                        "[Stock] >= 0"));
            });
        }

    }
}