namespace coif.Dtos;

public record CoiffeurDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Specialty { get; set; }
    public required string ContactNumber { get; set; }
}
