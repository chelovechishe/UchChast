using Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.AdditionalClasses
{
    public class PassModel
    {
        public PassModel(string series, string number, string whoIssued, DateTime issueDate, string code)
        {
            Series = series;
            Number = number;
            WhoIssued = whoIssued;
            IssueDate = issueDate;
            Code = code;
        }
        public PassModel(){}
        [StringLength(4, MinimumLength = 4, ErrorMessage = "Серия паспорта должна содержать ровно 4 цифры")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Серия должна состоять только из 4 цифр")]
        public string Series { get; set; }

        [StringLength(6, MinimumLength = 6, ErrorMessage = "Номер паспорта должен содержать ровно 6 цифр")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Номер должен состоять только из 6 цифр")]
        public string Number { get; set; }

        [StringLength(200, ErrorMessage = "Слишком длинное значение")]
        public string WhoIssued { get; set; }

        [DateRange(0, 120, ErrorMessage = "Дата выдачи паспорта некорректна")]
        public DateTime? IssueDate { get; set; }

        [StringLength(7, MinimumLength = 7, ErrorMessage = "Код подразделения должен быть в формате 000-000")]
        [RegularExpression(@"^\d{3}-\d{3}$", ErrorMessage = "Код должен быть в формате 000-000")]
        public string Code { get; set; }
    }
}
