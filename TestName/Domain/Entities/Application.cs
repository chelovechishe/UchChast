using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public enum ComplianceStatus
    {
        Green = 0,   // Соответствует — рекомендовано принять
        Yellow = 1,  // На грани — рекомендовано проверить
        Red = 2      // Почти не соответствует — рекомендовано отказать
    }

    public enum ApplicationStatus
    {
        Pending = 0,    // Новая
        Approved = 1,   // Принята
        Rejected = 2    // Отклонена
    }

    public class Application
    {
        public long Id { get; set; }

        [Required] public string Surname { get; set; } = string.Empty;
        [Required] public string Name { get; set; } = string.Empty;
        [Required] public string Patronymic { get; set; } = string.Empty;
        [Required] public DateTime BirthDate { get; set; }

        [StringLength(20)] public string? Phone { get; set; }
        [StringLength(100)] public string? Email { get; set; }

        [StringLength(4)] public string? PassportSeries { get; set; }
        [StringLength(6)] public string? PassportNumber { get; set; }
        [StringLength(14)] public string? SnilsNumber { get; set; }

        public int? EducationId { get; set; }       // уровень образования
        public string? OrganizationName { get; set; } // учебное заведение
        public string? Series { get; set; }
        public string? Number { get; set; }
        public DateTime? IssueDate { get; set; }
        public double? AverageScore { get; set; }


        public string? Comment { get; set; }        // комментарий абитуриента

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        [StringLength(500)] public string? RejectReason { get; set; }

        public Education? Education { get; set; }
    }
}