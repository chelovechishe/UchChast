using Domain.Entities;
using Domain.Validation;
using System.ComponentModel.DataAnnotations;

public class DiplomaSPO
{
    public long Id { get; set; }
    public long? StudentId { get; set; }

    [StringLength(300, ErrorMessage = "Слишком длинное наименование")]
    public string? OrganizationName { get; set; }

    [StringLength(20, ErrorMessage = "Серия диплома слишком длинная")]
    [RegularExpression(@"^[А-Яа-яЁёA-Za-z0-9\-]+$", ErrorMessage = "Серия может содержать буквы, цифры и дефис")]
    public string? Series { get; set; }

    [StringLength(30, ErrorMessage = "Номер диплома слишком длинный")]
    [RegularExpression(@"^[А-Яа-яЁёA-Za-z0-9\-]+$", ErrorMessage = "Номер может содержать буквы, цифры и дефис")]
    public string? Number { get; set; }

    [DateRange(0, 120, ErrorMessage = "Дата выдачи диплома некорректна")]
    public DateTime? IssueDate { get; set; }

    [StringLength(200)]
    public string? Qualification { get; set; }

    public Student? Student { get; set; }
}