using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC_Project.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        void IEntityTypeConfiguration<Order>.Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(o => o.Status)
           .IsRequired()
           .HasMaxLength(50);

            builder.Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Order { Id = 1, OrderDate = new DateTime(2026, 12, 5), TotalAmount = 1720, Status = "Completed", CustomerId = 1 },
                new Order { Id = 2, OrderDate = new DateTime(2026, 12, 6), TotalAmount = 570, Status = "Pending", CustomerId = 2 },
                new Order { Id = 3, OrderDate = new DateTime(2026, 12, 7), TotalAmount = 1580, Status = "Processing", CustomerId = 3 }
            );
        }
    }
}