using Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.AdditionalClasses
{
    public class EducationDocument
    {
        public EducationDocument(string organizationName, string series, string number, DateTime issueDate)
        {
            OrganizationName = organizationName;
            Series = series;
            Number = number;
            IssueDate = issueDate;
        }
        public EducationDocument(){}

        [StringLength(300, ErrorMessage = "Слишком длинное наименование")]
        public string OrganizationName { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^[А-Яа-яЁё0-9\-]+$", ErrorMessage = "Серия может содержать буквы, цифры и дефис")]
        public string? Series { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^[А-Яа-яЁё0-9\-]+$", ErrorMessage = "Номер может содержать буквы, цифры и дефис")]
        public string Number { get; set; }

        [DateRange(0, 120, ErrorMessage = "Дата выдачи аттестата некорректна")]
        public DateTime? IssueDate { get; set; }

        [Range(0, 5, ErrorMessage = "Средний балл должен быть от 0 до 5")]
        public double? AverageScore { get; set; }
    }
}
