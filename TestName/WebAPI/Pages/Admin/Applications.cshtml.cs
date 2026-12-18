using Domain.Entities;
using Domain.Entities.AdditionalClasses;
using Infrastructure;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Application.Interfaces;

namespace WebAPI.Pages.Admin
{
    [Authorize(Roles = "Operator")]   // ← только оператор (п.1)
    public class ApplicationsModel : PageModel
    {
        private readonly Context _context;
        private readonly ComplianceService _compliance;
        private readonly IEmailService _email;

        public ApplicationsModel(Context context, ComplianceService compliance, IEmailService email)
        {
            _context = context;
            _compliance = compliance;
            _email = email;
        }

        public class ApplicationRow
        {
            public Domain.Entities.Application App { get; set; } = default!;
            public ComplianceStatus Status { get; set; }
            public List<string> Issues { get; set; } = new();
        }

        public List<ApplicationRow> Rows { get; set; } = new();

        public async Task OnGetAsync()
        {
            var apps = await _context.Applications
                .Include(a => a.Education)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            foreach (var app in apps)
            {
                var (status, issues) = await _compliance.CheckAsync(app);
                Rows.Add(new ApplicationRow { App = app, Status = status, Issues = issues });
            }
        }

        public async Task<IActionResult> OnPostApproveAsync(long id)
        {
            var app = await _context.Applications.FindAsync(id);
            if (app == null) return NotFound();

            // ⚠️ ПОЛНОЕ ИМЯ, чтобы не конфликтовать с namespace WebAPI.Pages.Student
            var student = new Domain.Entities.Student
            {
                Surname = app.Surname,
                Name = app.Name,
                Patronymic = app.Patronymic,
                BirthDate = app.BirthDate,
                Phone = app.Phone,
                Email = app.Email,
                EducationId = app.EducationId,
                Passport = new PassModel
                {
                    Series = app.PassportSeries ?? "",
                    Number = app.PassportNumber ?? ""
                },
                Snils = new SnilsModel { Number = app.SnilsNumber },
                Document = new EducationDocument
                {
                    OrganizationName = app.OrganizationName ?? "",
                    Series = app.Series,
                    Number = app.Number ?? "",
                    IssueDate = app.IssueDate,
                    AverageScore = app.AverageScore
                },
                Total = new Total(),
                AdditionalDocs = new AdditionalDocs()
            };
            student.Total.DiplomaWork = new DiplomWork();
            student.Total.DemonstrationExam = new DemonstrationExam();
            student.Total.Diploma = new Diploma();

            _context.Students.Add(student);
            app.Status = ApplicationStatus.Approved;
            await _context.SaveChangesAsync();

            // Письмо (п.4)
            if (!string.IsNullOrEmpty(app.Email))
                await _email.SendAsync(app.Email, "Заявка принята",
                    $"Здравствуйте, {app.Name}! Ваша заявка на поступление принята.");

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectAsync(long id, string? reason)
        {
            var app = await _context.Applications.FindAsync(id);
            if (app == null) return NotFound();

            app.Status = ApplicationStatus.Rejected;
            app.RejectReason = reason ?? "Не указана причина";
            await _context.SaveChangesAsync();

            // Письмо (п.4)
            if (!string.IsNullOrEmpty(app.Email))
                await _email.SendAsync(app.Email, "Заявка отклонена",
                    $"Здравствуйте, {app.Name}. К сожалению, ваша заявка отклонена. Причина: {app.RejectReason}");

            return RedirectToPage();
        }
    }
}