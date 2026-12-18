namespace Domain.Entities
{
    public class Grade
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public IEnumerable<StudySyllabusAttestation>? StudySyllabusAttestations { get; set; }
        public IEnumerable<DemonstrationExam>? DemonstrationExam { get; set; }
        public IEnumerable<DiplomWork>? DiplomWorks { get; set; }
    }
}
