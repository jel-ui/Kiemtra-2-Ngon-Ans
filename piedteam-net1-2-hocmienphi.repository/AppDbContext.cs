using Microsoft.EntityFrameworkCore;
using piedteam_net1_2_hocmienphi.repository.entity;

namespace piedteam_net1_2_hocmienphi.repository
{
    public class AppDbContext : DbContext
    {
        // public DbSet<Sample> Samples { get; set; }
        public DbSet<User>  Users { get; set; }
        public DbSet<Product>  Products { get; set; }
        public DbSet<Order>  Orders { get; set; }
        public DbSet<Category>  Categories { get; set; }
        public DbSet<ProductCategory>  ProductCategories { get; set; }
        public DbSet<OrderDetail>  OrderDetails { get; set; }
        
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(builder =>
            {
                builder.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
                builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
                builder.Property(u => u.Email).IsRequired();
                builder.Property(u => u.Role).IsRequired().HasMaxLength(20);
                
                builder.Property(u => u.Password).IsRequired();
                
                builder.HasIndex(u => u.Email)
                    .IsUnique()
                    .HasFilter("\"IsDeleted\" = false");
                
                builder
                    .HasMany(u => u.Products)
                    .WithOne(p => p.User)
                    .HasForeignKey(u => u.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasMany(u => u.Orders)
                    .WithOne(o => o.User)
                    .HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Category>(builder =>
            {
                builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
                
                builder
                    .HasMany(x => x.ProductCategories)
                    .WithOne(x => x.Category)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder.HasOne(x => x.Parent)
                    .WithMany(x => x.Children)
                    .HasForeignKey(x => x.ParentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<Product>(builder =>
            {
                builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
                builder.Property(c => c.Price).IsRequired().HasPrecision(18, 2);
                builder.Property(c => c.UserId).IsRequired();
                
                builder
                    .HasMany(x => x.OrderDetails)
                    .WithOne(x => x.Product)
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasMany(x => x.ProductCategories)
                    .WithOne(x => x.Product)
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ProductCategory>(builder =>
            {
                builder.Property(p => p.ProductId).IsRequired();
                builder.Property(p => p.CategoryId).IsRequired();
                
                builder
                    .HasOne(p => p.Product)
                    .WithMany(p => p.ProductCategories)
                    .HasForeignKey(p => p.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder.HasOne(p => p.Category)
                    .WithMany(c => c.ProductCategories)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<Order>(builder =>
            {
                builder.Property(o => o.UserId).IsRequired();
                builder.Property(o => o.Name).IsRequired().HasMaxLength(200);
                builder.Property(o => o.Status).IsRequired().HasMaxLength(20);
                builder.Property(o => o.TotalPrice).IsRequired().HasPrecision(18, 2);
                builder.Property(o => o.CreateAtUtc).IsRequired();
                
                builder
                    .HasOne(o => o.User)
                    .WithMany(o => o.Orders)
                    .HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasMany(o => o.OrderDetails)
                    .WithOne(o => o.Order)
                    .HasForeignKey(o => o.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<OrderDetail>(builder =>
            {
                builder.Property(o => o.OrderId).IsRequired();
                builder.Property(o => o.ProductId).IsRequired();
                builder.Property(o => o.ProductName).IsRequired().HasMaxLength(200);
                builder.Property(o => o.UnitPrice).IsRequired().HasPrecision(18, 2);
                builder.Property(o => o.Quantity).IsRequired();
                
                builder
                    .HasOne(o => o.Product)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(o => o.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasOne(o => o.Order)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(o => o.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }

    }
}
