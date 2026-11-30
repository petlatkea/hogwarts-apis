using Hogwarts.Api.Houses;

namespace Hogwarts.Api.Students;

// Not sealed: CourseRepository derives a private row type from it to carry the course id.
public record Student
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int SchoolYear { get; init; }
    public House House { get; init; } = null!;
}
