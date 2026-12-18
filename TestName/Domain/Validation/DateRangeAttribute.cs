using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Validation
{
    public class DateRangeAttribute : ValidationAttribute
    {
        private readonly int _minAge;
        private readonly int _maxAge;

        public DateRangeAttribute(int minAge, int maxAge)
        {
            _minAge = minAge;
            _maxAge = maxAge;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is not DateTime date)
            {
                return new ValidationResult("Некорректная дата");
            }

            var today = DateTime.Today;
            var minDate = today.AddYears(-_maxAge);
            var maxDate = today.AddYears(-_minAge);

            if (date < minDate)
            {
                return new ValidationResult($"Дата не может быть раньше {minDate:dd.MM.yyyy} (возраст более {_maxAge} лет)");
            }

            if (date > maxDate)
            {
                return new ValidationResult($"Дата не может быть позже {maxDate:dd.MM.yyyy} (возраст менее {_minAge} лет)");
            }

            return ValidationResult.Success;
        }
    }
}