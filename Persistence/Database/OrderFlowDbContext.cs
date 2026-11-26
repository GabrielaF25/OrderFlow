using Domains.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Configurations;

namespace Persistence.Database;

public class OrderFlowDbContext: DbContext
{
	public DbSet<Product> Products => Set<Product>();
	public DbSet<Order> Orders  => Set<Order>();

	public OrderFlowDbContext(DbContextOptions<OrderFlowDbContext> options) : base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfiguration(new ProductConfiguration());
	}
}
