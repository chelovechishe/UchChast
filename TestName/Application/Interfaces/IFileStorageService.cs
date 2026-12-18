using Microsoft.AspNetCore.Http;

namespace Application.Interfaces
{
    public interface IFileStorageService
    {
        // Сохраняет файл и возвращает его относительный путь (например, "uploads/1/passport.pdf")
        Task<string> SaveFileAsync(IFormFile file, long studentId, string documentType);

        // Удаляет файл по пути
        void DeleteFile(string filePath);
    }
}