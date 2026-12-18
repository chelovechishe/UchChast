using Application.Interfaces;
using ClosedXML.Excel;
using Domain.Entities;
using Microsoft.AspNetCore.Hosting;

namespace Infrastructure.Services
{
    public class ExcelGeneratorService : IExcelGeneratorService
    {
        private readonly IWebHostEnvironment _environment;
        public ExcelGeneratorService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public Task<byte[]> GenerateFisExportAsync(IEnumerable<Student> students)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Выгрузка ФИС");

            // === ЗАГОЛОВКИ (ТОЧНО ПО ШАБЛОНУ ИЗ EXCEL) ===
            string[] headers = new[]
            {
                "№", "ФИО", "Дата рождения", "Специальность/профессия", "База классов",
                "№ телефона", "№ договора", "Дата договора", "№ СНИЛС",
                "Серия паспорта", "№ паспорта", "Кем выдан паспорт", "Дата выдачи", "Код подразделения",
                "Место рождения (из паспорта, 1 страница)", "Прописка из паспорта",
                "Серия аттестата", "№ аттестата", "Дата выдачи аттестата", "Какой организацией выдан аттестат", "Средний балл аттестата",
                "Скан аттестата", "Скан договора", "Скан паспорта (1 стр+прописка)", "Скан СНИЛС", "Скан фото 3х4", "Скан справки 086у", "Скан приписного (если есть 18)", "Скан заявления о зачислении",
                "Дополнительно"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Alignment.WrapText = true; // Чтобы длинные заголовки переносились
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // === ДАННЫЕ ===
            int row = 2;
            int index = 1;
            foreach (var student in students)
            {
                // ФИО в одну строку
                string fio = $"{student.Surname} {student.Name} {student.Patronymic}".Trim();

                

                worksheet.Cell(row, 1).Value = index;
                worksheet.Cell(row, 2).Value = fio;
                worksheet.Cell(row, 3).Value = student.BirthDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 4).Value = student.Group?.Speciality?.Name ?? "";
                worksheet.Cell(row, 5).Value = student.Education?.Name ?? "";
                worksheet.Cell(row, 6).Value = FormatPhoneForExcel(student.Phone);
                // № договора и дата — если есть в БД (пока пусто, если нет полей)
                worksheet.Cell(row, 7).Value = ""; // № договора
                worksheet.Cell(row, 8).Value = ""; // Дата договора
                worksheet.Cell(row, 9).Value = student.Snils?.Number ?? "";
                worksheet.Cell(row, 10).Value = student.Passport?.Series ?? "";
                worksheet.Cell(row, 11).Value = student.Passport?.Number ?? "";
                worksheet.Cell(row, 12).Value = student.Passport?.WhoIssued ?? "";
                worksheet.Cell(row, 13).Value = student.Passport?.IssueDate?.ToString("dd.MM.yyyy") ?? "";
                worksheet.Cell(row, 14).Value = student.Passport?.Code ?? "";
                worksheet.Cell(row, 15).Value = student.Snils?.BirthPlace ?? "";
                worksheet.Cell(row, 16).Value = student.RegistrationAddress ?? "";
                worksheet.Cell(row, 17).Value = student.Document?.Series ?? "";
                worksheet.Cell(row, 18).Value = student.Document?.Number ?? "";
                worksheet.Cell(row, 19).Value = student.Document?.IssueDate?.ToString("dd.MM.yyyy") ?? "";
                worksheet.Cell(row, 20).Value = student.Document?.OrganizationName ?? "";
                worksheet.Cell(row, 21).Value = ""; // Средний балл (пока нет поля — оставляем пустым)

                // === СКАНЫ (флаги из AdditionalDocs) ===
                var docs = student.AdditionalDocs;
                InsertScanImage(worksheet, row, 22, student.AdditionalDocs?.EdDocScanPath, "Аттестат");
                InsertScanImage(worksheet, row, 23, student.AdditionalDocs?.ContractScanPath, "Договор");
                InsertScanImage(worksheet, row, 24, student.AdditionalDocs?.PassScanPath, "Паспорт");
                InsertScanImage(worksheet, row, 25, student.AdditionalDocs?.SnilsScanPath, "СНИЛС");
                InsertScanImage(worksheet, row, 26, student.AdditionalDocs?.PhotoScanPath, "Фото");
                InsertScanImage(worksheet, row, 27, student.AdditionalDocs?.Spravka086yScanPath, "Справка 086у");
                InsertScanImage(worksheet, row, 28, student.AdditionalDocs?.MillDocScanPath, "Приписное");
                InsertScanImage(worksheet, row, 29, student.AdditionalDocs?.ApplicationScanPath, "Заявление");

                worksheet.Row(row).Height = 90;

                // Границы для строки
                var range = worksheet.Range(row, 1, row, headers.Length);
                range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                row++;
                index++;
            }

            // Автоширина и фиксация шапки
            worksheet.Columns().AdjustToContents();
            worksheet.SheetView.FreezeRows(1); // Фиксируем первую строку

            // Сохраняем в поток
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }
        private void InsertScanImage(IXLWorksheet ws, int row, int col, string? relativePath, string label)
        {
            if (string.IsNullOrEmpty(relativePath)) { ws.Cell(row, col).Value = "—"; return; }

            // Если это ссылка на облако — выводим её
            if (relativePath.StartsWith("http"))
            {
                ws.Cell(row, col).Value = relativePath;
                return;
            }
            var webRoot = _environment.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
            var fullPath = Path.Combine(webRoot, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (!File.Exists(fullPath))
            {
                ws.Cell(row, col).Value = "файл не найден";
                return;
            }

            var ext = Path.GetExtension(fullPath).ToLowerInvariant();
            if (ext == ".pdf")
            {
                // PDF не вставляем — пишем путь
                ws.Cell(row, col).Value = $"PDF: {relativePath}";
                return;
            }

            try
            {
                var img = ws.AddPicture(fullPath).MoveTo(ws.Cell(row, col));
                img.WithSize(80, 80);
            }
            catch
            {
                ws.Cell(row, col).Value = "ошибка загрузки";
            }

        }
        string FormatPhoneForExcel(string? phone)
        {
            if (string.IsNullOrEmpty(phone)) return "";
            // Убираем всё, кроме цифр
            var digits = new string(phone.Where(char.IsDigit).ToArray());
            // Если начинается с 7 — заменяем на 8
            if (digits.Length == 11 && digits[0] == '7')
                digits = "8" + digits.Substring(1);
            // Форматируем: 8(XXX) XXX-XX-XX
            if (digits.Length == 11)
                return $"{digits[0]}({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
            return phone;
        }
    }
}