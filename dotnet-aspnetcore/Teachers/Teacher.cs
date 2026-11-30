using Hogwarts.Api.Houses;

namespace Hogwarts.Api.Teachers;

public sealed record Teacher
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public House House { get; init; } = null!;
}
