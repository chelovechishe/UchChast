using Domain.Entities.AdditionalClasses;
using Domain.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Domain.Entities;

using Domain.Validation;
public class Student
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Имя обязательно")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 100 символов")]
    [RegularExpression(@"^[А-Яа-яЁёA-Za-z\-]+$", ErrorMessage = "Имя может содержать только буквы и дефис")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Фамилия обязательна")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Фамилия должна быть от 2 до 100 символов")]
    [RegularExpression(@"^[А-Яа-яЁёA-Za-z\-]+$", ErrorMessage = "Фамилия может содержать только буквы и дефис")]
    public string Surname { get; set; } = string.Empty;

    [Required(ErrorMessage = "Отчество обязательно")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Отчество должно быть от 2 до 100 символов")]
    [RegularExpression(@"^[А-Яа-яЁёA-Za-z\-]+$", ErrorMessage = "Отчество может содержать только буквы и дефис")]
    public string Patronymic { get; set; } = string.Empty;
        

    [Required(ErrorMessage = "Дата рождения обязательна")]
    [DataType(DataType.Date)]
    [DateRange(14, 120, ErrorMessage = "Возраст должен быть от 14 до 120 лет")]
    public DateTime BirthDate { get; set; }

    [RegularExpression(@"^(\+7|8)?[\s\-]?\(?\d{3}\)?[\s\-]?\d{3}[\s\-]?\d{2}[\s\-]?\d{2}$",
    ErrorMessage = "Телефон должен быть в формате +7 (999) 123-45-67 или 8-999-123-45-67")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Некорректный email")]
    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(300)]
    public string? RegistrationAddress { get; set; }

    [StringLength(300)]
    public string? ActualAddress { get; set; }

    public PassModel? Passport { get; set; }
    public SnilsModel? Snils { get; set; }
    public EducationDocument? Document { get; set; }

    [StringLength(100)]
    public string? PaymentMethod { get; set; }

    [Range(0, 100, ErrorMessage = "Скидка должна быть от 0 до 100%")]
    public decimal? DiscountPercent { get; set; }

    public int? EducationId { get; set; }
    public long? GroupId { get; set; }
    public string? ContractNumber { get; set; }
    public DateTime? ContractDate { get; set; }
    public int? EducationFormId { get; set; }
    public bool IsSurnameDeclinable { get; set; } = true;
    public long DiplomaSPOId { get; set; }


    public DiplomaSPO? DiplomaSPO { get; set; }
    public EducationForm? EducationForm { get; set; }
    public Education? Education { get; set; }
    public Group? Group { get; set; }
    public IEnumerable<StudySyllabusAttestation>? StudySyllabusAttestations { get; set; }
    public Total? Total { get; set; }
    public AdditionalDocs? AdditionalDocs { get; set; }
    public IEnumerable<Movement>? Movements { get; set; }
    public IEnumerable<Declension>? Declensions { get; set; }
}