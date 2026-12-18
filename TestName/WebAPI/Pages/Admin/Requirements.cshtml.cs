using Domain.Entities;
using Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Pages.Admin
{
    [Authorize(Roles = "Operator")]
    public class RequirementsModel : PageModel
    {
        private readonly Context _context;
        public RequirementsModel(Context context) => _context = context;

        [BindProperty] public AdmissionRequirement Requirement { get; set; } = default!;
        public SelectList EducationList { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Requirement = await _context.AdmissionRequirements
                .FirstOrDefaultAsync(r => r.IsActive) ?? new AdmissionRequirement();
            EducationList = new SelectList(_context.Educations, "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var existing = await _context.AdmissionRequirements
                .FirstOrDefaultAsync(r => r.IsActive);

            if (existing == null)
            {
                Requirement.IsActive = true;
                _context.AdmissionRequirements.Add(Requirement);
            }
            else
            {
                existing.MinAverageScore = Requirement.MinAverageScore;
                existing.MinEducationId = Requirement.MinEducationId;
                existing.MinBirthDate = Requirement.MinBirthDate;
                existing.RequirePassport = Requirement.RequirePassport;
                existing.RequireSnils = Requirement.RequireSnils;
                existing.RequireEducationDoc = Requirement.RequireEducationDoc;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}