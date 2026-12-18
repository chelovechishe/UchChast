namespace Domain.Entities
{
    public class AdmissionRequirement
    {
        public int Id { get; set; }

        public double MinAverageScore { get; set; } = 3.0;   // минимальный средний балл
        public int? MinEducationId { get; set; }              // минимальный уровень образования
        public DateTime? MinBirthDate { get; set; }           // не младше этой даты (или null — без ограничения)
        public bool RequirePassport { get; set; } = true;
        public bool RequireSnils { get; set; } = true;
        public bool RequireEducationDoc { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public Education? MinEducation { get; set; }
    }
}