namespace coif.Dtos;

public record CreateCoiffeurDto
{
    public required string Name { get; set; }
    public required string Specialty { get; set; }
    public required string ContactNumber { get; set; }
}
