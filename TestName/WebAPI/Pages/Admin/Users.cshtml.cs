using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Infrastructure;
using Domain.Entities;
using BCrypt.Net;

namespace WebAPI.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly Context _context;

        public UsersModel(Context context) { _context = context; }

        public IEnumerable<User> Users { get; set; } = new List<User>();

        public async Task OnGetAsync()
        {
            Users = await _context.Users.ToListAsync();
        }

        [BindProperty] public string NewUsername { get; set; } = string.Empty;
        [BindProperty] public string NewPassword { get; set; } = string.Empty;
        [BindProperty] public string NewRole { get; set; } = "Operator";

        public async Task<IActionResult> OnPostAddUserAsync()
        {
            if (!string.IsNullOrEmpty(NewUsername) && !string.IsNullOrEmpty(NewPassword))
            {
                if (!await _context.Users.AnyAsync(u => u.Username == NewUsername))
                {
                    _context.Users.Add(new User
                    {
                        Username = NewUsername,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(NewPassword),
                        Role = NewRole
                    });
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteUserAsync(long id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null && user.Username != "admin") // Защита от удаления главного админа
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        [BindProperty] public long EditUserId { get; set; }
        [BindProperty] public string EditUsername { get; set; } = string.Empty;
        [BindProperty] public string EditPassword { get; set; } = string.Empty;
        [BindProperty] public string EditRole { get; set; } = "Operator";

        public async Task<IActionResult> OnPostEditUserAsync()
        {
            var user = await _context.Users.FindAsync(EditUserId);
            if (user != null)
            {
                // Запрет на изменение первого админа
                if (user.Username == "admin")
                {
                    ModelState.AddModelError("", "Первого администратора нельзя изменять");
                    await OnGetAsync();
                    return Page();
                }

                user.Username = EditUsername;
                if (!string.IsNullOrEmpty(EditPassword))
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(EditPassword);
                user.Role = EditRole;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}