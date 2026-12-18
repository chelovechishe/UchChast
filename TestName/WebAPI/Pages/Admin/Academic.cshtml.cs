using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Infrastructure;
using Domain.Entities;

namespace WebAPI.Pages.Admin
{
    [Authorize(Roles = "Operator,Admin")]
    public class AcademicModel : PageModel
    {
        private readonly Context _context;

        public AcademicModel(Context context) { _context = context; }

        public IEnumerable<Director> Directors { get; set; } = new List<Director>();
        public IEnumerable<Subjects> Subjects { get; set; } = new List<Subjects>();
        public IEnumerable<Syllabus> Syllabi { get; set; } = new List<Syllabus>();
        public IEnumerable<StudySyllabusAttestation> Attestations { get; set; } = new List<StudySyllabusAttestation>();

        public SelectList GroupsList { get; set; } = default!;
        public SelectList SubjectsList { get; set; } = default!;
        public SelectList FormAttestationsList { get; set; } = default!;
        public SelectList GradesList { get; set; } = default!;
        public SelectList StudentsList { get; set; } = default!;

        public string SubjectSort { get; set; } = "asc";
        public string DirectorSort { get; set; } = "asc";
        public string SyllabusSort { get; set; } = "asc";
        public string AttestationSort { get; set; } = "asc";
        public long? SelectedSyllabusGroupId { get; set; }
        public long? SelectedAttestationGroupId { get; set; }
        public List<Syllabus> SyllabiForAttestation { get; set; } = new();

        public async Task OnGetAsync(string? subjectSort, string? directorSort, string? syllabusSort, string? attestationSort,
                             long? syllabusGroupFilter, long? attestationGroupFilter)
        {
            SubjectSort = subjectSort ?? "asc";
            DirectorSort = directorSort ?? "asc";
            SyllabusSort = syllabusSort ?? "asc";
            AttestationSort = attestationSort ?? "asc";
            SelectedSyllabusGroupId = syllabusGroupFilter;
            SelectedAttestationGroupId = attestationGroupFilter;

            // ƒËÂÍÚÓ‡
            var dQuery = _context.Directors.AsQueryable();
            Directors = DirectorSort == "desc"
                ? await dQuery.OrderByDescending(d => d.Surname).ToListAsync()
                : await dQuery.OrderBy(d => d.Surname).ToListAsync();

            // œÂ‰ÏÂÚ˚
            var sQuery = _context.Subjects.AsQueryable();
            Subjects = SubjectSort == "desc"
                ? await sQuery.OrderByDescending(s => s.Name).ToListAsync()
                : await sQuery.OrderBy(s => s.Name).ToListAsync();

            // ”˜Â·Ì˚È ÔÎ‡Ì
            var syllQuery = _context.Syllabi.Include(s => s.Subject).Include(s => s.Group).Include(s => s.FormAttestation).AsQueryable();
            if (syllabusGroupFilter.HasValue)
                syllQuery = syllQuery.Where(s => s.GroupId == syllabusGroupFilter.Value);
            Syllabi = SyllabusSort == "desc"
                ? await syllQuery.OrderByDescending(s => s.Subject!.Name).ToListAsync()
                : await syllQuery.OrderBy(s => s.Subject!.Name).ToListAsync();
            SyllabiForAttestation = await _context.Syllabi.Include(s => s.Subject).Include(s => s.Group).ToListAsync();

            // ”ÒÔÂ‚‡ÂÏÓÒÚ¸
            var attQuery = _context.StudySyllabusAttestations.Include(a => a.Student).Include(a => a.Syllabus).ThenInclude(s => s.Subject).Include(a => a.Syllabus).ThenInclude(s => s.Group).Include(a => a.Grade).AsQueryable();
            if (attestationGroupFilter.HasValue)
                attQuery = attQuery.Where(a => a.Syllabus!.GroupId == attestationGroupFilter.Value);
            Attestations = AttestationSort == "desc"
                ? await attQuery.OrderByDescending(a => a.Student!.Surname).ToListAsync()
                : await attQuery.OrderBy(a => a.Student!.Surname).ToListAsync();

            // —Ô‡‚Ó˜ÌËÍË
            GroupsList = new SelectList(_context.Groups, "Id", "GroupName");
            SubjectsList = new SelectList(_context.Subjects, "Id", "Name");
            FormAttestationsList = new SelectList(_context.FormAttestations, "Id", "Name");
            GradesList = new SelectList(_context.Grades, "Id", "Name");
            StudentsList = new SelectList(_context.Students, "Id", "Surname");
        }

