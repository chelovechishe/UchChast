using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Infrastructure;
using Domain.Entities;

namespace WebAPI.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DictionariesModel : PageModel
    {
        private readonly Context _context;

        public DictionariesModel(Context context) { _context = context; }

        public IEnumerable<Group> Groups { get; set; } = new List<Group>();
        public IEnumerable<Speciality> Specialities { get; set; } = new List<Speciality>();
        public IEnumerable<Order> Orders { get; set; } = new List<Order>();
        public IEnumerable<EducationForm> EducationForms { get; set; } = new List<EducationForm>();

        public async Task OnGetAsync()
        {
            Groups = await _context.Groups.Include(g => g.Speciality).ToListAsync();
            Specialities = await _context.Specialities.ToListAsync();
            Orders = await _context.Orders.ToListAsync();
            EducationForms = await _context.EducationForms.ToListAsync();
        }

        // ==================== √–”œœ€ ====================
        [BindProperty] public string NewGroupName { get; set; } = string.Empty;
        [BindProperty] public int NewGroupSpecialityId { get; set; }
        [BindProperty] public int NewGroupYear { get; set; }

        public async Task<IActionResult> OnPostAddGroupAsync()
        {
            if (NewGroupSpecialityId == 0) { ModelState.AddModelError("NewGroupSpecialityId", "¬˚·ÂËÚÂ ÒÔÂˆË‡Î¸ÌÓÒÚ¸"); await OnGetAsync(); return Page(); }
            if (!string.IsNullOrEmpty(NewGroupName))
            {
                _context.Groups.Add(new Group { GroupName = NewGroupName, SpecialityId = NewGroupSpecialityId, Year = NewGroupYear });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteGroupAsync(long id)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group != null) { _context.Groups.Remove(group); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        // === –≈ƒ¿ “»–Œ¬¿Õ»≈ √–”œœ€ ===
        [BindProperty] public long EditGroupId { get; set; }
        [BindProperty] public string EditGroupName { get; set; } = string.Empty;
        [BindProperty] public int EditGroupSpecialityId { get; set; }
        [BindProperty] public int EditGroupYear { get; set; }

        public async Task<IActionResult> OnPostEditGroupAsync()
        {
            var group = await _context.Groups.FindAsync(EditGroupId);
            if (group != null)
            {
                group.GroupName = EditGroupName;
                group.SpecialityId = EditGroupSpecialityId;
                group.Year = EditGroupYear;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // ==================== —œ≈÷»¿À‹ÕŒ—“» ====================
        [BindProperty] public string NewSpecialityCode { get; set; } = string.Empty;
        [BindProperty] public string NewSpecialityName { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAddSpecialityAsync()
        {
            if (!string.IsNullOrEmpty(NewSpecialityCode) && !string.IsNullOrEmpty(NewSpecialityName))
            {
                _context.Specialities.Add(new Speciality { Code = NewSpecialityCode, Name = NewSpecialityName });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteSpecialityAsync(int id)
        {
            var speciality = await _context.Specialities.FindAsync(id);
            if (speciality != null) { _context.Specialities.Remove(speciality); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        // === –≈ƒ¿ “»–Œ¬¿Õ»≈ —œ≈÷»¿À‹ÕŒ—“» ===
        [BindProperty] public int EditSpecialityId { get; set; }
        [BindProperty] public string EditSpecialityCode { get; set; } = string.Empty;
        [BindProperty] public string EditSpecialityName { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostEditSpecialityAsync()
        {
            var speciality = await _context.Specialities.FindAsync(EditSpecialityId);
            if (speciality != null)
            {
                speciality.Code = EditSpecialityCode;
                speciality.Name = EditSpecialityName;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // ==================== œ–» ¿«€ ====================
        [BindProperty] public string NewOrderName { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAddOrderAsync()
        {
            if (!string.IsNullOrEmpty(NewOrderName))
            {
                _context.Orders.Add(new Order { Name = NewOrderName });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteOrderAsync(long id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null) { _context.Orders.Remove(order); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        // === –≈ƒ¿ “»–Œ¬¿Õ»≈ œ–» ¿«¿ ===
        [BindProperty] public long EditOrderId { get; set; }
        [BindProperty] public string EditOrderName { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostEditOrderAsync()
        {
            var order = await _context.Orders.FindAsync(EditOrderId);
            if (order != null)
            {
                order.Name = EditOrderName;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // ==================== ‘Œ–Ã€ Œ¡”◊≈Õ»ﬂ ====================
        [BindProperty] public string NewEducationFormName { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAddEducationFormAsync()
        {
            if (!string.IsNullOrEmpty(NewEducationFormName))
            {
                _context.EducationForms.Add(new EducationForm { Name = NewEducationFormName });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteEducationFormAsync(int id)
        {
            var form = await _context.EducationForms.FindAsync(id);
            if (form != null) { _context.EducationForms.Remove(form); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        // === –≈ƒ¿ “»–Œ¬¿Õ»≈ ‘Œ–Ã€ Œ¡”◊≈Õ»ﬂ ===
        [BindProperty] public int EditEducationFormId { get; set; }
        [BindProperty] public string EditEducationFormName { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostEditEducationFormAsync()
        {
            var form = await _context.EducationForms.FindAsync(EditEducationFormId);
            if (form != null)
            {
                form.Name = EditEducationFormName;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}