using System.ComponentModel.DataAnnotations;

namespace Hogwarts.Api.Common;

/// <summary>
/// Endpoint filter that validates the request body of type <typeparamref name="T"/> with
/// DataAnnotations and short-circuits with a 400 validation problem when it is invalid.
/// </summary>
public sealed class ValidationFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var model = context.Arguments.OfType<T>().FirstOrDefault();
        if (model is null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                detail: "A request body is required.");
        }

        var results = new List<ValidationResult>();
        if (Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true))
        {
            return await next(context);
        }

        var errors = results
            .SelectMany(
                r => r.MemberNames.DefaultIfEmpty(string.Empty),
                (r, member) => (member, message: r.ErrorMessage ?? "Invalid value."))
            .GroupBy(x => x.member)
            .ToDictionary(g => g.Key, g => g.Select(x => x.message).ToArray());

        return Results.ValidationProblem(errors);
    }
}
