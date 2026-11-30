using Hogwarts.Api.Common;
using Hogwarts.Api.Students;

namespace Hogwarts.Api.Courses;

public static class CourseEndpoints
{
    public static IEndpointRouteBuilder MapCourseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/courses").WithTags("Courses");

        group.MapGet("/", async (CourseRepository repository) =>
            Results.Ok(await repository.FindAllAsync()));

        group.MapGet("/{id}", async (long id, CourseRepository repository) =>
            await repository.FindByIdAsync(id) is { } course
                ? Results.Ok(course)
                : Problems.NotFound("Course", id));

        group.MapPost("/", async (CourseRequest request, CourseRepository repository) =>
            {
                var created = await repository.CreateAsync(request);
                return Results.Created($"/api/courses/{created.Id}", created);
            })
            .AddEndpointFilter<ValidationFilter<CourseRequest>>();

        group.MapPut("/{id}", async (long id, CourseRequest request, CourseRepository repository) =>
                await repository.UpdateAsync(id, request) is { } updated
                    ? Results.Ok(updated)
                    : Problems.NotFound("Course", id))
            .AddEndpointFilter<ValidationFilter<CourseRequest>>();

        group.MapDelete("/{id}", async (long id, CourseRepository repository) =>
            await repository.DeleteAsync(id)
                ? Results.NoContent()
                : Problems.NotFound("Course", id));

        group.MapPut("/{courseId}/students/{studentId}", async (
            long courseId, long studentId, CourseRepository courses, StudentRepository students) =>
        {
            if (!await courses.ExistsAsync(courseId))
            {
                return Problems.NotFound("Course", courseId);
            }

            if (!await students.ExistsAsync(studentId))
            {
                return Problems.NotFound("Student", studentId);
            }

            await courses.AddStudentAsync(courseId, studentId);
            return Results.NoContent();
        });

        group.MapDelete("/{courseId}/students/{studentId}", async (
            long courseId, long studentId, CourseRepository courses) =>
            await courses.RemoveStudentAsync(courseId, studentId)
                ? Results.NoContent()
                : Problems.NotFound($"Student {studentId} is not enrolled in course {courseId}"));

        return app;
    }
}
