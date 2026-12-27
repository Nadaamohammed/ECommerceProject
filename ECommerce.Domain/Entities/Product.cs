using ECommerce.Domain.Common;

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
    public Result ChangePrice(decimal newPrice)
    {
        return SetPrice(newPrice);
    }

    // Change Brand
    public Result ChangeBrand(Guid newBrandId)
    {
        if (newBrandId == Guid.Empty)
            return Result.Failure(ProductErrors.BrandIdInvalid);

        ProductBrandId = newBrandId;
        return Result.Success();
    }

    // Change Product Type
    public Result ChangeProductType(Guid newTypeId)
    {
        if (newTypeId == Guid.Empty)
            return Result.Failure(ProductErrors.ProductTypeIdInvalid);

        ProductTypeId = newTypeId;
        return Result.Success();
    }

    // Validation Methods
    private Result SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(ProductErrors.NameRequired);

        if (name.Length > Product.MaxNameLength)
            return Result.Failure(ProductErrors.NameMaxLength);

        Name = name.Trim();
        return Result.Success();
    }

    private Result SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return Result.Failure(ProductErrors.DescriptionRequired);

        if (description.Length > Product.MaxDescriptionLength)
            return Result.Failure(ProductErrors.DescriptionMaxLength);

        Description = description.Trim();
        return Result.Success();
    }

    private Result SetPictureUrl(string pictureUrl)
    {
        if (string.IsNullOrWhiteSpace(pictureUrl))
            return Result.Failure(ProductErrors.PictureUrlRequired  );

        PictureUrl = pictureUrl.Trim();
        return Result.Success();
    }

    private Result SetPrice(decimal price)
    {
        if (price <= 0)
            return Result.Failure(ProductErrors.PriceInvalid);

        Price = price;
        return Result.Success();
    }
}
