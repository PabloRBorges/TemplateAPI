using TemplateAPI.Domain.Common;

namespace TemplateAPI.Domain.Products;

public class Product : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string Category { get; private set; } = string.Empty;

    private Product() { }

    public Product(string name, string description, decimal price, int stock, string category)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        Category = category;
    }

    public void Update(string name, string description, decimal price, int stock, string category, string? updatedBy = null)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        Category = category;
        Update(updatedBy);
    }

    public void UpdateStock(int newStock, string? updatedBy = null)
    {
        Stock = newStock;
        Update(updatedBy);
    }

    public void Deactivate(string? updatedBy = null)
    {
        IsActive = false;
        Update(updatedBy);
    }

    public void Activate(string? updatedBy = null)
    {
        IsActive = true;
        Update(updatedBy);
    }
}
