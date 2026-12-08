using ASP_Core_CRUD_Example.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP_Core_CRUD_Example.Data
{
    public class SalesOrderDbContext : DbContext
    {
        public SalesOrderDbContext(DbContextOptions<SalesOrderDbContext> options) : base(options)
        {
        }

        public DbSet<SalesOrderHeader> SalesOrderHeaders => Set<SalesOrderHeader>();

        public DbSet<SalesOrderDetail> SalesOrderDetails => Set<SalesOrderDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SalesOrderHeader>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.CustomerName)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(x => x.TotalAmount)
                    .HasColumnType("decimal(18,2)");

                entity.HasMany(x => x.OrderDetails)
                    .WithOne(x => x.OrderHeader)
                    .HasForeignKey(x => x.OrderHeaderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Navigation(x => x.OrderDetails)
                    .HasField("_orderDetails")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });

            modelBuilder.Entity<SalesOrderDetail>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.ProductName)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(x => x.Price)
                    .HasColumnType("decimal(18,2)");

                entity.Property(x => x.Amount)
                    .HasColumnType("decimal(18,2)");
            });
        }
    }
}
