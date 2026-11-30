namespace Hogwarts.Api.Common;

public static class Problems
{
    public static IResult NotFound(string resource, long id) =>
        Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            detail: $"{resource} with id {id} not found");

    public static IResult NotFound(string detail) =>
        Results.Problem(statusCode: StatusCodes.Status404NotFound, detail: detail);
}
