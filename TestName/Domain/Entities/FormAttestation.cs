namespace Domain.Entities
{
    public class FormAttestation
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<Syllabus>? Syllabi { get; set; }
    }
}
