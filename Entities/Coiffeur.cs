namespace coif.Entities;

public class Coiffeur
{
    public  int Id { get; set; }
    public string? Address { get; set; }
    public required string Name { get; set; }
    public required string Specialty { get; set; }
    public required string ContactNumber { get; set; }
}
