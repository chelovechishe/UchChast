using Domain.Entities;
using Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Pages
{
    [AllowAnonymous]
    public class ApplyModel : PageModel
    {
        private readonly Context _context;

        public ApplyModel(Context context) => _context = context;

        [BindProperty] public Domain.Entities.Application Application { get; set; } = new();

        public SelectList EducationList { get; set; } = default!;

        public void OnGet()
        {
            EducationList = new SelectList(_context.Educations, "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                EducationList = new SelectList(_context.Educations, "Id", "Name");
                return Page();
            }

            Application.Status = ApplicationStatus.Pending;
            Application.CreatedAt = DateTime.Now;

            _context.Applications.Add(Application);
            await _context.SaveChangesAsync();

            return RedirectToPage("./ApplySuccess");
        }
    }
}