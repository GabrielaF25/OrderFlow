using Domains.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
	public void Configure(EntityTypeBuilder<Product> builder)
	{
		builder.ToTable("Products");
		builder.HasKey(product => product.Id);
		builder.Property(product => product.Name)
			.IsRequired();
		builder.Property(product => product.Price)
			.IsRequired();
		builder.Property(product => product.Stock)
			.IsRequired();

	}
}
