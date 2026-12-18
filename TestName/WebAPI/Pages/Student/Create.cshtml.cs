using Application.Interfaces;
using Domain.Entities;
using Domain.Entities.AdditionalClasses;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace WebAPI.Pages.Student
{
    [Authorize(Roles = "Operator")]
    public class CreateModel : PageModel
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IDeclensionService _declensionService;
        private readonly Infrastructure.Context _context;
        private readonly IFileStorageService _fileStorage;
        private readonly DaDataService _daData;
        private readonly NameValidatorService _nameValidator;

        public CreateModel(NameValidatorService nameValidator, IStudentRepository studentRepository, IDeclensionService declensionService, Infrastructure.Context context, IFileStorageService fileStorage, DaDataService daData)
        {
            _studentRepository = studentRepository;
            _declensionService = declensionService;
            _context = context;
            _fileStorage = fileStorage;
            _daData = daData;
            _nameValidator = nameValidator;
        }

        [BindProperty] public IFormFile? PassScan { get; set; }
        [BindProperty] public IFormFile? SnilsScan { get; set; }
        [BindProperty] public IFormFile? EdDocScan { get; set; }
        [BindProperty] public IFormFile? ContractScan { get; set; }
        [BindProperty] public IFormFile? PhotoScan { get; set; }
        [BindProperty] public IFormFile? Spravka086yScan { get; set; }
        [BindProperty] public IFormFile? MillDocScan { get; set; }
        [BindProperty] public IFormFile? ApplicationScan { get; set; }

        [BindProperty]
        public Domain.Entities.Student Student { get; set; } = default!;

        [BindProperty]
        public bool IsSurnameDeclinable { get; set; } = true;

        public IActionResult OnGet()
        {
            Student = new Domain.Entities.Student
            {
                Passport = new PassModel(),
                Snils = new SnilsModel(),
                Document = new EducationDocument()
            };

            ViewData["EducationId"] = new SelectList(_context.Educations, "Id", "Name");
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "GroupName");
            ViewData["EducationFormId"] = new SelectList(_context.EducationForms, "Id", "Name");

            return Page();
        }

        public async Task<JsonResult> OnGetSuggestAddressAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return new JsonResult(new { suggestions = new List<object>() });
            var json = await _daData.SuggestAddressAsync(query);
            return new JsonResult(JsonDocument.Parse(json).RootElement);
        }

        public async Task<JsonResult> OnGetCleanAddressAsync(string address)
        {
            var json = await _daData.GetCleanAddressAsync(address);
            // Clean API возвращает массив, берём первый элемент
            var doc = JsonDocument.Parse(json);
            var first = doc.RootElement[0];
            return new JsonResult(new { postalCode = first.GetProperty("postal_code").GetString() });
        }
        public async Task<JsonResult> OnGetGroupInfoAsync(long groupId)
        {
            var group = await _context.Groups
                .Include(g => g.Speciality)
                .FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null) return new JsonResult(new { speciality = "", educationBase = "" });
            return new JsonResult(new
            {
                speciality = group.Speciality?.Name ?? "",
                educationBase = group.EducationBase ?? ""
            });
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (Student == null)
            {
                Student = new Domain.Entities.Student
                {
                    Passport = new PassModel(),
                    Snils = new SnilsModel(),
                    Document = new EducationDocument()
                };
                await TryUpdateModelAsync(Student, "Student");
            }

            // --- 1. ИНИЦИАЛИЗАЦИЯ НАВИГАЦИОННЫХ СВОЙСТВ ---
            Student.Passport ??= new PassModel();
            Student.Snils ??= new SnilsModel();
            Student.Document ??= new EducationDocument();
            Student.Total ??= new Total();
            Student.Total.DiplomaWork ??= new DiplomWork();
            Student.Total.DemonstrationExam ??= new DemonstrationExam();
            Student.Total.Diploma ??= new Diploma();

            var education = await _context.Educations.FindAsync(Student.EducationId);
            bool isSpo = education?.Name.Contains("профессиональное") == true;

            // --- 2. ВАЛИДАЦИЯ ---
            if (!string.IsNullOrEmpty(Student.Surname) && char.IsLower(Student.Surname[0]))
                ModelState.AddModelError("Student.Surname", "Фамилия должна начинаться с заглавной буквы");

            if (isSpo)
            {
                Student.DiplomaSPO ??= new DiplomaSPO();
                Student.Document = null;
                ModelState.Remove("Student.Document.OrganizationName");
                ModelState.Remove("Student.Document.Number");
            }
            else
            {
                Student.Document ??= new EducationDocument();
                Student.DiplomaSPO = null;
            }

            // Проверки дат
            if (Student.Passport?.IssueDate < Student.BirthDate.AddYears(14))
                ModelState.AddModelError("Student.Passport.IssueDate", "Паспорт не может быть выдан раньше 14 лет");
            if (Student.Document?.IssueDate < Student.BirthDate.AddYears(12))
                ModelState.AddModelError("Student.Document.IssueDate", "Аттестат не может быть выдан раньше 12 лет");
            if (isSpo && Student.DiplomaSPO?.IssueDate.HasValue == true && Student.DiplomaSPO.IssueDate < Student.BirthDate.AddYears(16))
                ModelState.AddModelError("Student.DiplomaSPO.IssueDate", "Диплом СПО не может быть выдан раньше 16 лет");
            if (Student.BirthDate > DateTime.Now)
                ModelState.AddModelError("Student.BirthDate", "Дата рождения не может быть в будущем");
            if (Student.Passport?.IssueDate > DateTime.Now)
                ModelState.AddModelError("Student.Passport.IssueDate", "Дата выдачи паспорта не может быть в будущем");
            if (Student.ContractDate > DateTime.Now.AddYears(1))
                ModelState.AddModelError("Student.ContractDate", "Дата договора не может быть более чем через год");

            // Проверка договора относительно документа об образовании
            if (Student.ContractDate.HasValue)
            {
                var eduIssueDate = isSpo ? Student.DiplomaSPO?.IssueDate : Student.Document?.IssueDate;
                if (eduIssueDate.HasValue && Student.ContractDate < eduIssueDate)
                    ModelState.AddModelError("Student.ContractDate", "Дата договора не может быть раньше даты выдачи документа об образовании");
            }

            // Уникальность СНИЛС
            if (!string.IsNullOrEmpty(Student.Snils?.Number))
            {
                var exists = await _context.Students.FirstOrDefaultAsync(s => s.Snils!.Number == Student.Snils.Number);
                if (exists != null) ModelState.AddModelError("Student.Snils.Number", "Студент с таким СНИЛС уже существует");
            }

            // Проверка ФИО по словарю (предупреждение)
            if (!_nameValidator.IsNameValid(Student.Name))
                TempData["Warning"] = $"Имя «{Student.Name}» не найдено в словаре. Проверьте правильность.";
            if (!_nameValidator.IsSurnameValid(Student.Surname))
                TempData["Warning"] += $" Фамилия «{Student.Surname}» не найдена в словаре.";

            // Убираем ложные ошибки
            ModelState.Remove("Student");
            ModelState.Remove("Student.Passport");
            ModelState.Remove("Student.Snils");
            ModelState.Remove("Student.Document");
            ModelState.Remove("Student.Total");

            if (!ModelState.IsValid)
            {
                ViewData["EducationId"] = new SelectList(_context.Educations, "Id", "Name");
                ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "GroupName");
                ViewData["EducationFormId"] = new SelectList(_context.EducationForms, "Id", "Name");
                return Page();
            }

            // --- 3. СОХРАНЕНИЕ СТУДЕНТА (сначала, чтобы получить Id) ---
            Student.IsSurnameDeclinable = IsSurnameDeclinable;
            Student.Declensions = _declensionService.GenerateForStudent(Student, IsSurnameDeclinable).ToList();
            Student.AdditionalDocs = new AdditionalDocs();

            await _studentRepository.AddAsync(Student);

            // --- 4. ОБРАБОТКА ФАЙЛОВ И ССЫЛОК (теперь Student.Id точно есть) ---
            if (PassScan != null)
            {
                Student.AdditionalDocs.PassScanPath = await _fileStorage.SaveFileAsync(PassScan, Student.Id, "passport");
                Student.AdditionalDocs.IsPassScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["PassScanUrl"]))
            {
                Student.AdditionalDocs.PassScanPath = Request.Form["PassScanUrl"];
                Student.AdditionalDocs.IsPassScaned = true;
            }

            if (SnilsScan != null)
            {
                Student.AdditionalDocs.SnilsScanPath = await _fileStorage.SaveFileAsync(SnilsScan, Student.Id, "snils");
                Student.AdditionalDocs.IsSnilsScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["SnilsScanUrl"]))
            {
                Student.AdditionalDocs.SnilsScanPath = Request.Form["SnilsScanUrl"];
                Student.AdditionalDocs.IsSnilsScaned = true;
            }

            if (EdDocScan != null)
            {
                Student.AdditionalDocs.EdDocScanPath = await _fileStorage.SaveFileAsync(EdDocScan, Student.Id, "education");
                Student.AdditionalDocs.IsEdDocScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["EdDocScanUrl"]))
            {
                Student.AdditionalDocs.EdDocScanPath = Request.Form["EdDocScanUrl"];
                Student.AdditionalDocs.IsEdDocScaned = true;
            }

            if (ContractScan != null)
            {
                Student.AdditionalDocs.ContractScanPath = await _fileStorage.SaveFileAsync(ContractScan, Student.Id, "contract");
                Student.AdditionalDocs.IsContractScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["ContractScanUrl"]))
            {
                Student.AdditionalDocs.ContractScanPath = Request.Form["ContractScanUrl"];
                Student.AdditionalDocs.IsContractScaned = true;
            }

            if (PhotoScan != null)
            {
                Student.AdditionalDocs.PhotoScanPath = await _fileStorage.SaveFileAsync(PhotoScan, Student.Id, "photo");
                Student.AdditionalDocs.IsPhotoScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["PhotoScanUrl"]))
            {
                Student.AdditionalDocs.PhotoScanPath = Request.Form["PhotoScanUrl"];
                Student.AdditionalDocs.IsPhotoScaned = true;
            }

            if (Spravka086yScan != null)
            {
                Student.AdditionalDocs.Spravka086yScanPath = await _fileStorage.SaveFileAsync(Spravka086yScan, Student.Id, "spravka086y");
                Student.AdditionalDocs.Is086yScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["Spravka086yScanUrl"]))
            {
                Student.AdditionalDocs.Spravka086yScanPath = Request.Form["Spravka086yScanUrl"];
                Student.AdditionalDocs.Is086yScaned = true;
            }

            if (MillDocScan != null)
            {
                Student.AdditionalDocs.MillDocScanPath = await _fileStorage.SaveFileAsync(MillDocScan, Student.Id, "milldoc");
                Student.AdditionalDocs.IsMillDocScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["MillDocScanUrl"]))
            {
                Student.AdditionalDocs.MillDocScanPath = Request.Form["MillDocScanUrl"];
                Student.AdditionalDocs.IsMillDocScaned = true;
            }

            if (ApplicationScan != null)
            {
                Student.AdditionalDocs.ApplicationScanPath = await _fileStorage.SaveFileAsync(ApplicationScan, Student.Id, "application");
                Student.AdditionalDocs.IsApplicationScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["ApplicationScanUrl"]))
            {
                Student.AdditionalDocs.ApplicationScanPath = Request.Form["ApplicationScanUrl"];
                Student.AdditionalDocs.IsApplicationScaned = true;
            }

            // --- 5. СОХРАНЕНИЕ AdditionalDocs ---
            _context.AdditionalDocs.Update(Student.AdditionalDocs);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}