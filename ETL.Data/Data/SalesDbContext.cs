using ETL.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ETL.Data.Data
{
    public class SalesDbContext : DbContext
    {
        public SalesDbContext(DbContextOptions<SalesDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<EtlLoadLog> ETLLoadLog { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(e => e.CategoryID);
                entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
                entity.HasIndex(e => e.CategoryName).IsUnique();
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.ToTable("Countries");
                entity.HasKey(e => e.CountryID);
                entity.Property(e => e.CountryName).HasMaxLength(100).IsRequired();
                entity.HasIndex(e => e.CountryName).IsUnique();
            });

            modelBuilder.Entity<City>(entity =>
            {
                entity.ToTable("Cities");
                entity.HasKey(e => e.CityID);
                entity.Property(e => e.CityName).HasMaxLength(100).IsRequired();
                entity.HasOne(e => e.Country).WithMany(c => c.Cities).HasForeignKey(e => e.CountryID);
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(e => e.CustomerID);
                entity.Property(e => e.CustomerID).ValueGeneratedNever();
                entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.Phone).HasMaxLength(50);
                entity.HasOne(e => e.City).WithMany(c => c.Customers).HasForeignKey(e => e.CityID);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(e => e.ProductID);
                entity.Property(e => e.ProductID).ValueGeneratedNever();
                entity.Property(e => e.ProductName).HasMaxLength(150).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.Category).WithMany(c => c.Products).HasForeignKey(e => e.CategoryID);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(e => e.OrderID);
                entity.Property(e => e.OrderID).ValueGeneratedNever();
                entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
                entity.HasOne(e => e.Customer).WithMany(c => c.Orders).HasForeignKey(e => e.CustomerID);
            });

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.ToTable("OrderDetails");
                entity.HasKey(e => e.DetailID);
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.Order).WithMany(o => o.OrderDetails).HasForeignKey(e => e.OrderID);
                entity.HasOne(e => e.Product).WithMany(p => p.OrderDetails).HasForeignKey(e => e.ProductID);
            });

            modelBuilder.Entity<EtlLoadLog>(entity =>
            {
                entity.ToTable("ETLLoadLog");
                entity.HasKey(e => e.LogID);
            });
        }
    }
}
