using Hogwarts.Api.Common;

namespace Hogwarts.Api.Teachers;

public static class TeacherEndpoints
{
    public static IEndpointRouteBuilder MapTeacherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/teachers").WithTags("Teachers");

        group.MapGet("/", async (TeacherRepository repository) =>
            Results.Ok(await repository.FindAllAsync()));

        group.MapGet("/{id}", async (long id, TeacherRepository repository) =>
            await repository.FindByIdAsync(id) is { } teacher
                ? Results.Ok(teacher)
                : Problems.NotFound("Teacher", id));

        group.MapPost("/", async (TeacherRequest request, TeacherRepository repository) =>
            {
                var created = await repository.CreateAsync(request);
                return Results.Created($"/api/teachers/{created.Id}", created);
            })
            .AddEndpointFilter<ValidationFilter<TeacherRequest>>();

        group.MapPut("/{id}", async (long id, TeacherRequest request, TeacherRepository repository) =>
                await repository.UpdateAsync(id, request) is { } updated
                    ? Results.Ok(updated)
                    : Problems.NotFound("Teacher", id))
            .AddEndpointFilter<ValidationFilter<TeacherRequest>>();

        group.MapDelete("/{id}", async (long id, TeacherRepository repository) =>
            await repository.DeleteAsync(id)
                ? Results.NoContent()
                : Problems.NotFound("Teacher", id));

        return app;
    }
}
