namespace Domains.Entities;

public class Order
{
	public int Id { get; private set; }
	public int ProductId { get; private set; }
	public int Quantity { get; private set; }
	public decimal UnitPrice { get; private set; }
	public decimal Total => UnitPrice * Quantity;

	private Order() { }

	public static Order Create(int productId, int quantity, decimal unitPrice)
	{
		if(productId <= 0)
			throw new ArgumentOutOfRangeException(nameof(productId), "Product Id must be greater than 0.");

		if (quantity <= 0)
			throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than 0.");

		if (unitPrice < 0)
			throw new ArgumentOutOfRangeException(nameof(unitPrice), "UnitPrice must be greater or equal to 0.");

		return new Order()
		{
			ProductId = productId,
			Quantity = quantity,
			UnitPrice = unitPrice
		};
	}
}
