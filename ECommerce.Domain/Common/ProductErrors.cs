using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Common;

public class ProductErrors
{
    public static Error NotFound =>
        Error.Notfound(
            "Product.NotFound",
            "Product not found.");

    public static Error NameRequired =>
        Error.Validation(
            "Product.Name.Required",
            "Product name is required.");

    public static Error NameMaxLength =>
        Error.Validation(
            "Product.Name.MaxLength",
            "Product name cannot exceed 100 characters.");

    public static Error DescriptionRequired =>
        Error.Validation(
            "Product.Description.Required",
            "Product description is required.");

    public static Error DescriptionMaxLength =>
        Error.Validation(
            "Product.Description.MaxLength",
            "Product description cannot exceed 500 characters.");

    public static Error PictureUrlRequired =>
        Error.Validation(
            "Product.PictureUrl.Required",
            "Product picture is required.");

    public static Error PriceInvalid =>
        Error.Validation(
            "Product.Price.Invalid",
            "Product price must be greater than zero.");

    public static Error BrandIdInvalid =>
        Error.Validation(
            "Product.BrandId.Invalid",
            "Product brand is required.");

    public static Error ProductTypeIdInvalid =>
        Error.Validation(
            "Product.ProductTypeId.Invalid",
            "Product type is required.");
}
