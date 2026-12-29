using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC_Project.Configurations
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        void IEntityTypeConfiguration<Cart>.Configure(EntityTypeBuilder<Cart> builder)
        {
            //Cart CartItem one-to-many relationship
          
               builder.HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

               builder.HasData(
              new Cart { Id = 1, CreatedAt = new DateTime(2026, 12, 1), CustomerId = 1 },
              new Cart { Id = 2, CreatedAt = new DateTime(2026, 12, 2), CustomerId = 2 },
              new Cart { Id = 3, CreatedAt = new DateTime(2026, 12, 3), CustomerId = 3 }
          );
        }
    }
}
