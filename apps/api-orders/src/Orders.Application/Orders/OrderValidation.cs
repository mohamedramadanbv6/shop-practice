using Orders.Application.Common;

namespace Orders.Application.Orders;

/// <summary>
/// Everything about a new order that can be decided without the database.
/// Each message is written for the person filling the form, and the field name
/// matches the JSON property so the client can put the message under the right
/// input.
/// </summary>
public static class OrderValidation
{
    public const int CustomerNameMaxLength = 100;
    public const int SkuMaxLength = 40;
    public const int QuantityMaximum = 1000;

    public static IReadOnlyList<ValidationError> Validate(CreateOrderCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new List<ValidationError>();

        if (string.IsNullOrWhiteSpace(command.CustomerName))
        {
            errors.Add(new ValidationError("customerName", "Customer name is required."));
        }
        else if (command.CustomerName.Trim().Length > CustomerNameMaxLength)
        {
            errors.Add(new ValidationError("customerName", $"Customer name must be {CustomerNameMaxLength} characters or fewer."));
        }

        if (string.IsNullOrWhiteSpace(command.ProductSku))
        {
            errors.Add(new ValidationError("productSku", "Product SKU is required."));
        }
        else if (command.ProductSku.Trim().Length > SkuMaxLength)
        {
            errors.Add(new ValidationError("productSku", $"Product SKU must be {SkuMaxLength} characters or fewer."));
        }

        if (command.Quantity <= 0)
        {
            errors.Add(new ValidationError("quantity", "Quantity must be greater than zero."));
        }
        else if (command.Quantity > QuantityMaximum)
        {
            errors.Add(new ValidationError("quantity", $"Quantity must be {QuantityMaximum} or fewer."));
        }

        if (command.UnitPrice <= 0)
        {
            errors.Add(new ValidationError("unitPrice", "Unit price must be greater than zero."));
        }

        return errors;
    }
}
