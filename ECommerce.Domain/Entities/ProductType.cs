namespace ECommerce.Domain.Entities;

public class ProductType : BaseEntity
{
    public string Name { get; private set; } = null!;
    public ICollection<Product> products { get; private set; } = [];

    private ProductType() { }

    public static ProductType Create(Guid id, string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name, nameof(name));
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Id cannot be empty", nameof(id));
        }
        var productType = new ProductType       
        {
            Id = id,
            Name = name.Trim(),
        };
        return productType;
    }
}