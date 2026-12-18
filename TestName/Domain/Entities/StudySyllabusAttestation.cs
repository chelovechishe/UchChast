namespace Domain.Entities;

public class StudySyllabusAttestation
{
    public long Id { get; set; }

    public long StudentId { get; set; }
    public long SyllabusId { get; set; }
    public int GradeId { get; set; }

    public Student? Student { get; set; }
    public Syllabus? Syllabus { get; set; }
    public Grade? Grade { get; set; }
}