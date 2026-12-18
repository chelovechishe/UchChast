using Application.Interfaces;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Domain.Entities;

namespace Infrastructure.Services
{
    public class WordGeneratorService : IWordGeneratorService
    {
        public Task<byte[]> GenerateTitlePageAsync(Student student)
        {
            using var stream = new MemoryStream();

            using (var wordDocument = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
            {
                var mainPart = wordDocument.AddMainDocumentPart();
                mainPart.Document = new Document();
                var body = mainPart.Document.AppendChild(new Body());

                var admissionYear = student.ContractDate?.Year.ToString()
                    ?? student.Group?.Year.ToString()
                    ?? "";

                // Настройка полей страницы (как в бланке)
                var sectionProperties = new SectionProperties(
                    new PageMargin
                    {
                        Top = 1134,
                        Right = 850,
                        Bottom = 1134,
                        Left = 1701,
                        Header = 708,
                        Footer = 708,
                        Gutter = 0
                    }
                );
                body.AppendChild(sectionProperties);

                // === ШАПКА ===
                AddParagraph(body, "АВТОНОМНАЯ НЕКОММЕРЧЕСКАЯ ОРГАНИЗАЦИЯ", true, 12, JustificationValues.Center);
                AddParagraph(body, "ПРОФЕССИОНАЛЬНАЯ ОБРАЗОВАТЕЛЬНАЯ ОРГАНИЗАЦИЯ", true, 12, JustificationValues.Center);
                AddParagraph(body, "МОСКОВСКИЙ МЕЖДУНАРОДНЫЙ КОЛЛЕДЖ ЦИФРОВЫХ", true, 12, JustificationValues.Center);
                AddParagraph(body, "ТЕХНОЛОГИЙ «АКАДЕМИЯ ТОП»", true, 12, JustificationValues.Center);
                AddParagraph(body, "", false, 10, JustificationValues.Left);

                // === БЛОК С ФОРМОЙ ОБУЧЕНИЯ И СПЕЦИАЛЬНОСТЬЮ ===
                var infoTable = new Table();
                var infoTableProps = new TableProperties(
                    new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
                    new TableBorders(
                        new TopBorder { Val = BorderValues.None }, new BottomBorder { Val = BorderValues.None },
                        new LeftBorder { Val = BorderValues.None }, new RightBorder { Val = BorderValues.None },
                        new InsideHorizontalBorder { Val = BorderValues.None }, new InsideVerticalBorder { Val = BorderValues.None }
                    )
                );
                infoTable.AppendChild(infoTableProps);

                infoTable.AppendChild(CreateInfoRow("Форма обучения", student.EducationForm?.Name ?? ""));
                infoTable.AppendChild(CreateInfoRow("Год поступления", admissionYear));
                infoTable.AppendChild(CreateInfoRow("№ Личного дела", ""));
                infoTable.AppendChild(CreateInfoRow("Профессия/\nспециальность", student.Group?.Speciality?.Name ?? ""));
                body.AppendChild(infoTable);

                // === ЗАГОЛОВОК ===
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "УЧЕБНАЯ КАРТОЧКА ОБУЧАЮЩЕГОСЯ", true, 14, JustificationValues.Center);
                AddParagraph(body, "", false, 10, JustificationValues.Left);

                // === ПУНКТЫ 1-11 ===
                AddNumberedParagraph(body, "1.", "Фамилия", student.Surname);
                AddNumberedParagraph(body, "2.", "Имя", student.Name);
                AddNumberedParagraph(body, "3.", "Отчество", student.Patronymic);
                AddNumberedParagraph(body, "4.", "Дата рождения", student.BirthDate.ToString("dd.MM.yyyy"));

                // 5. Паспорт
                var passParagraph = new Paragraph();
                passParagraph.AppendChild(new ParagraphProperties(new Justification { Val = JustificationValues.Left }));
                var passRun = new Run();
                passRun.AppendChild(new RunProperties(new FontSize { Val = "24" }, new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }));
                passRun.AppendChild(new Text("5. Паспорт: серия ") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(student.Passport?.Series ?? "______") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(" № ") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(student.Passport?.Number ?? "______") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(" кем выдан ") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(student.Passport?.WhoIssued ?? "____________________________________") { Space = SpaceProcessingModeValues.Preserve });
                passParagraph.AppendChild(passRun);
                body.AppendChild(passParagraph);

                AddNumberedParagraph(body, "", "дата выдачи", student.Passport?.IssueDate?.ToString("dd.MM.yyyy") ?? "__________", "код подразделения", student.Passport?.Code ?? "______");

                AddNumberedParagraph(body, "6.", "Адрес места регистрации (с указанием индекса)", student.RegistrationAddress ?? "");
                AddNumberedParagraph(body, "7.", "Адрес фактического проживания (с указанием индекса)", student.ActualAddress ?? "");
                AddNumberedParagraph(body, "8.", "Телефон:", student.Phone ?? "");
                AddNumberedParagraph(body, "9.", "Адрес электронной почты:", student.Email ?? "");
                AddNumberedParagraph(body, "10.", "Образование (основное общее, среднее общее, среднее профессиональное):", student.Education?.Name ?? "");

                var eduName = student.Education?.Name ?? "";
                string educationDocText;
                if (eduName.Contains("профессиональное", StringComparison.OrdinalIgnoreCase))
                {
                    educationDocText = student.DiplomaSPO != null
                        ? $"{student.DiplomaSPO.OrganizationName ?? ""} {student.DiplomaSPO.Series ?? ""} {student.DiplomaSPO.Number ?? ""} от {student.DiplomaSPO.IssueDate?.ToString("dd.MM.yyyy") ?? ""}"
                        : "—";
                }
                else
                {
                    educationDocText = student.Document != null
                        ? $"{student.Document.OrganizationName ?? ""} {student.Document.Series ?? ""} {student.Document.Number ?? ""} от {student.Document.IssueDate?.ToString("dd.MM.yyyy") ?? ""}"
                        : "—";
                }
                AddNumberedParagraph(body, "11.", "Документ об образовании", educationDocText);

                // === 12. ОТМЕТКИ О ДВИЖЕНИИ ===
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "12. Отметки о движении:", true, 12, JustificationValues.Left);
                AddParagraph(body, "", false, 10, JustificationValues.Left);

