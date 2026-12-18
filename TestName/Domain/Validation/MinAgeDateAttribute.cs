using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Validation
{
    public class MinAgeDateAttribute : ValidationAttribute
    {
        private readonly int _minAge;
        private readonly string _birthDateProperty;

        public MinAgeDateAttribute(int minAge, string birthDateProperty)
        {
            _minAge = minAge;
            _birthDateProperty = birthDateProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            var birthDateProp = validationContext.ObjectType.GetProperty(_birthDateProperty);
            if (birthDateProp == null) return ValidationResult.Success;

            var birthDate = (DateTime?)birthDateProp.GetValue(validationContext.ObjectInstance);
            if (birthDate == null) return ValidationResult.Success;

            var issueDate = (DateTime)value;
            var minDate = birthDate.Value.AddYears(_minAge);

            if (issueDate < minDate)
            {
                return new ValidationResult($"Дата выдачи не может быть раньше {minDate:dd.MM.yyyy} (возраст менее {_minAge} лет на момент выдачи)");
            }

            return ValidationResult.Success;
        }
    }
}