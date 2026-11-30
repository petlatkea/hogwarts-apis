namespace Hogwarts.Api.Houses;

public sealed record House
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Founder { get; init; } = string.Empty;
    public string Color1 { get; init; } = string.Empty;
    public string Color2 { get; init; } = string.Empty;
}
