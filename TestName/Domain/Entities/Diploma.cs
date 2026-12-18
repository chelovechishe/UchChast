using Domain.Entities;
using Domain.Validation;
using System.ComponentModel.DataAnnotations;

public class Diploma
{
    public long Id { get; set; }

    [StringLength(30, ErrorMessage = "Регистрационный номер слишком длинный")]
    [RegularExpression(@"^[А-Яа-яЁёA-Za-z0-9\-]+$", ErrorMessage = "Регистрационный номер может содержать буквы, цифры и дефис")]
    public string? RegistrationNumber { get; set; }

    [DateRange(0, 120, ErrorMessage = "Дата выдачи диплома некорректна")]
    public DateTime? IsuueDate { get; set; }

    public bool? IsRed { get; set; } = false;
    public Total? Total { get; set; }
}