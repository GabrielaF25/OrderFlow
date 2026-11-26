using Domains.Entities;

namespace Domanin.Tests.PorductTests;

public class ReserveStockTests
{
	[Test]
	public void ReserveStock_Should_ThrowException_WhenQuantityExceedsStock()
	{
		//Arrange 
		var product = Product.Create("Shoes", null, 12m, 2);

		// Act 

		var exceptions = Assert.Throws<InvalidOperationException>(() => product.ReserveStock(3));

		//Assert

		Assert.That(exceptions.Message, Is.EqualTo("The quantity cannot be greater than stock"));
		Assert.That(product.Stock, Is.EqualTo(2));
	}

	[Test]
	public void ReserveStock_Should_ThrowException_WhenquantityIsNegative()
	{
		//Arrange 
		var product = Product.Create("Shoes", null, 12m, 2);

		// Act 

		var exceptions = Assert.Throws<ArgumentOutOfRangeException>(() => product.ReserveStock(-1));

		//Assert

		Assert.That(exceptions!.ParamName, Is.EqualTo("quantity"));
		Assert.That(product.Stock, Is.EqualTo(2));
	}

	[Test]
	public void ReserveStock_Should_BeLower()
	{
		//Arrange 
		var product = Product.Create("Shoes", null, 12m, 2);

		// Act 

		product.ReserveStock(1);

		//Assert

		Assert.That(product.Stock, Is.EqualTo(1));
	}
}
