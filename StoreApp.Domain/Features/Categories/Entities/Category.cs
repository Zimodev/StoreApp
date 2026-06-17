using StoreApp.Domain.Common;
using StoreApp.Domain.Products.Entities;


namespace StoreApp.Domain.Categories.Entities;

public class Category : BaseEntity
{

    public string Name { get; private set; } = null!;
    public ICollection<Product> Products { get; private set; } = new List<Product>();



    private Category() { }


    public Category(string name)
    {
        SetName(name);
    }


    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name is required");
        }

        name = name.Trim();

        if (name.Length > 150)
            throw new ArgumentException("Category name cannot exceed 150 characters.");

        Name = name;
    }
}