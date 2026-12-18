namespace Domain.Entities;

public class Total
{
    public long Id { get; set; }
    public long? StudentId { get; set; }
    public long? DemonstrationExamId { get; set; }
    public long? DiplomaId { get; set; }
    public long? DiplomaWorkId { get; set; }
    public long? DirectorId { get; set; }

    public Student? Student { get; set; }
    public DemonstrationExam? DemonstrationExam { get; set; }
    public Diploma? Diploma { get; set; }
    public DiplomWork? DiplomaWork { get; set; }
    public Director? Director { get; set; }
}