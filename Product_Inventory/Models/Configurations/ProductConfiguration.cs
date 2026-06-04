using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Product_Inventory.Models.Entities;

namespace Product_Inventory.Models.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Price).IsRequired();
    }
}
