using System;
using Microsoft.EntityFrameworkCore;
using Ecom.Core.Entities.Product;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.infrastructure.Data.Config
{
  public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Description).IsRequired();
           
            builder.Property(x => x.NewPrice).HasColumnType("decimal(18,2)");
            builder.HasData(
              new Product { Id = 1, Name = "jkhj", Description = "jskd",CategoryId =1,NewPrice=12 }
              );
        }
    }
}
