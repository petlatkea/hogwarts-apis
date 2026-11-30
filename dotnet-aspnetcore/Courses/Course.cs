using Hogwarts.Api.Students;
using Hogwarts.Api.Teachers;

namespace Hogwarts.Api.Courses;

public sealed record Course
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int SchoolYear { get; init; }
    public Teacher Teacher { get; init; } = null!;
    public IReadOnlyList<Student> Students { get; init; } = [];
}
