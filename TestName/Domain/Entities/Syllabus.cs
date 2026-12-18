namespace Domain.Entities;

public class Syllabus
{
    public long Id { get; set; }
    public long SubjectId { get; set; }
    public int Hours { get; set; }
    public int FormAttestationId { get; set; }
    public long GroupId { get; set; }

    public Subjects? Subject { get; set; }
    public FormAttestation? FormAttestation { get; set; }
    public Group? Group { get; set; }
    public IEnumerable<StudySyllabusAttestation>? StudySyllabusAttestations { get; set; }
}