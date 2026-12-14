namespace ECommerce.Domain.Entities;

public class ProductBrand : BaseEntity
{
    public string Name { get; private set; } = null!;
    public ICollection<Product> products { get; private set; } = [];

    //reach domain model

    private ProductBrand() { }

    public static ProductBrand Create(Guid id, string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name, nameof(name));
        if(id == Guid.Empty)
        {
            throw new ArgumentException("Id cannot be empty", nameof(id));
        }
        var productBrand = new ProductBrand
        {
            Id = id,
            Name = name.Trim(),
        };
        return productBrand;
    }

}