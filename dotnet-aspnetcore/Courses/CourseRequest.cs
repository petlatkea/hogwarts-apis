using System.ComponentModel.DataAnnotations;

namespace Hogwarts.Api.Courses;

public sealed record CourseRequest
{
    [Required]
    public required string Name { get; init; }

    [Range(1, 7)]
    public required int SchoolYear { get; init; }

    public required long TeacherId { get; init; }
}