        // === ƒ»–≈ “Œ– ===
        [BindProperty] public string NewDirectorName { get; set; } = string.Empty;
        [BindProperty] public string NewDirectorSurname { get; set; } = string.Empty;
        [BindProperty] public string NewDirectorPatronymic { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAddDirectorAsync()
        {
            if (!string.IsNullOrEmpty(NewDirectorName) && !string.IsNullOrEmpty(NewDirectorSurname))
            {
                var currentDirectors = await _context.Directors.Where(d => d.IsCurrent).ToListAsync();
                foreach (var d in currentDirectors) d.IsCurrent = false;

                _context.Directors.Add(new Director
                {
                    Name = NewDirectorName,
                    Surname = NewDirectorSurname,
                    Patronymic = NewDirectorPatronymic,
                    IsCurrent = true
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteDirectorAsync(long id)
        {
            var director = await _context.Directors.FindAsync(id);
            if (director != null)
            {
                _context.Directors.Remove(director);
                await _context.SaveChangesAsync();

                if (director.IsCurrent)
                {
                    var newCurrent = await _context.Directors
                        .OrderByDescending(d => d.Id)
                        .FirstOrDefaultAsync();
                    if (newCurrent != null)
                    {
                        newCurrent.IsCurrent = true;
                        await _context.SaveChangesAsync();
                    }
                }
            }
            return RedirectToPage();
        }

        // === –≈ƒ¿ “»–Œ¬¿Õ»≈ ƒ»–≈ “Œ–¿ ===
        [BindProperty] public long EditDirectorId { get; set; }
        [BindProperty] public string EditDirectorName { get; set; } = string.Empty;
        [BindProperty] public string EditDirectorSurname { get; set; } = string.Empty;
        [BindProperty] public string EditDirectorPatronymic { get; set; } = string.Empty;
        [BindProperty] public bool EditDirectorIsCurrent { get; set; }

        public async Task<IActionResult> OnPostEditDirectorAsync()
        {
            var director = await _context.Directors.FindAsync(EditDirectorId);
            if (director != null)
            {
                director.Name = EditDirectorName;
                director.Surname = EditDirectorSurname;
                director.Patronymic = EditDirectorPatronymic;

                if (EditDirectorIsCurrent && !director.IsCurrent)
                {
                    var currentDirectors = await _context.Directors.Where(d => d.IsCurrent).ToListAsync();
                    foreach (var d in currentDirectors) d.IsCurrent = false;
                    director.IsCurrent = true;
                }
                else if (!EditDirectorIsCurrent)
                {
                    director.IsCurrent = false;
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // === œ–≈ƒÃ≈“€ ===
        [BindProperty] public string NewSubjectName { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAddSubjectAsync()
        {
            if (!string.IsNullOrEmpty(NewSubjectName))
            {
                _context.Subjects.Add(new Subjects { Name = NewSubjectName });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteSubjectAsync(long id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null) { _context.Subjects.Remove(subject); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        // === –≈ƒ¿ “»–Œ¬¿Õ»≈ œ–≈ƒÃ≈“¿ ===
        [BindProperty] public long EditSubjectId { get; set; }
        [BindProperty] public string EditSubjectName { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostEditSubjectAsync()
        {
            var subject = await _context.Subjects.FindAsync(EditSubjectId);
            if (subject != null)
            {
                subject.Name = EditSubjectName;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // === ”◊≈¡Õ€… œÀ¿Õ ===
        [BindProperty] public long NewSyllabusSubjectId { get; set; }
        [BindProperty] public int NewSyllabusHours { get; set; }
        [BindProperty] public int NewSyllabusFormAttestationId { get; set; }
        [BindProperty] public long NewSyllabusGroupId { get; set; }

        public async Task<IActionResult> OnPostAddSyllabusAsync()
        {
            if (NewSyllabusSubjectId != 0 && NewSyllabusGroupId != 0)
            {
                _context.Syllabi.Add(new Syllabus
                {
                    SubjectId = NewSyllabusSubjectId,
                    Hours = NewSyllabusHours,
                    FormAttestationId = NewSyllabusFormAttestationId,
                    GroupId = NewSyllabusGroupId
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteSyllabusAsync(long id)
        {
            var syllabus = await _context.Syllabi.FindAsync(id);
            if (syllabus != null) { _context.Syllabi.Remove(syllabus); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        // === –≈ƒ¿ “»–Œ¬¿Õ»≈ ”◊≈¡ÕŒ√Œ œÀ¿Õ¿ ===
        [BindProperty] public long EditSyllabusId { get; set; }
        [BindProperty] public long EditSyllabusSubjectId { get; set; }
        [BindProperty] public int EditSyllabusHours { get; set; }
        [BindProperty] public int EditSyllabusFormAttestationId { get; set; }
        [BindProperty] public long EditSyllabusGroupId { get; set; }

        public async Task<IActionResult> OnPostEditSyllabusAsync()
        {
            var syllabus = await _context.Syllabi.FindAsync(EditSyllabusId);
            if (syllabus != null)
            {
                syllabus.SubjectId = EditSyllabusSubjectId;
                syllabus.Hours = EditSyllabusHours;
                syllabus.FormAttestationId = EditSyllabusFormAttestationId;
                syllabus.GroupId = EditSyllabusGroupId;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // === ”—œ≈¬¿≈ÃŒ—“‹ ===
        [BindProperty] public long NewAttestationStudentId { get; set; }
        [BindProperty] public long NewAttestationSyllabusId { get; set; }
        [BindProperty] public int NewAttestationGradeId { get; set; }

        public async Task<IActionResult> OnPostAddAttestationAsync()
        {
            if (NewAttestationStudentId != 0 && NewAttestationSyllabusId != 0)
            {
                _context.StudySyllabusAttestations.Add(new StudySyllabusAttestation
                {
                    StudentId = NewAttestationStudentId,
                    SyllabusId = NewAttestationSyllabusId,
                    GradeId = NewAttestationGradeId
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAttestationAsync(long id)
        {
            var att = await _context.StudySyllabusAttestations.FindAsync(id);
            if (att != null) { _context.StudySyllabusAttestations.Remove(att); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }

        // === –≈ƒ¿ “»–Œ¬¿Õ»≈ ”—œ≈¬¿≈ÃŒ—“» ===
        [BindProperty] public long EditAttestationId { get; set; }
        [BindProperty] public long EditAttestationStudentId { get; set; }
        [BindProperty] public long EditAttestationSyllabusId { get; set; }
        [BindProperty] public int EditAttestationGradeId { get; set; }

        public async Task<IActionResult> OnPostEditAttestationAsync()
        {
            var att = await _context.StudySyllabusAttestations.FindAsync(EditAttestationId);
            if (att != null)
            {
                att.StudentId = EditAttestationStudentId;
                att.SyllabusId = EditAttestationSyllabusId;
                att.GradeId = EditAttestationGradeId;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}