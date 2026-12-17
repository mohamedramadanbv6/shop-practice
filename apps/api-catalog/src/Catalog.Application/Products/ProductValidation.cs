using Catalog.Application.Common;

namespace Catalog.Application.Products;

/// <summary>
/// Shape checks on a new product: everything that can be decided without the
/// database. A duplicate SKU needs the database, so it is checked in
/// <see cref="ProductService"/> and reported through the same field.
/// </summary>
public static class ProductValidation
{
    public const int SkuMaxLength = 40;
    public const int NameMaxLength = 100;
    public const int CategoryMaxLength = 60;

    public static IReadOnlyList<ValidationError> Validate(CreateProductCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new List<ValidationError>();

        if (string.IsNullOrWhiteSpace(command.Sku))
        {
            errors.Add(new ValidationError("sku", "SKU is required."));
        }
        else if (command.Sku.Trim().Length > SkuMaxLength)
        {
            errors.Add(new ValidationError("sku", $"SKU must be {SkuMaxLength} characters or fewer."));
        }

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            errors.Add(new ValidationError("name", "Name is required."));
        }
        else if (command.Name.Trim().Length > NameMaxLength)
        {
            errors.Add(new ValidationError("name", $"Name must be {NameMaxLength} characters or fewer."));
        }

        if (string.IsNullOrWhiteSpace(command.Category))
        {
            errors.Add(new ValidationError("category", "Category is required."));
        }
        else if (command.Category.Trim().Length > CategoryMaxLength)
        {
            errors.Add(new ValidationError("category", $"Category must be {CategoryMaxLength} characters or fewer."));
        }

        if (command.Price <= 0)
        {
            errors.Add(new ValidationError("price", "Price must be greater than zero."));
        }

        if (command.Stock < 0)
        {
            errors.Add(new ValidationError("stock", "Stock cannot be negative."));
        }

        return errors;
    }
}
