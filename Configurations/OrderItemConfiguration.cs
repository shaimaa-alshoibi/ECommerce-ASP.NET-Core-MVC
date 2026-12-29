using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC_Project.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(oi => new { oi.OrderId, oi.ProductId });

            builder.Property(oi => oi.Quantity)
                .IsRequired();

            builder.Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId);

            builder.HasData(
                new OrderItem { OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 800 },
                new OrderItem { OrderId = 1, ProductId = 3, Quantity = 1, UnitPrice = 120 },
                new OrderItem { OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 450 },
                new OrderItem { OrderId = 2, ProductId = 4, Quantity = 3, UnitPrice = 40 },
                new OrderItem { OrderId = 3, ProductId = 5, Quantity = 1, UnitPrice = 1500 },
                new OrderItem { OrderId = 3, ProductId = 6, Quantity = 2, UnitPrice = 40 }
            );
        }
    }
}