using System.ComponentModel.DataAnnotations;

namespace Hogwarts.Api.Students;

public sealed record StudentRequest
{
    [Required]
    public required string Name { get; init; }

    public required long HouseId { get; init; }

    [Range(1, 7)]
    public required int SchoolYear { get; init; }
}
