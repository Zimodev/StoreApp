using StoreApp.Domain.Common;

namespace StoreApp.Domain.Orders.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; private set; }

    public Order? Order { get; private set; }

    public int ProductId { get; private set; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal TotalPrice { get; private set; }

    private OrderItem() { }

    public OrderItem(int productId, int quantity, decimal unitPrice)
    {
        if (productId <= 0)
            throw new ArgumentException("Invalid product");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero");

        if (unitPrice <= 0)
            throw new ArgumentException("Invalid price");

        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;

        CalculateTotal();
    }

    public void IncreaseQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Invalid quantity");

        Quantity += quantity;

        CalculateTotal();
    }

    private void CalculateTotal()
    {
        TotalPrice = Quantity * UnitPrice;
    }
}
