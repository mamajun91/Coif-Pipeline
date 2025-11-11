namespace coif.Dtos;

public record UpdatedCoiffeurDto
{
    public required string Name { get; init; }
    public required string Specialty { get; init; }
    public required string ContactNumber { get; init; }
}

