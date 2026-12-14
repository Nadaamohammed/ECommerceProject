namespace ECommerce.Domain.Entities;

public class Product : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 500;
    public const int MaxPictureUrlLength = 200;
    public string Name { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public string PictureUrl { get; private set; } = null!;

    public decimal Price { get; private set; }

    public Guid ProductBrandId { get; private set; }

    public ProductBrand ProductBrand { get; private set; } = null!;

    public Guid ProductTypeId { get; private set; }

    public ProductType ProductType { get; private set; } = null!;


    // EF Core Constructor
    private Product()
    {
    }

    // Create Product
    public Product(
        string name,
        string description,
        string pictureUrl,
        decimal price,
        Guid productBrandId,
        Guid productTypeId)
    {
        SetName(name);
        SetDescription(description);
        SetPictureUrl(pictureUrl);
        SetPrice(price);

        if (productBrandId == Guid.Empty)
            throw new ArgumentException("Invalid product brand.");

        if (productTypeId == Guid.Empty)
            throw new ArgumentException("Invalid product type.");

        ProductBrandId = productBrandId;
        ProductTypeId = productTypeId;
    }

    // Update Product Information
    public void UpdateInformation(
        string name,
        string description,
        string pictureUrl)
    {
        SetName(name);
        SetDescription(description);
        SetPictureUrl(pictureUrl);
    }

    // Change Price
    public void ChangePrice(decimal newPrice)
    {
        SetPrice(newPrice);
    }

    // Change Brand
    public void ChangeBrand(Guid newBrandId)
    {
        if (newBrandId == Guid.Empty)
            throw new ArgumentException("Invalid product brand.");

        ProductBrandId = newBrandId;
    }

    // Change Product Type
    public void ChangeProductType(Guid newTypeId)
    {
        if (newTypeId == Guid.Empty)
            throw new ArgumentException("Invalid product type.");

        ProductTypeId = newTypeId;
    }

    // Validation Methods
    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (name.Length > Product.MaxNameLength)
            throw new ArgumentException($"Product name cannot exceed {Product.MaxNameLength} characters.");

        Name = name.Trim();
    }

    private void SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Product description is required.");

        if (description.Length > Product.MaxDescriptionLength)
            throw new ArgumentException($"Description cannot exceed {Product.MaxDescriptionLength} characters.");

        Description = description.Trim();
    }

    private void SetPictureUrl(string pictureUrl)
    {
        if (string.IsNullOrWhiteSpace(pictureUrl))
            throw new ArgumentException("Product picture is required.");

        PictureUrl = pictureUrl.Trim();
    }

    private void SetPrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        Price = price;
    }
}
