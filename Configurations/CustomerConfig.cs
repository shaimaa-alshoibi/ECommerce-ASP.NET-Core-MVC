using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC_Project.Configurations
{
    public class CustomerConfig : IEntityTypeConfiguration<Customer>
    {
     
        void IEntityTypeConfiguration<Customer>.Configure(EntityTypeBuilder<Customer> builder)
        {
            // Customer - Cart (One-to-One)
            builder.HasOne(c => c.Cart)
                .WithOne(c => c.Customer)
                .HasForeignKey<Cart>(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Customer - Addresses (One-to-Many)
            builder.HasMany(c => c.Addresses)
                .WithOne(a => a.Customer)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer - Orders (One-to-Many)
            builder.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(c => c.FullName)
            .IsRequired()
            .HasMaxLength(100);

            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasData(
                new Customer { Id = 1, FullName = "Ahmed Ali", Email = "ahmed@example.com", PasswordHash = "DemoHash1", Phone = "771234567" },
                new Customer { Id = 2, FullName = "Sara Mohammed", Email = "sara@example.com", PasswordHash = "DemoHash2", Phone = "772345678" },
                new Customer { Id = 3, FullName = "Khalid Hassan", Email = "khalid@example.com", PasswordHash = "DemoHash3", Phone = "773456789" }
            );
        }
    }
}
