using Catalog.Api.Contracts;
using Catalog.Application.Common;
using Catalog.Application.Products;

namespace Catalog.Api.Http;

/// <summary>
/// The seam between the use cases and HTTP. Two jobs: turn application results
/// into contracts, and turn a <see cref="Result{T}"/> into a status code.
/// </summary>
internal static class ApiMapping
{
    internal static ProductResponse ToResponse(this ProductDto product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductResponse(
            product.Id,
            product.Sku,
            product.Name,
            product.Category,
            product.Price,
            product.Stock,
            product.StockStatus);
    }

    /// <summary>
    /// A use case returns the value, a validation failure, or "not found". This is
    /// the one place that decides which HTTP status each means.
    /// </summary>
    internal static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult> onSuccess, string conflictTitle)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(onSuccess);

        return result.Status switch
        {
            ResultStatus.Success => onSuccess(result.Value!),
            ResultStatus.Invalid => Results.ValidationProblem(ToValidationDictionary(result.ValidationErrors)),
            ResultStatus.NotFound => Results.NotFound(),
            ResultStatus.Conflict => Results.Problem(
                title: conflictTitle,
                detail: result.ConflictDetail,
                statusCode: StatusCodes.Status409Conflict),
            _ => throw new InvalidOperationException($"Unhandled result status '{result.Status}'."),
        };
    }

    private static Dictionary<string, string[]> ToValidationDictionary(IReadOnlyList<ValidationError> errors)
    {
        var byField = new Dictionary<string, string[]>(StringComparer.Ordinal);

        foreach (var group in errors.GroupBy(error => error.Field, StringComparer.Ordinal))
        {
            byField[group.Key] = group.Select(error => error.Message).ToArray();
        }

        return byField;
    }
}