                var movementTable = CreateMovementTable(student);
                body.AppendChild(movementTable);


                mainPart.Document.Save();
            }

            return Task.FromResult(stream.ToArray());
        }
        public Task<byte[]> GenerateFullCardAsync(Student student)
        {
            return GenerateStudentCardAsync(student);
        }
        public Task<byte[]> GenerateStudentCardAsync(Student student)
        {
            using var stream = new MemoryStream();

            using (var wordDocument = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
            {
                var mainPart = wordDocument.AddMainDocumentPart();
                mainPart.Document = new Document();
                var body = mainPart.Document.AppendChild(new Body());
                var admissionYear = student.ContractDate?.Year.ToString()
                ?? student.Group?.Year.ToString()
                ?? "";
                // Настройка полей страницы (как в бланке)
                var sectionProperties = new SectionProperties(
                    new PageMargin
                    {
                        Top = 1134,    // 2 см
                        Right = 850,   // 1.5 см
                        Bottom = 1134, // 2 см
                        Left = 1701,   // 3 см (для подшивки)
                        Header = 708,
                        Footer = 708,
                        Gutter = 0
                    }
                );
                body.AppendChild(sectionProperties);

                // === ШАПКА ===
                AddParagraph(body, "АВТОНОМНАЯ НЕКОММЕРЧЕСКАЯ ОРГАНИЗАЦИЯ", true, 12, JustificationValues.Center);
                AddParagraph(body, "ПРОФЕССИОНАЛЬНАЯ ОБРАЗОВАТЕЛЬНАЯ ОРГАНИЗАЦИЯ", true, 12, JustificationValues.Center);
                AddParagraph(body, "МОСКОВСКИЙ МЕЖДУНАРОДНЫЙ КОЛЛЕДЖ ЦИФРОВЫХ", true, 12, JustificationValues.Center);
                AddParagraph(body, "ТЕХНОЛОГИЙ «АКАДЕМИЯ ТОП»", true, 12, JustificationValues.Center);
                AddParagraph(body, "", false, 10, JustificationValues.Left);

                // === БЛОК С ФОРМОЙ ОБУЧЕНИЯ И СПЕЦИАЛЬНОСТЬЮ (таблица 2 колонки) ===
                var infoTable = new Table();
                var infoTableProps = new TableProperties(
                    new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
                    new TableBorders(
                        new TopBorder { Val = BorderValues.None },
                        new BottomBorder { Val = BorderValues.None },
                        new LeftBorder { Val = BorderValues.None },
                        new RightBorder { Val = BorderValues.None },
                        new InsideHorizontalBorder { Val = BorderValues.None },
                        new InsideVerticalBorder { Val = BorderValues.None }
                    )
                );
                infoTable.AppendChild(infoTableProps);

                // Строка 1: Форма обучения
                infoTable.AppendChild(CreateInfoRow("Форма обучения", student.EducationForm?.Name ?? ""));
                // Строка 2: Год поступления
                infoTable.AppendChild(CreateInfoRow("Год поступления", admissionYear));
                // Строка 3: № Личного дела
                infoTable.AppendChild(CreateInfoRow("№ Личного дела", ""));
                // Строка 4: Профессия/специальность
                infoTable.AppendChild(CreateInfoRow("Профессия/\nспециальность", student.Group?.Speciality?.Name ?? ""));

                body.AppendChild(infoTable);

                // === ЗАГОЛОВОК ===
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "УЧЕБНАЯ КАРТОЧКА ОБУЧАЮЩЕГОСЯ", true, 14, JustificationValues.Center);
                AddParagraph(body, "", false, 10, JustificationValues.Left);

                // === ПУНКТЫ 1-11 ===
                AddNumberedParagraph(body, "1.", "Фамилия", student.Surname);
                AddNumberedParagraph(body, "2.", "Имя", student.Name);
                AddNumberedParagraph(body, "3.", "Отчество", student.Patronymic);
                AddNumberedParagraph(body, "4.", "Дата рождения", student.BirthDate.ToString("dd.MM.yyyy"));

                // 5. Паспорт
                var passParagraph = new Paragraph();
                passParagraph.AppendChild(new ParagraphProperties(new Justification { Val = JustificationValues.Left }));
                var passRun = new Run();
                passRun.AppendChild(new RunProperties(new FontSize { Val = "24" }, new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }));
                passRun.AppendChild(new Text("5. Паспорт: серия ") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(student.Passport?.Series ?? "______") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(" № ") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(student.Passport?.Number ?? "______") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(" кем выдан ") { Space = SpaceProcessingModeValues.Preserve });
                passRun.AppendChild(new Text(student.Passport?.WhoIssued ?? "____________________________________") { Space = SpaceProcessingModeValues.Preserve });
                passParagraph.AppendChild(passRun);
                body.AppendChild(passParagraph);

                AddNumberedParagraph(body, "", "дата выдачи", student.Passport?.IssueDate?.ToString("dd.MM.yyyy") ?? "__________", "код подразделения", student.Passport?.Code ?? "______");

                AddNumberedParagraph(body, "6.", "Адрес места регистрации (с указанием индекса)", student.RegistrationAddress ?? "");
                AddNumberedParagraph(body, "7.", "Адрес фактического проживания (с указанием индекса)", student.ActualAddress ?? "");
                AddNumberedParagraph(body, "8.", "Телефон:", student.Phone ?? "");
                AddNumberedParagraph(body, "9.", "Адрес электронной почты:", student.Email ?? "");
                AddNumberedParagraph(body, "10.", "Образование (основное общее, среднее общее, среднее профессиональное):", student.Education?.Name ?? "");
                var eduName = student.Education?.Name ?? "";
                string educationDocText;

                if (eduName.Contains("профессиональное", StringComparison.OrdinalIgnoreCase))
                {
                    // СПО
                    educationDocText = student.DiplomaSPO != null
                        ? $"{student.DiplomaSPO.OrganizationName ?? ""} {student.DiplomaSPO.Series ?? ""} {student.DiplomaSPO.Number ?? ""} от {student.DiplomaSPO.IssueDate?.ToString("dd.MM.yyyy") ?? ""}"
                        : "—";
                }
                else
                {
                    // Общее
                    educationDocText = student.Document != null
                        ? $"{student.Document.OrganizationName ?? ""} {student.Document.Series ?? ""} {student.Document.Number ?? ""} от {student.Document.IssueDate?.ToString("dd.MM.yyyy") ?? ""}"
                        : "—";
                }

                AddNumberedParagraph(body, "11.", "Документ об образовании", educationDocText);

                // === 12. ОТМЕТКИ О ДВИЖЕНИИ ===
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "12. Отметки о движении:", true, 12, JustificationValues.Left);
                AddParagraph(body, "", false, 10, JustificationValues.Left);

                var movementTable = CreateMovementTable(student);
                body.AppendChild(movementTable);

                // === 13. ВЫПОЛНЕНИЕ УЧЕБНОГО ПЛАНА ===
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "13. Выполнение учебного плана:", true, 12, JustificationValues.Left);
                AddParagraph(body, "", false, 10, JustificationValues.Left);

                var syllabusTable = CreateSyllabusTable(student);
                body.AppendChild(syllabusTable);

                // === 14-17. ВКР, ДЕМОЭКЗАМЕН, ДИПЛОМ ===
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "14. Выпускная квалификационная работа (дипломная работа (дипломный проект))", true, 12, JustificationValues.Left);
                AddNumberedParagraph(body, "", "Тема:", student.Total?.DiplomaWork?.Theme ?? "");
                AddNumberedParagraph(body, "", "Работа защищена с оценкой", student.Total?.DiplomaWork?.Grade?.Name ?? "");
                AddNumberedParagraph(body, "", "Протокол от", student.Total?.DiplomaWork?.ProtocolDate?.ToString("dd.MM.yyyy") ?? "", "№", student.Total?.DiplomaWork?.ProtocolNumber ?? "");

                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "15. Демонстрационный экзамен", true, 12, JustificationValues.Left);
                AddNumberedParagraph(body, "", "Дата сдачи", student.Total?.DemonstrationExam?.Date?.ToString("dd.MM.yyyy") ?? "");
                AddNumberedParagraph(body, "", "Оценка", student.Total?.DemonstrationExam?.Grade?.Name ?? "");
                AddNumberedParagraph(body, "", "Протокол от", student.Total?.DemonstrationExam?.ProtocolDate?.ToString("dd.MM.yyyy") ?? "", "№", student.Total?.DemonstrationExam?.ProtocolNumber ?? "");

                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "16. Решением Государственной экзаменационной комиссии", true, 12, JustificationValues.Left);
                AddNumberedParagraph(body, "", "(Протокол от", student.Total?.DemonstrationExam?.ProtocolDate?.ToString("dd.MM.yyyy") ?? "", "№", student.Total?.DemonstrationExam?.ProtocolNumber ?? "");
                AddNumberedParagraph(body, "", "присвоена квалификация", student.Total?.DemonstrationExam?.Qualification ?? "");

                //AddParagraph(body, "", false, 10, JustificationValues.Left);
                //AddParagraph(body, "17. Получен:", true, 12, JustificationValues.Left);
                //AddParagraph(body, "Диплом о среднем профессиональном образовании", true, 12, JustificationValues.Left);
                //AddNumberedParagraph(body, "", "Регистрационный номер", student.Total?.Diploma?.RegistrationNumber ?? "");
                //AddNumberedParagraph(body, "", "Дата выдачи", student.Total?.Diploma?.IsuueDate?.ToString("dd.MM.yyyy") ?? "");

                //AddParagraph(body, "", false, 10, JustificationValues.Left);
                //AddParagraph(body, "Диплом о среднем профессиональном образовании с отличием", true, 12, JustificationValues.Left);
                //AddNumberedParagraph(body, "", "Регистрационный номер", student.Total?.Diploma?.IsRed == true ? student.Total.Diploma.RegistrationNumber : "");
                //AddNumberedParagraph(body, "", "Дата выдачи", student.Total?.Diploma?.IsRed == true ? student.Total.Diploma.IsuueDate?.ToString("dd.MM.yyyy") : "");

                if (student.Total?.Diploma?.IsRed == true)
                {
                    AddParagraph(body, "Диплом о среднем профессиональном образовании с отличием", true, 12, JustificationValues.Left);
                    AddNumberedParagraph(body, "", "Регистрационный номер", student.Total.Diploma.RegistrationNumber ?? "");
                    AddNumberedParagraph(body, "", "Дата выдачи", student.Total.Diploma.IsuueDate?.ToString("dd.MM.yyyy") ?? "");
                }
                else
                {
                    AddParagraph(body, "Диплом о среднем профессиональном образовании", true, 12, JustificationValues.Left);
                    AddNumberedParagraph(body, "", "Регистрационный номер", student.Total?.Diploma?.RegistrationNumber ?? "");
                    AddNumberedParagraph(body, "", "Дата выдачи", student.Total?.Diploma?.IsuueDate?.ToString("dd.MM.yyyy") ?? "");
                }
                var director = student.Total?.Director;
                string directorName = director != null
    ? $"{director.Surname} {(!string.IsNullOrEmpty(director.Name) ? director.Name[0] + "." : "")}{(!string.IsNullOrEmpty(director.Patronymic) ? director.Patronymic[0] + "." : "")}".Trim()
    : "_________________________";
                // === ПОДПИСЬ ===
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "Руководитель", false, 12, JustificationValues.Left);
                AddParagraph(body, $"образовательной организации {director?.Surname} {director?.Name[0]}. {director?.Patronymic[0]}. / _________________________", false, 12, JustificationValues.Left);
                AddParagraph(body, "", false, 10, JustificationValues.Left);
                AddParagraph(body, "М.П.", false, 12, JustificationValues.Left);

                mainPart.Document.Save();
            }

            return Task.FromResult(stream.ToArray());
        }
        // --- ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ---

        private void AddParagraph(Body body, string text, bool bold, int fontSize, JustificationValues justification)
        {
            var paragraph = new Paragraph();
            var paragraphProperties = new ParagraphProperties(
                new Justification { Val = justification },
                new SpacingBetweenLines { After = "120" } // Отступ после параграфа
            );
            paragraph.AppendChild(paragraphProperties);

            var run = new Run();
            var runProperties = new RunProperties(
                new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" },
                new FontSize { Val = (fontSize * 2).ToString() }
            );

            if (bold) runProperties.AppendChild(new Bold());

            run.AppendChild(runProperties);
            run.AppendChild(new Text(text) { Space = SpaceProcessingModeValues.Preserve });
            paragraph.AppendChild(run);
            body.AppendChild(paragraph);
        }

        private void AddNumberedParagraph(Body body, string number, string label, string value, string label2 = "", string value2 = "")
        {
            var paragraph = new Paragraph();
            var paragraphProperties = new ParagraphProperties(
                new Justification { Val = JustificationValues.Left },
                new SpacingBetweenLines { After = "100" }
            );
            paragraph.AppendChild(paragraphProperties);

            var run = new Run();
            var runProps = new RunProperties(
                new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" },
                new FontSize { Val = "24" } // 12pt
            );

            run.AppendChild(runProps);

            if (!string.IsNullOrEmpty(number))
                run.AppendChild(new Text($"{number} ") { Space = SpaceProcessingModeValues.Preserve });

            run.AppendChild(new Text(label) { Space = SpaceProcessingModeValues.Preserve });

            if (!string.IsNullOrEmpty(value))
            {
                run.AppendChild(new Text(" ") { Space = SpaceProcessingModeValues.Preserve });
                var valueRun = new Run(new RunProperties(new Underline { Val = UnderlineValues.Single }, new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }, new FontSize { Val = "24" }));
                valueRun.AppendChild(new Text(value) { Space = SpaceProcessingModeValues.Preserve });
                paragraph.AppendChild(run);
                paragraph.AppendChild(valueRun);
            }
            else
            {
                paragraph.AppendChild(run);
            }

            if (!string.IsNullOrEmpty(label2))
            {
                var run2 = new Run(new RunProperties(new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }, new FontSize { Val = "24" }));
                run2.AppendChild(new Text($" {label2} ") { Space = SpaceProcessingModeValues.Preserve });
                paragraph.AppendChild(run2);

                var value2Run = new Run(new RunProperties(new Underline { Val = UnderlineValues.Single }, new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }, new FontSize { Val = "24" }));
                value2Run.AppendChild(new Text(value2) { Space = SpaceProcessingModeValues.Preserve });
                paragraph.AppendChild(value2Run);
            }

            body.AppendChild(paragraph);
        }

        private TableRow CreateInfoRow(string label, string value)
        {
            var row = new TableRow();

            // Колонка 1: Label
            var cell1 = new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = "3000" }));
            var p1 = new Paragraph(new ParagraphProperties(new Justification { Val = JustificationValues.Left }));
            p1.AppendChild(new Run(new RunProperties(new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }, new FontSize { Val = "24" }), new Text(label) { Space = SpaceProcessingModeValues.Preserve }));
            cell1.AppendChild(p1);
            row.AppendChild(cell1);

            // Колонка 2: Value (с подчеркиванием)
            var cell2 = new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = "7000" }));
            var p2 = new Paragraph(new ParagraphProperties(new Justification { Val = JustificationValues.Left }));
            var run2 = new Run(new RunProperties(new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }, new FontSize { Val = "24" }));
            run2.AppendChild(new Text(value) { Space = SpaceProcessingModeValues.Preserve });
            p2.AppendChild(run2);

            // Добавляем нижнюю границу для ячейки (визуально имитирует подчеркивание)
            cell2.AppendChild(p2);
            cell2.AppendChild(new TableCellProperties(new TableCellBorders(new BottomBorder { Val = BorderValues.Single, Size = 6 })));

            row.AppendChild(cell2);
            return row;
        }

        private Table CreateMovementTable(Student student)
        {
            var table = new Table();
            var props = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 6 },
                    new BottomBorder { Val = BorderValues.Single, Size = 6 },
                    new LeftBorder { Val = BorderValues.Single, Size = 6 },
                    new RightBorder { Val = BorderValues.Single, Size = 6 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
                )
            );
            table.AppendChild(props);

            // Заголовок
            var headerRow = new TableRow();
            headerRow.AppendChild(CreateCell("Курс", true));
            headerRow.AppendChild(CreateCell("№ и дата приказа", true));
            headerRow.AppendChild(CreateCell("Наименование приказа", true));
            table.AppendChild(headerRow);

            // Данные (по умолчанию 1 курс, зачисление)
            if (student.Movements != null && student.Movements.Any())
            {
                foreach (var m in student.Movements)
                {
                    var row = new TableRow();
                    row.AppendChild(CreateCell(m.Course ?? ""));
                    row.AppendChild(CreateCell($"{m.MoveNumber} от {m.MoveDate:dd.MM.yyyy}"));
                    row.AppendChild(CreateCell(m.Order?.Name ?? ""));
                    table.AppendChild(row);
                }
            }
            else
            {
                // Заглушка, если нет приказов
                var row = new TableRow();
                row.AppendChild(CreateCell("1"));
                row.AppendChild(CreateCell(""));
                row.AppendChild(CreateCell("Приказ о зачислении"));
                table.AppendChild(row);

                // Пустые строки для заполнения
                for (int i = 0; i < 6; i++)
                {
                    var emptyRow = new TableRow();
                    emptyRow.AppendChild(CreateCell(""));
                    emptyRow.AppendChild(CreateCell(""));
                    emptyRow.AppendChild(CreateCell(""));
                    table.AppendChild(emptyRow);
                }
            }

            return table;
        }

        private Table CreateSyllabusTable(Student student)
        {
            var table = new Table();
            var props = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 6 },
                    new BottomBorder { Val = BorderValues.Single, Size = 6 },
                    new LeftBorder { Val = BorderValues.Single, Size = 6 },
                    new RightBorder { Val = BorderValues.Single, Size = 6 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
                )
            );
            table.AppendChild(props);

            // Заголовок
            var headerRow = new TableRow();
            headerRow.AppendChild(CreateCell("№ п/п", true));
            headerRow.AppendChild(CreateCell("Наименование учебного предмета, курса, дисциплины (модуля)", true));
            headerRow.AppendChild(CreateCell("Количество часов", true));
            headerRow.AppendChild(CreateCell("Форма аттестации", true));
            headerRow.AppendChild(CreateCell("Оценка прописью", true));
            table.AppendChild(headerRow);

            // Данные
            int index = 1;
            if (student.Group?.Syllabi != null && student.Group.Syllabi.Any())
            {
                foreach (var syl in student.Group.Syllabi)
                {
                    var row = new TableRow();
                    row.AppendChild(CreateCell(index.ToString()));
                    row.AppendChild(CreateCell(syl.Subject?.Name ?? ""));
                    row.AppendChild(CreateCell(syl.Hours.ToString()));
                    row.AppendChild(CreateCell(syl.FormAttestation?.Name ?? ""));

                    // Ищем оценку студента по этому предмету
                    var grade = student.StudySyllabusAttestations?
                        .FirstOrDefault(a => a.SyllabusId == syl.Id)?.Grade?.Name ?? "";

                    row.AppendChild(CreateCell(grade));
                    table.AppendChild(row);
                    index++;
                }
            }
            else
            {
                // Пустые строки, если нет данных
                for (int i = 0; i < 10; i++)
                {
                    var row = new TableRow();
                    row.AppendChild(CreateCell(index.ToString()));
                    row.AppendChild(CreateCell(""));
                    row.AppendChild(CreateCell(""));
                    row.AppendChild(CreateCell(""));
                    row.AppendChild(CreateCell(""));
                    table.AppendChild(row);
                    index++;
                }
            }

            return table;
        }

        private TableCell CreateCell(string text, bool bold = false)
        {
            var cell = new TableCell();
            var p = new Paragraph(new ParagraphProperties(new Justification { Val = JustificationValues.Center }));
            var r = new Run();
            var rp = new RunProperties(new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }, new FontSize { Val = "20" }); // 10pt для таблиц
            if (bold) rp.AppendChild(new Bold());
            r.AppendChild(rp);
            r.AppendChild(new Text(text) { Space = SpaceProcessingModeValues.Preserve });
            p.AppendChild(r);
            cell.AppendChild(p);
            return cell;
        }
    }
}