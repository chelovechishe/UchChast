namespace Domain.Entities;

public class Declension
{
    public long Id { get; set; }
    public long StudentId { get; set; }
    public string? PartOfName { get; set; }
    public string? Nominative { get; set; }
    public string? Genitive { get; set; }
    public string? Dative { get; set; }
    public string? Accusative { get; set; }
    public string? Instrumental { get; set; }
    public string? Prepositional { get; set; }

    public Student? Student { get; set; }
}