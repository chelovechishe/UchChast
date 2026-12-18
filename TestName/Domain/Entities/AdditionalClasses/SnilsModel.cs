using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.AdditionalClasses
{
    public class SnilsModel
    {
        public SnilsModel(string number, string birthPlace,  string sex, DateTime registrationDate)
        {
            Number = number;
            BirthPlace = birthPlace;
            Sex = sex;
            RegistrationDate = registrationDate;
        }
        public SnilsModel(){}

        [StringLength(14, MinimumLength = 14, ErrorMessage = "СНИЛС должен быть в формате 000-000-000 00")]
        [RegularExpression(@"^\d{3}-\d{3}-\d{3} \d{2}$", ErrorMessage = "СНИЛС должен быть в формате 000-000-000 00")]
        public string Number { get; set; }

        [StringLength(200)]
        public string? BirthPlace { get; set; }

        [StringLength(10)]
        public string? Sex { get; set; }

        public DateTime? RegistrationDate { get; set; }
    }
}
