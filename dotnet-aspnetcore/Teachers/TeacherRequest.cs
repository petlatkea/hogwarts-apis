using System.ComponentModel.DataAnnotations;

namespace Hogwarts.Api.Teachers;

public sealed record TeacherRequest
{
    [Required]
    public required string Name { get; init; }

    public required long HouseId { get; init; }
}
