namespace Domains.Entities;

public class Product
{
	public int Id { get; private set; }
	public string Name { get; private set; } = null!;
	public string? Description { get; private set; }
	public decimal Price { get; private set; }
	public int Stock { get; private set; }

	private Product() { }

	public static  Product Create(string name,  string? description, decimal price, int stock)
	{
		if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("The product must have a name",nameof(name));

		if (price < 0) throw new ArgumentOutOfRangeException(nameof(price),"Price  be greater or equal with0");

		if (stock < 0) throw new ArgumentOutOfRangeException(nameof(stock),"Stock must be greater or equal with 0");

		return new Product()
		{
			Name = name,
			Description = description,
			Price = price,
			Stock = stock,
		};
	}

	public void ReserveStock(int quantity)
	{
		if (quantity <= 0)
			throw new ArgumentOutOfRangeException(nameof(quantity),"The quantity cannot be less or equal to 0");
		if(quantity > Stock)
			throw new InvalidOperationException("The quantity cannot be greater than stock");
		Stock -= quantity;
	}

	public void ChangePrice(decimal newPrice)
	{
		if (newPrice < 0)
			throw new ArgumentOutOfRangeException(nameof(newPrice), "The new price cannot be lower than 0");

		Price = newPrice;
	}
}
