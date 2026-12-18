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
    public class UpdateModel : PageModel
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IDeclensionService _declensionService;
        private readonly Infrastructure.Context _context;
        private readonly IFileStorageService _fileStorage;
        private readonly DaDataService _daData;
        private readonly NameValidatorService _nameValidator;
        public UpdateModel(NameValidatorService nameValidator, IStudentRepository studentRepository, IDeclensionService declensionService, Infrastructure.Context context, IFileStorageService fileStorage, DaDataService daData)
        {
            _studentRepository = studentRepository;
            _declensionService = declensionService;
            _context = context;
            _fileStorage = fileStorage;
            _daData = daData;
            _nameValidator = nameValidator;
        }

        [BindProperty]
        public Domain.Entities.Student Student { get; set; } = default!;

        [BindProperty]
        public bool IsSurnameDeclinable { get; set; } = true;

        [BindProperty]
        public List<Declension> EditableDeclensions { get; set; } = new();
        
        [BindProperty]
        public List<MovementInputModel> NewMovements { get; set; } = new();

        [BindProperty] public IFormFile? PassScan { get; set; }
        [BindProperty] public IFormFile? SnilsScan { get; set; }
        [BindProperty] public IFormFile? EdDocScan { get; set; }
        [BindProperty] public IFormFile? ContractScan { get; set; }
        [BindProperty] public IFormFile? PhotoScan { get; set; }
        [BindProperty] public IFormFile? Spravka086yScan { get; set; }
        [BindProperty] public IFormFile? MillDocScan { get; set; }
        [BindProperty] public IFormFile? ApplicationScan { get; set; }
        
       
        public class MovementInputModel
        {
            public string Course { get; set; } = string.Empty;
            public long MoveNumber { get; set; }
            public DateTime MoveDate { get; set; }
            public long OrderId { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(long? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.Passport)
                .Include(s => s.Snils)
                .Include(s => s.Document)
                .Include(s => s.Declensions)
                .Include(s => s.AdditionalDocs)
                .Include(s => s.Movements).ThenInclude(m => m.Order)
                .Include(s => s.Total).ThenInclude(t => t.DiplomaWork)
                .Include(s => s.Total).ThenInclude(t => t.DemonstrationExam)
                .Include(s => s.Total).ThenInclude(t => t.Diploma)
                .Include(s => s.Total)
                .Include(s => s.DiplomaSPO)
                .FirstOrDefaultAsync(m => m.Id == id);
            var education = await _context.Educations.FindAsync(student.EducationId);

            bool isSpo = education?.Name.Contains("профессиональное") == true;
            ViewData["IsSpo"] = isSpo;

            if (student == null) return NotFound();

            Student = student;
            Student.Passport ??= new PassModel();
            Student.Snils ??= new SnilsModel();
            Student.Document ??= new EducationDocument();
            Student.AdditionalDocs ??= new AdditionalDocs();

            NewMovements = student.Movements?
                .Select(m => new MovementInputModel
                {
                    Course = m.Course ?? "",
                    MoveNumber = m.MoveNumber,
                    MoveDate = m.MoveDate,
                    OrderId = m.OrderId
                }).ToList() ?? new List<MovementInputModel>();

            // Устанавливаем галочку из сохранённого флага
            IsSurnameDeclinable = student.IsSurnameDeclinable;

            // Загружаем склонения (если есть)
            if (student.Declensions != null && student.Declensions.Any())
            {
                EditableDeclensions = student.Declensions.ToList();
            }
            else
            {
                EditableDeclensions = new List<Declension>();
            }

            ViewData["EducationId"] = new SelectList(_context.Educations, "Id", "Name");
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "GroupName");
            ViewData["EducationFormId"] = new SelectList(_context.EducationForms, "Id", "Name");
            ViewData["SpecialityId"] = new SelectList(_context.Specialities, "Id", "Name");
            ViewData["Orders"] = new SelectList(_context.Orders, "Id", "Name");
            ViewData["Grades"] = new SelectList(_context.Grades, "Id", "Name");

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

            // --- 1. ИНИЦИАЛИЗАЦИЯ ---
            Student.Total ??= new Total();
            Student.Total.DiplomaWork ??= new DiplomWork();
            Student.Total.DemonstrationExam ??= new DemonstrationExam();
            Student.Total.Diploma ??= new Diploma();
            Student.Passport ??= new PassModel();
            Student.Snils ??= new SnilsModel();
            Student.Document ??= new EducationDocument();

            Student.IsSurnameDeclinable = IsSurnameDeclinable;

            var education = await _context.Educations.FindAsync(Student.EducationId);
            bool isSpo = education?.Name.Contains("профессиональное") == true;

            // --- 2. ВАЛИДАЦИЯ ---
            if (Student.Passport?.IssueDate < Student.BirthDate.AddYears(14))
                ModelState.AddModelError("Student.Passport.IssueDate", "Паспорт не может быть выдан раньше 14 лет");
            if (!string.IsNullOrEmpty(Student.Surname) && char.IsLower(Student.Surname[0]))
                ModelState.AddModelError("Student.Surname", "Фамилия должна начинаться с заглавной буквы");

            if (Student.Total?.Diploma?.IsuueDate.HasValue == true)
            {
                var minDiplomaDate = Student.ContractDate.HasValue
                    ? new DateTime(Student.ContractDate.Value.Year, 1, 1)
                    : Student.BirthDate.AddYears(16);
                if (Student.Total.Diploma.IsuueDate < minDiplomaDate)
                    ModelState.AddModelError("Student.Total.Diploma.IsuueDate", "Дата выдачи диплома не может быть раньше года договора");
                if (Student.Total.Diploma.IsuueDate > DateTime.Now.AddYears(1))
                    ModelState.AddModelError("Student.Total.Diploma.IsuueDate", "Дата выдачи диплома не может быть в будущем");
            }

            if (Student.Total?.DemonstrationExam?.Date.HasValue == true)
            {
                var admissionYear = Student.Group?.Year ?? Student.ContractDate?.Year ?? Student.BirthDate.Year + 16;
                if (Student.Total.DemonstrationExam.Date.Value.Year < admissionYear)
                    ModelState.AddModelError("Student.Total.DemonstrationExam.Date", "Дата демоэкзамена не может быть раньше года поступления");
                if (Student.Total.DemonstrationExam.Date > DateTime.Now.AddYears(1))
                    ModelState.AddModelError("Student.Total.DemonstrationExam.Date", "Дата демоэкзамена не может быть в будущем");
            }

            if (Student.Total?.DemonstrationExam?.ProtocolDate.HasValue == true)
            {
                var examDate = Student.ContractDate.HasValue
                    ? new DateTime(Student.ContractDate.Value.Year, 1, 1)
                    : Student.BirthDate.AddYears(16);
                if (Student.Total.DemonstrationExam.ProtocolDate < examDate)
                    ModelState.AddModelError("Student.Total.DemonstrationExam.ProtocolDate", "Дата протокола не может быть раньше даты сдачи экзамена");
            }

            if (Student.BirthDate > DateTime.Now)
                ModelState.AddModelError("Student.BirthDate", "Дата рождения не может быть в будущем");
            if (Student.Passport?.IssueDate > DateTime.Now)
                ModelState.AddModelError("Student.Passport.IssueDate", "Дата выдачи паспорта не может быть в будущем");
            if (Student.ContractDate > DateTime.Now.AddYears(1))
                ModelState.AddModelError("Student.ContractDate", "Дата договора не может быть более чем через год");

            if (!string.IsNullOrEmpty(Student.Snils?.Number))
            {
                var exists = await _context.Students.FirstOrDefaultAsync(s => s.Snils!.Number == Student.Snils.Number && s.Id != Student.Id);
                if (exists != null) ModelState.AddModelError("Student.Snils.Number", "Студент с таким СНИЛС уже существует");
            }

            if (Student.Total?.DiplomaWork?.ProtocolDate.HasValue == true)
            {
                var minVkrDate = Student.BirthDate.AddYears(16);
                if (Student.Total.DiplomaWork.ProtocolDate < minVkrDate)
                    ModelState.AddModelError("Student.Total.DiplomaWork.ProtocolDate", "Дата протокола ВКР не может быть раньше 16 лет");
            }

            if (Student.Document?.IssueDate < Student.BirthDate.AddYears(12))
                ModelState.AddModelError("Student.Document.IssueDate", "Аттестат не может быть выдан раньше 12 лет");
            if (isSpo && Student.DiplomaSPO?.IssueDate.HasValue == true && Student.DiplomaSPO.IssueDate < Student.BirthDate.AddYears(16))
                ModelState.AddModelError("Student.DiplomaSPO.IssueDate", "Диплом СПО не может быть выдан раньше 16 лет");

            if (Student.ContractDate.HasValue)
            {
                var eduIssueDate = isSpo ? Student.DiplomaSPO?.IssueDate : Student.Document?.IssueDate;
                if (eduIssueDate.HasValue && Student.ContractDate < eduIssueDate)
                    ModelState.AddModelError("Student.ContractDate", "Дата договора не может быть раньше даты выдачи документа об образовании");
            }

            if (!_nameValidator.IsNameValid(Student.Name))
                TempData["Warning"] = $"Имя «{Student.Name}» не найдено в словаре. Проверьте правильность.";
            if (!_nameValidator.IsSurnameValid(Student.Surname))
                TempData["Warning"] += $" Фамилия «{Student.Surname}» не найдена в словаре.";

            ModelState.Remove("Student");
            ModelState.Remove("Student.Passport");
            ModelState.Remove("Student.Snils");
            ModelState.Remove("Student.Document");
            ModelState.Remove("Student.Total");
            ModelState.Remove("Student.Total.DiplomaWork");
            ModelState.Remove("Student.Total.DemonstrationExam");
            ModelState.Remove("Student.Total.Diploma");

            if (NewMovements != null && Student.ContractDate.HasValue)
            {
                for (int i = 0; i < NewMovements.Count; i++)
                {
                    if (NewMovements[i].OrderId != 0 && NewMovements[i].MoveDate < Student.ContractDate.Value)
                        ModelState.AddModelError($"NewMovements[{i}].MoveDate", "Дата приказа не может быть раньше даты договора");
                }
            }


            if (!ModelState.IsValid)
            {
                EditableDeclensions = Student.Declensions?.ToList() ?? new List<Declension>();
                if (EditableDeclensions.Count == 0 && Student.Declensions == null)
                    EditableDeclensions = _declensionService.GenerateForStudent(Student, IsSurnameDeclinable).ToList();

                ViewData["EducationId"] = new SelectList(_context.Educations, "Id", "Name");
                ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "GroupName");
                ViewData["EducationFormId"] = new SelectList(_context.EducationForms, "Id", "Name");
                ViewData["SpecialityId"] = new SelectList(_context.Specialities, "Id", "Name");
                ViewData["Orders"] = new SelectList(_context.Orders, "Id", "Name");
                return Page();
            }

            // --- 3. СКЛОНЕНИЯ ---
            var existingDeclensions = await _context.Declensions.Where(d => d.StudentId == Student.Id).ToListAsync();
            _context.Declensions.RemoveRange(existingDeclensions);

            if (EditableDeclensions != null && EditableDeclensions.Any())
            {
                foreach (var d in EditableDeclensions)
                {
                    d.Id = 0;
                    d.StudentId = Student.Id;
                    _context.Declensions.Add(d);
                }
            }
            else
            {
                var generated = _declensionService.GenerateForStudent(Student, IsSurnameDeclinable).ToList();
                foreach (var d in generated) { d.StudentId = Student.Id; _context.Declensions.Add(d); }
            }

            // --- 4. ОБНОВЛЕНИЕ СТУДЕНТА ---
            var existingStudent = await _context.Students
                .Include(s => s.Total).ThenInclude(t => t.DiplomaWork)
                .Include(s => s.Total).ThenInclude(t => t.DemonstrationExam)
                .Include(s => s.Total).ThenInclude(t => t.Diploma)
                .FirstOrDefaultAsync(s => s.Id == Student.Id);

            if (existingStudent == null) return NotFound();

            _context.Entry(existingStudent).CurrentValues.SetValues(Student);
            _context.Entry(existingStudent.Passport).CurrentValues.SetValues(Student.Passport);
            _context.Entry(existingStudent.Snils).CurrentValues.SetValues(Student.Snils);
            _context.Entry(existingStudent.Document).CurrentValues.SetValues(Student.Document);

            // --- 5. ОБНОВЛЕНИЕ TOTAL ---
            if (Student.Total != null)
            {
                if (existingStudent.Total == null)
                {
                    existingStudent.Total = new Total { StudentId = existingStudent.Id };
                    _context.Totals.Add(existingStudent.Total);
                }

                if (Student.Total.DiplomaWork != null)
                {
                    if (existingStudent.Total.DiplomaWork == null)
                    {
                        existingStudent.Total.DiplomaWork = new DiplomWork();
                        _context.DiplomWorks.Add(existingStudent.Total.DiplomaWork);
                    }
                    existingStudent.Total.DiplomaWork.Theme = Student.Total.DiplomaWork.Theme;
                    existingStudent.Total.DiplomaWork.GradeId = Student.Total.DiplomaWork.GradeId;
                    existingStudent.Total.DiplomaWork.ProtocolDate = Student.Total.DiplomaWork.ProtocolDate;
                    existingStudent.Total.DiplomaWork.ProtocolNumber = Student.Total.DiplomaWork.ProtocolNumber;
                }

                if (Student.Total.DemonstrationExam != null)
                {
                    if (existingStudent.Total.DemonstrationExam == null)
                    {
                        existingStudent.Total.DemonstrationExam = new DemonstrationExam();
                        _context.DemonstrationExams.Add(existingStudent.Total.DemonstrationExam);
                    }
                    existingStudent.Total.DemonstrationExam.Date = Student.Total.DemonstrationExam.Date;
                    existingStudent.Total.DemonstrationExam.GradeId = Student.Total.DemonstrationExam.GradeId;
                    existingStudent.Total.DemonstrationExam.ProtocolDate = Student.Total.DemonstrationExam.ProtocolDate;
                    existingStudent.Total.DemonstrationExam.ProtocolNumber = Student.Total.DemonstrationExam.ProtocolNumber;
                    existingStudent.Total.DemonstrationExam.Qualification = Student.Total.DemonstrationExam.Qualification;
                }

                if (Student.Total.Diploma != null)
                {
                    if (existingStudent.Total.Diploma == null)
                    {
                        existingStudent.Total.Diploma = new Diploma();
                        _context.Diplomas.Add(existingStudent.Total.Diploma);
                    }
                    existingStudent.Total.Diploma.RegistrationNumber = Student.Total.Diploma.RegistrationNumber;
                    existingStudent.Total.Diploma.IsuueDate = Student.Total.Diploma.IsuueDate;
                    existingStudent.Total.Diploma.IsRed = Student.Total.Diploma.IsRed;
                }
            }

            // --- 6. ОБНОВЛЕНИЕ DIPLOMASPO / DOCUMENT ---
            if (isSpo)
            {
                if (Student.DiplomaSPO != null)
                {
                    if (existingStudent.DiplomaSPO == null)
                    {
                        existingStudent.DiplomaSPO = new DiplomaSPO { StudentId = existingStudent.Id };
                        _context.DiplomaSPOs.Add(existingStudent.DiplomaSPO);
                    }
                    existingStudent.DiplomaSPO.OrganizationName = Student.DiplomaSPO.OrganizationName;
                    existingStudent.DiplomaSPO.Series = Student.DiplomaSPO.Series;
                    existingStudent.DiplomaSPO.Number = Student.DiplomaSPO.Number;
                    existingStudent.DiplomaSPO.IssueDate = Student.DiplomaSPO.IssueDate;
                    existingStudent.DiplomaSPO.Qualification = Student.DiplomaSPO.Qualification;
                }
                if (existingStudent.Document != null)
                {
                    existingStudent.Document.OrganizationName = null;
                    existingStudent.Document.Series = null;
                    existingStudent.Document.Number = null;
                    existingStudent.Document.IssueDate = null;
                    existingStudent.Document.AverageScore = null;
                }
            }
            else
            {
                if (Student.Document != null)
                {
                    existingStudent.Document ??= new EducationDocument();
                    existingStudent.Document.OrganizationName = Student.Document.OrganizationName;
                    existingStudent.Document.Series = Student.Document.Series;
                    existingStudent.Document.Number = Student.Document.Number;
                    existingStudent.Document.IssueDate = Student.Document.IssueDate;
                    existingStudent.Document.AverageScore = Student.Document.AverageScore;
                }
                if (existingStudent.DiplomaSPO != null)
                {
                    _context.DiplomaSPOs.Remove(existingStudent.DiplomaSPO);
                    existingStudent.DiplomaSPO = null;
                }
            }

            // --- 7. ПРИКАЗЫ ---
            var oldMovements = await _context.Movements.Where(m => m.StudentId == Student.Id).ToListAsync();
            _context.Movements.RemoveRange(oldMovements);

            if (NewMovements != null)
            {
                foreach (var m in NewMovements.Where(x => !string.IsNullOrEmpty(x.Course) && x.OrderId != 0))
                {
                    _context.Movements.Add(new Movement
                    {
                        Course = m.Course,
                        MoveNumber = m.MoveNumber,
                        MoveDate = m.MoveDate,
                        OrderId = m.OrderId,
                        StudentId = Student.Id
                    });
                }
            }

            

            // --- 8. СОХРАНЕНИЕ СТУДЕНТА ---
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(Student.Id)) return NotFound();
                throw;
            }

            // --- 9. ОБРАБОТКА ФАЙЛОВ И ССЫЛОК (ПОСЛЕ сохранения) ---
            var existingDocs = await _context.AdditionalDocs.FirstOrDefaultAsync(a => a.StudentId == Student.Id);
            if (existingDocs == null)
            {
                existingDocs = new AdditionalDocs { StudentId = Student.Id };
            }

            if (PassScan != null)
            {
                if (!string.IsNullOrEmpty(existingDocs.PassScanPath)) _fileStorage.DeleteFile(existingDocs.PassScanPath);
                existingDocs.PassScanPath = await _fileStorage.SaveFileAsync(PassScan, Student.Id, "passport");
                existingDocs.IsPassScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["PassScanUrl"]))
            {
                existingDocs.PassScanPath = Request.Form["PassScanUrl"];
                existingDocs.IsPassScaned = true;
            }

            if (SnilsScan != null)
            {
                if (!string.IsNullOrEmpty(existingDocs.SnilsScanPath)) _fileStorage.DeleteFile(existingDocs.SnilsScanPath);
                existingDocs.SnilsScanPath = await _fileStorage.SaveFileAsync(SnilsScan, Student.Id, "snils");
                existingDocs.IsSnilsScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["SnilsScanUrl"]))
            {
                existingDocs.SnilsScanPath = Request.Form["SnilsScanUrl"];
                existingDocs.IsSnilsScaned = true;
            }

            if (EdDocScan != null)
            {
                if (!string.IsNullOrEmpty(existingDocs.EdDocScanPath)) _fileStorage.DeleteFile(existingDocs.EdDocScanPath);
                existingDocs.EdDocScanPath = await _fileStorage.SaveFileAsync(EdDocScan, Student.Id, "education");
                existingDocs.IsEdDocScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["EdDocScanUrl"]))
            {
                existingDocs.EdDocScanPath = Request.Form["EdDocScanUrl"];
                existingDocs.IsEdDocScaned = true;
            }

            if (ContractScan != null)
            {
                if (!string.IsNullOrEmpty(existingDocs.ContractScanPath)) _fileStorage.DeleteFile(existingDocs.ContractScanPath);
                existingDocs.ContractScanPath = await _fileStorage.SaveFileAsync(ContractScan, Student.Id, "contract");
                existingDocs.IsContractScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["ContractScanUrl"]))
            {
                existingDocs.ContractScanPath = Request.Form["ContractScanUrl"];
                existingDocs.IsContractScaned = true;
            }

            if (PhotoScan != null)
            {
                if (!string.IsNullOrEmpty(existingDocs.PhotoScanPath)) _fileStorage.DeleteFile(existingDocs.PhotoScanPath);
                existingDocs.PhotoScanPath = await _fileStorage.SaveFileAsync(PhotoScan, Student.Id, "photo");
                existingDocs.IsPhotoScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["PhotoScanUrl"]))
            {
                existingDocs.PhotoScanPath = Request.Form["PhotoScanUrl"];
                existingDocs.IsPhotoScaned = true;
            }

            if (Spravka086yScan != null)
            {
                if (!string.IsNullOrEmpty(existingDocs.Spravka086yScanPath)) _fileStorage.DeleteFile(existingDocs.Spravka086yScanPath);
                existingDocs.Spravka086yScanPath = await _fileStorage.SaveFileAsync(Spravka086yScan, Student.Id, "spravka086y");
                existingDocs.Is086yScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["Spravka086yScanUrl"]))
            {
                existingDocs.Spravka086yScanPath = Request.Form["Spravka086yScanUrl"];
                existingDocs.Is086yScaned = true;
            }

            if (MillDocScan != null)
            {
                if (!string.IsNullOrEmpty(existingDocs.MillDocScanPath)) _fileStorage.DeleteFile(existingDocs.MillDocScanPath);
                existingDocs.MillDocScanPath = await _fileStorage.SaveFileAsync(MillDocScan, Student.Id, "milldoc");
                existingDocs.IsMillDocScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["MillDocScanUrl"]))
            {
                existingDocs.MillDocScanPath = Request.Form["MillDocScanUrl"];
                existingDocs.IsMillDocScaned = true;
            }

            if (ApplicationScan != null)
            {
                if (!string.IsNullOrEmpty(existingDocs.ApplicationScanPath)) _fileStorage.DeleteFile(existingDocs.ApplicationScanPath);
                existingDocs.ApplicationScanPath = await _fileStorage.SaveFileAsync(ApplicationScan, Student.Id, "application");
                existingDocs.IsApplicationScaned = true;
            }
            else if (!string.IsNullOrEmpty(Request.Form["ApplicationScanUrl"]))
            {
                existingDocs.ApplicationScanPath = Request.Form["ApplicationScanUrl"];
                existingDocs.IsApplicationScaned = true;
            }

            Student.AdditionalDocs = existingDocs;

            // --- 10. СОХРАНЕНИЕ AdditionalDocs ---
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(Student.Id)) return NotFound();
                throw;
            }

            return RedirectToPage("./Index");
        }

        private bool StudentExists(long id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}