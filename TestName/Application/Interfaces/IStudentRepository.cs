using Domain.Entities;

namespace Application.Interfaces
{
    public interface IStudentRepository
    {
        // Получить всех студентов (с подгрузкой связанных данных)
        Task<IEnumerable<Student>> GetAllAsync();
        
        // Получить студента по Id
        Task<Student?> GetByIdAsync(long id);
        
        // Добавить нового студента
        Task AddAsync(Student student);
        
        // Обновить данные студента
        Task UpdateAsync(Student student);
        
        // Удалить студента
        Task DeleteAsync(Student student);
        
        // Сохранить изменения (можно вызывать внутри методов, но иногда полезно вынести)
        Task SaveChangesAsync();
    }
}