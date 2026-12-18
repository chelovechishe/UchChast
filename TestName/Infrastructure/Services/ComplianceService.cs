using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class ComplianceService
    {
        private readonly Context _context;

        public ComplianceService(Context context)
        {
            _context = context;
        }

        public async Task<(ComplianceStatus status, List<string> issues)> CheckAsync(Domain.Entities.Application app)
        {
            var issues = new List<string>();
            int redFlags = 0;
            int yellowFlags = 0;

            // Берём активное требование
            var requirement = await _context.AdmissionRequirements
                .FirstOrDefaultAsync(r => r.IsActive);

            if (requirement == null)
            {
                // Нет требований — считаем всё зелёным
                return (ComplianceStatus.Green, issues);
            }

            // 1. Возраст
            if (requirement.MinBirthDate.HasValue && app.BirthDate > requirement.MinBirthDate.Value)
            {
                issues.Add($"Дата рождения позже минимально допустимой ({requirement.MinBirthDate:dd.MM.yyyy})");
                redFlags++;
            }

            // 2. Уровень образования
            if (requirement.MinEducationId.HasValue && app.EducationId != requirement.MinEducationId.Value)
            {
                // Если у заявки уровень ниже — красный
                issues.Add("Уровень образования не соответствует минимальному");
                redFlags++;
            }

            // 3. Средний балл
            if (requirement.MinAverageScore > 0)
            {
                if (!app.AverageScore.HasValue)
                {
                    issues.Add("Не указан средний балл");
                    yellowFlags++;
                }
                else if (app.AverageScore < requirement.MinAverageScore - 0.5)
                {
                    issues.Add($"Средний балл {app.AverageScore:0.00} сильно ниже минимума ({requirement.MinAverageScore:0.00})");
                    redFlags++;
                }
                else if (app.AverageScore < requirement.MinAverageScore)
                {
                    issues.Add($"Средний балл {app.AverageScore:0.00} ниже рекомендуемого ({requirement.MinAverageScore:0.00})");
                    yellowFlags++;
                }
            }

            // 4. Документы
            if (requirement.RequirePassport && (string.IsNullOrEmpty(app.PassportSeries) || string.IsNullOrEmpty(app.PassportNumber)))
            {
                issues.Add("Не указаны паспортные данные");
                yellowFlags++;
            }
            if (requirement.RequireSnils && string.IsNullOrEmpty(app.SnilsNumber))
            {
                issues.Add("Не указан СНИЛС");
                yellowFlags++;
            }
            if (requirement.RequireEducationDoc && string.IsNullOrEmpty(app.Number))
            {
                issues.Add("Не указан документ об образовании");
                yellowFlags++;
            }

            // Определяем итоговый статус
            ComplianceStatus status;
            if (redFlags > 0)
                status = ComplianceStatus.Red;
            else if (yellowFlags > 0)
                status = ComplianceStatus.Yellow;
            else
                status = ComplianceStatus.Green;

            return (status, issues);
        }
    }
}