using Domains.Entities;

namespace Domanin.Tests.PorductTests;

public class ChangePrice
{
	[Test]

	public void ChangePrice_ShouldThrowExceptions_WhenCallWithNegativePrice()
	{
		//Arrange

		var product = Product.Create("Shoes", null, 12m, 2);

		//Act

		var exception = Assert.Throws<ArgumentOutOfRangeException>(() => product.ChangePrice(-1));

		//Assert
		Assert.That(exception.ParamName, Is.EqualTo("newPrice"));
		Assert.That(product.Price, Is.EqualTo(12m));
	}

	[Test]
	public void ChangePrice_ShouldChangePrince()
	{
		//Arrange

		var product = Product.Create("Shoes", null, 12m, 2);

		//Act

		product.ChangePrice(13);

		//Assert
		Assert.That(product.Price, Is.EqualTo(13m));
	}

	[Test]
	public void ChangePrice_ShouldChangePrincein0()
	{
		//Arrange

		var product = Product.Create("Shoes", null, 12m, 2);

		//Act

		product.ChangePrice(0);

		//Assert
		Assert.That(product.Price, Is.EqualTo(0));
	}
}
