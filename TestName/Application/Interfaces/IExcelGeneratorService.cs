using Domain.Entities;

namespace Application.Interfaces
{
    public interface IExcelGeneratorService
    {
        // Генерирует Excel-файл для выгрузки в ФИС
        // Возвращает массив байтов (.xlsx)
        Task<byte[]> GenerateFisExportAsync(IEnumerable<Student> students);
    }
}