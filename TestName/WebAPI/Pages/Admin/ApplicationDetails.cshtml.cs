using Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Pages.Admin
{
    [Authorize(Roles = "Operator")]
    public class ApplicationDetailsModel : PageModel
    {
        private readonly Context _context;
        public ApplicationDetailsModel(Context context) => _context = context;
        public Domain.Entities.Application App { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(long id)
        {
            var app = await _context.Applications
                .Include(a => a.Education)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (app == null) return NotFound();
            App = app;
            return Page();
        }
    }
}