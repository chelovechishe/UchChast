using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly Context _context;

        public StudentRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.Group)
                .Include(s => s.Education)
                .Include(s => s.EducationForm)
                .Include(s => s.AdditionalDocs)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(long id)
        {
            return await _context.Students
                .Include(s => s.Passport)
                .Include(s => s.Snils)
                .Include(s => s.Document)
                .Include(s => s.Group).ThenInclude(g => g.Speciality)
                .Include(s => s.Group).ThenInclude(g => g.Syllabi).ThenInclude(sy => sy.Subject)
                .Include(s => s.Group).ThenInclude(g => g.Syllabi).ThenInclude(sy => sy.FormAttestation)
                .Include(s => s.Education)
                .Include(s => s.EducationForm)
                .Include(s => s.Declensions)
                .Include(s => s.AdditionalDocs)
                .Include(s => s.Movements).ThenInclude(m => m.Order)
                .Include(s => s.StudySyllabusAttestations).ThenInclude(a => a.Grade)
                .Include(s => s.Total).ThenInclude(t => t.DiplomaWork).ThenInclude(w => w.Grade)
                .Include(s => s.Total).ThenInclude(t => t.DemonstrationExam).ThenInclude(e => e.Grade)
                .Include(s => s.Total).ThenInclude(t => t.Diploma)
                .Include(s => s.Total).ThenInclude(t => t.Director)
                .Include(s => s.DiplomaSPO)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            // Обновляем саму сущность
            _context.Students.Update(student);

            // Если Passport/Snils/Document являются Owned Types, EF Core обычно обновляет их автоматически,
            // но если возникнут проблемы, нужно будет явно указать _context.Entry(student.Passport).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Student student)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}