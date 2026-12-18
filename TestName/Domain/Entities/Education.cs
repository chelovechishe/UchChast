namespace Domain.Entities
{
    public class Education
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public IEnumerable<Student>? Students { get; set; }
    }
}
