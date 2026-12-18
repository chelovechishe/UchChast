namespace Domain.Entities
{
    public class EducationForm
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Очная, Заочная
        public IEnumerable<Student>? Students { get; set; }
    }
}