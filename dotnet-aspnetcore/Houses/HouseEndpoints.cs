using Hogwarts.Api.Common;

namespace Hogwarts.Api.Houses;

public static class HouseEndpoints
{
    public static IEndpointRouteBuilder MapHouseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/houses").WithTags("Houses");

        group.MapGet("/", async (HouseRepository repository) =>
            Results.Ok(await repository.FindAllAsync()));

        group.MapGet("/{id}", async (long id, HouseRepository repository) =>
            await repository.FindByIdAsync(id) is { } house
                ? Results.Ok(house)
                : Problems.NotFound("House", id));

        return app;
    }
}
