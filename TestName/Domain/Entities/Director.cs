namespace Domain.Entities;

public class Director
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Patronymic { get; set; }
    public bool IsCurrent { get; set; } = true;

    public IEnumerable<Total>? Totals { get; set; }
}