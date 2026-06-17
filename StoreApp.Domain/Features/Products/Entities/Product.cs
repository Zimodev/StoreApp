using StoreApp.Domain.Common;
using StoreApp.Domain.Categories.Entities;


namespace StoreApp.Domain.Products.Entities;

public class Product : BaseEntity
{

    public string Name { get; private set; } = null!;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public int CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;



    private Product() { }

    public Product(string name, decimal price, int stock, int categoryId)
    {
        SetName(name);
        SetPrice(price);
        SetStock(stock);

        if (categoryId <= 0)
            throw new ArgumentException("CategoryId must be valid");

        CategoryId = categoryId;

    }


    public void SetName(string name)
    {
        name = name?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required");
        }

        if (name.Length > 150)
        {
            throw new ArgumentException("Name cannot exceed 150 characters");
        }


        Name = name;
    }

    public void SetPrice(decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentException("Price must be greater than zero");
        }


        Price = price;
    }

    public void SetStock(int stock)
    {
        if (stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative");
        }


        Stock = stock;
    }


    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Invalid quantity");

        if (Stock < quantity)
            throw new InvalidOperationException("Not enough stock");

        Stock -= quantity;
    }


    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero");

        Stock += quantity;
    }

}