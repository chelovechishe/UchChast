namespace Domain.Entities;

public class Group
{
    public long Id { get; set; }
    public string GroupName { get; set; }
    public int? SpecialityId { get; set; }
    public int Year { get; set; }
    public string? EducationBase { get; set; }

    public Speciality? Speciality { get; set; }
    public IEnumerable<Syllabus>? Syllabi { get; set; }
    public IEnumerable<Student>? Students { get; set; }
}