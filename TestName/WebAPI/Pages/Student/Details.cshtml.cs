using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebAPI.Pages.Student
{
    [Authorize(Roles = "Operator")]
    public class DetailsModel : PageModel
    {
        private readonly IStudentRepository _repo;
        public DetailsModel(IStudentRepository repo) => _repo = repo;

        public Domain.Entities.Student Student { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(long id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s == null) return NotFound();
            Student = s;
            return Page();
        }
    }
}