namespace Domain.Entities
{
    public class Subjects
    {
        public long Id { get; set; }
        public string Name { get; set; }

        public IEnumerable<Syllabus>? Syllabi { get; set; }
    }
}
