using Domain.Entities;

namespace Application.Interfaces
{
    public interface IDeclensionService
    {
        // Генерирует 6 падежей для одной части имени (фамилия, имя или отчество)
        // isDeclinable — склоняется ли (для фамилий типа "Черных" ставим false)
        Declension GenerateDeclensions(string partOfName, string value, bool isDeclinable);

        // Генерирует сразу три Declension для ФИО студента
        IEnumerable<Declension> GenerateForStudent(Student student, bool isSurnameDeclinable);
    }
}