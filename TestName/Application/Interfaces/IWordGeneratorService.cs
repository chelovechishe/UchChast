using Domain.Entities;

namespace Application.Interfaces
{
    public interface IWordGeneratorService
    {
        // Генерирует Word-файл «Учебная карточка» для студента
        // Возвращает массив байтов (содержимое .docx)
        Task<byte[]> GenerateStudentCardAsync(Student student);
        Task<byte[]> GenerateTitlePageAsync(Student student);
    }
}