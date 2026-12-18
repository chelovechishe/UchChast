namespace Domain.Entities
{
    public class Speciality
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty; // 09.02.07
        public string Name { get; set; } = string.Empty; // Информационные системы...
        public IEnumerable<Group>? Groups { get; set; }
    }
}