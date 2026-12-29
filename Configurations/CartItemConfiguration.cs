using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC_Project.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            // Composite Primary Key
            builder.HasKey(ci => new { ci.CartId, ci.ProductId });

            // Properties
            builder.Property(ci => ci.Quantity)
                .IsRequired();

            // Cart - CartItem
            builder.HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - CartItem
            builder.HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId);

            // Seed Data
            builder.HasData(
                new CartItem { CartId = 1, ProductId = 1, Quantity = 2 },
                new CartItem { CartId = 1, ProductId = 3, Quantity = 1 },
                new CartItem { CartId = 2, ProductId = 2, Quantity = 1 },
                new CartItem { CartId = 2, ProductId = 4, Quantity = 3 },
                new CartItem { CartId = 3, ProductId = 5, Quantity = 1 },
                new CartItem { CartId = 3, ProductId = 6, Quantity = 2 }
            );
        }
    }
}