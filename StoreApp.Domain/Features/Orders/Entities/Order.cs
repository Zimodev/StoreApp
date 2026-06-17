using StoreApp.Domain.Customers.Entities;
using StoreApp.Domain.Common;

namespace StoreApp.Domain.Orders.Entities;

public class Order : BaseEntity
{
    public int CustomerId { get; private set; }

    public Customer? Customer { get; private set; }

    public decimal TotalPrice { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private readonly List<OrderItem> _items = new();

    public IReadOnlyCollection<OrderItem> Items => _items;

    private Order() { }

    public Order(int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentException("CustomerId is invalid");

        CustomerId = customerId;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddItem(int productId, decimal unitPrice, int quantity)
    {
        if (productId <= 0)
            throw new ArgumentException("Invalid product");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero");

        if (unitPrice <= 0)
            throw new ArgumentException("Invalid price");

        var existingItem = _items.FirstOrDefault(x => x.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            var item = new OrderItem(productId, quantity, unitPrice);
            _items.Add(item);
        }

        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        TotalPrice = _items.Sum(x => x.TotalPrice);
    }
}
