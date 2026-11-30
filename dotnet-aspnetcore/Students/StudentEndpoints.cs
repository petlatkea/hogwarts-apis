using Hogwarts.Api.Common;

namespace Hogwarts.Api.Students;

public static class StudentEndpoints
{
    public static IEndpointRouteBuilder MapStudentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/students").WithTags("Students");

        group.MapGet("/", async (StudentRepository repository) =>
            Results.Ok(await repository.FindAllAsync()));

        group.MapGet("/{id}", async (long id, StudentRepository repository) =>
            await repository.FindByIdAsync(id) is { } student
                ? Results.Ok(student)
                : Problems.NotFound("Student", id));

        group.MapPost("/", async (StudentRequest request, StudentRepository repository) =>
            {
                var created = await repository.CreateAsync(request);
                return Results.Created($"/api/students/{created.Id}", created);
            })
            .AddEndpointFilter<ValidationFilter<StudentRequest>>();

        group.MapPut("/{id}", async (long id, StudentRequest request, StudentRepository repository) =>
                await repository.UpdateAsync(id, request) is { } updated
                    ? Results.Ok(updated)
                    : Problems.NotFound("Student", id))
            .AddEndpointFilter<ValidationFilter<StudentRequest>>();

        group.MapDelete("/{id}", async (long id, StudentRepository repository) =>
            await repository.DeleteAsync(id)
                ? Results.NoContent()
                : Problems.NotFound("Student", id));

        return app;
    }
}
