using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Pages.Student
{
    [Authorize(Roles = "Operator")]
    public class ApplicantsModel : PageModel
    {
        private readonly IStudentRepository _studentRepository;
        private readonly Infrastructure.Context _context;
        private readonly IWordGeneratorService _wordGenerator;
        private readonly IExcelGeneratorService _excelGenerator;
        public string SortOrder { get; set; } = "asc";
        public long? SelectedGroupId { get; set; }

        public ApplicantsModel(IStudentRepository studentRepository, Infrastructure.Context context)
        {
            _studentRepository = studentRepository;
            _context = context;
        }

        public IEnumerable<Domain.Entities.Student> Students { get; set; } = new List<Domain.Entities.Student>();
        public List<int> Years { get; set; } = new();
        public int? SelectedYear { get; set; }

        public async Task OnGetAsync(int? year, string? sort, long? groupFilter)
        {
            SelectedGroupId = groupFilter;

            SortOrder = sort ?? "asc";
            SelectedYear = year;
            var all = await _studentRepository.GetAllAsync();

            var applicants = all.Where(s => s.GroupId == null || s.ContractDate == null);

            if (year.HasValue)
                applicants = applicants.Where(s => s.ContractDate?.Year == year.Value);


            Students = SortOrder == "desc"
                ? applicants.OrderByDescending(s => s.Surname).ThenBy(s => s.Name).ToList()
                : applicants.OrderBy(s => s.Surname).ThenBy(s => s.Name).ToList();

            if (groupFilter.HasValue)
                Students = Students.Where(s => s.GroupId == groupFilter.Value);
            // Годы берём из ContractDate абитуриентов + из Groups (на случай, если есть группа, но нет договора)
            var contractYears = all
                .Where(s => s.GroupId == null || s.ContractDate == null)
                .Where(s => s.ContractDate.HasValue)
                .Select(s => s.ContractDate!.Value.Year)
                .Distinct()
                .ToList();

            var groupYears = all
                .Where(s => s.GroupId == null || s.ContractDate == null)
                .Where(s => s.Group != null)
                .Select(s => s.Group!.Year)
                .Distinct()
                .ToList();

            Years = contractYears.Union(groupYears).OrderByDescending(y => y).ToList();
            ViewData["GroupsList"] = new SelectList(await _context.Groups.ToListAsync(), "Id", "GroupName");
        }



        // Обработчик для скачивания Word-файла
        [Authorize(Roles = "Operator")]
        public async Task<IActionResult> OnPostGenerateCardAsync(long id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var fileBytes = await _wordGenerator.GenerateStudentCardAsync(student);
            var fileName = $"Учебная_карточка_{student.Surname}_{student.Name}.docx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
        }
        [Authorize(Roles = "Operator")]
        public async Task<IActionResult> OnPostExportFisAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            var fileBytes = await _excelGenerator.GenerateFisExportAsync(students);
            var fileName = $"Выгрузка_ФИС_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        [Authorize(Roles = "Operator")]
        public async Task<IActionResult> OnPostExportFisSingleAsync(long id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null) return NotFound();

            var fileBytes = await _excelGenerator.GenerateFisExportAsync(new[] { student });
            var fileName = $"ФИС_{student.Surname}_{student.Name}.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [Authorize(Roles = "Operator")]
        public async Task<IActionResult> OnPostDeleteAsync(long id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student != null)
            {
                // Удаляем файлы сканов (если есть)
                if (student.AdditionalDocs != null)
                {
                    var fileStorage = HttpContext.RequestServices.GetService<IFileStorageService>();
                    if (fileStorage != null)
                    {
                        fileStorage.DeleteFile(student.AdditionalDocs.PassScanPath);
                        fileStorage.DeleteFile(student.AdditionalDocs.SnilsScanPath);
                        fileStorage.DeleteFile(student.AdditionalDocs.EdDocScanPath);
                        fileStorage.DeleteFile(student.AdditionalDocs.ContractScanPath);
                        fileStorage.DeleteFile(student.AdditionalDocs.PhotoScanPath);
                        fileStorage.DeleteFile(student.AdditionalDocs.Spravka086yScanPath);
                        fileStorage.DeleteFile(student.AdditionalDocs.MillDocScanPath);
                        fileStorage.DeleteFile(student.AdditionalDocs.ApplicationScanPath);
                    }
                }

                await _studentRepository.DeleteAsync(student);
            }
            else
            {
                return NotFound();
            }

            return RedirectToPage("./Index");
        }
    }
}