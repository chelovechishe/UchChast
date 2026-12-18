using Amazon.S3;
using Application.Interfaces;
using Domain.Entities;
using Domain.Entities.AdditionalClasses;
using Infrastructure;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<Context>(options =>
{
    var rawConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                              ?? "Data Source=test.db";

    // Парсим строку подключения, чтобы вытащить путь к файлу
    var builderCs = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(rawConnectionString);
    var dbPath = builderCs.DataSource;

    // Если путь относительный — делаем его абсолютным относительно папки с .exe
    if (!string.IsNullOrEmpty(dbPath) && !Path.IsPathRooted(dbPath))
    {
        dbPath = Path.Combine(AppContext.BaseDirectory, dbPath);
        builderCs.DataSource = dbPath;
    }

    options.UseSqlite(builderCs.ConnectionString);
});

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IDeclensionService, DeclensionService>();
builder.Services.AddScoped<IWordGeneratorService, WordGeneratorService>();
builder.Services.AddScoped<IExcelGeneratorService, ExcelGeneratorService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ComplianceService>();
builder.Services.AddHttpClient<DaDataService>();
builder.Services.AddHostedService<ApplicationCleanupService>();
if (!string.IsNullOrEmpty(builder.Configuration["S3:AccessKey"]))
{
    builder.Services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(
        builder.Configuration["S3:AccessKey"],
        builder.Configuration["S3:SecretKey"],
        new AmazonS3Config
        {
            ServiceURL = builder.Configuration["S3:ServiceUrl"],
            ForcePathStyle = true
        }));
}

builder.Services.AddSingleton<NameValidatorService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

//var seedData = args.Contains("--seed");
var seedData = true;

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<Context>();
    context.Database.EnsureCreated();

    // === 1. СПРАВОЧНИКИ ===
    if (!context.Educations.Any())
    {
        context.Educations.AddRange(
            new Education { Name = "Основное общее" },
            new Education { Name = "Среднее общее" },
            new Education { Name = "Среднее профессиональное" }
        );
        context.SaveChanges();
    }

    if (!context.EducationForms.Any())
    {
        context.EducationForms.AddRange(
            new EducationForm { Name = "Очная" },
            new EducationForm { Name = "Заочная" },
            new EducationForm { Name = "Очно-заочная" }
        );
        context.SaveChanges();
    }

    if (!context.Grades.Any())
    {
        context.Grades.AddRange(
            new Grade { Name = "Отлично" },
            new Grade { Name = "Хорошо" },
            new Grade { Name = "Удовлетворительно" },
            new Grade { Name = "Неудовлетворительно" },
            new Grade { Name = "Зачтено" }
        );
        context.SaveChanges();
    }

    if (!context.FormAttestations.Any())
    {
        context.FormAttestations.AddRange(
            new FormAttestation { Name = "Экзамен" },
            new FormAttestation { Name = "Зачет" },
            new FormAttestation { Name = "Дифференцированный зачет" }
        );
        context.SaveChanges();
    }

    if (!context.Orders.Any())
    {
        context.Orders.AddRange(
            new Order { Name = "Приказ о зачислении" },
            new Order { Name = "Приказ об отчислении" },
            new Order { Name = "Приказ о переводе" },
            new Order { Name = "Приказ о предоставлении академического отпуска" }
        );
        context.SaveChanges();
    }

    // === 2. СПЕЦИАЛЬНОСТИ ===
    if (!context.Specialities.Any())
    {
        context.Specialities.AddRange(
            new Speciality { Code = "09.02.07", Name = "Информационные системы и программирование" },
            new Speciality { Code = "09.02.01", Name = "Компьютерные сети" },
            new Speciality { Code = "09.02.03", Name = "Программирование в компьютерных системах" },
            new Speciality { Code = "54.02.01", Name = "Дизайн (по отраслям)" },
            new Speciality { Code = "42.02.01", Name = "Реклама" }
        );
        context.SaveChanges();
    }

    // === 3. ДИРЕКТОРА ===
    if (seedData || !context.Directors.Any())
    {
        context.Directors.AddRange(
            new Director { Surname = "Иванов", Name = "Иван", Patronymic = "Иванович", IsCurrent = false },
            new Director { Surname = "Петров", Name = "Пётр", Patronymic = "Петрович", IsCurrent = false },
            new Director { Surname = "Сидоров", Name = "Сергей", Patronymic = "Сергеевич", IsCurrent = true }
        );
        context.SaveChanges();
    }

    // === 4. ПРЕДМЕТЫ (20-30 для примера) ===
    if (seedData || !context.Subjects.Any())
    {
        var subjectNames = new[]
        {
            "Русский язык", "Литература", "Математика", "Информатика", "История",
            "Обществознание", "Физика", "Химия", "Биология", "География",
            "Английский язык", "Физическая культура", "ОБЖ",
            "Основы программирования", "Алгоритмы и структуры данных", "Базы данных",
            "Веб-разработка", "Мобильная разработка", "Компьютерные сети",
            "Операционные системы", "Архитектура ЭВМ", "Дизайн интерфейсов",
            "Графический дизайн", "Типографика", "Цветоведение",
            "Экономика организации", "Менеджмент", "Документационное обеспечение",
            "Инженерная графика", "Стандартизация и сертификация"
        };
        foreach (var name in subjectNames)
            context.Subjects.Add(new Subjects { Name = name });
        context.SaveChanges();
    }

    // === 5. ГРУППЫ (10 групп) ===
    if (seedData || !context.Groups.Any())
    {
        var specs = context.Specialities.ToList();
        var groupsData = new[]
        {
            ("ИС-21", specs[0].Id, 2024), ("ИС-22", specs[0].Id, 2024),
            ("ИС-23", specs[0].Id, 2025), ("ИС-24", specs[0].Id, 2025),
            ("КС-21", specs[1].Id, 2024), ("КС-22", specs[1].Id, 2025),
            ("ПКС-21", specs[2].Id, 2024), ("ПКС-22", specs[2].Id, 2025),
            ("Д-21", specs[3].Id, 2024), ("Д-22", specs[3].Id, 2025),
            ("Р-21", specs[4].Id, 2024)
        };
        foreach (var (name, specId, year) in groupsData)
            context.Groups.Add(new Group { GroupName = name, SpecialityId = specId, Year = year });
        context.SaveChanges();
    }

    // === 6. УЧЕБНЫЙ ПЛАН (Syllabus) ===
    if (seedData || !context.Syllabi.Any())
    {
        var groups = context.Groups.ToList();
        var subjects = context.Subjects.ToList();
        var formAttestations = context.FormAttestations.ToList();
        var rnd = new Random(42);

        foreach (var group in groups)
        {
            // Каждой группе — 15-20 предметов
            var groupSubjects = subjects.OrderBy(_ => rnd.Next()).Take(rnd.Next(15, 20)).ToList();
            foreach (var subject in groupSubjects)
            {
                context.Syllabi.Add(new Syllabus
                {
                    GroupId = group.Id,
                    SubjectId = subject.Id,
                    Hours = rnd.Next(30, 180),
                    FormAttestationId = formAttestations[rnd.Next(formAttestations.Count)].Id
                });
            }
        }
        context.SaveChanges();
    }

    // === 7. СТУДЕНТЫ (30-50) ===
    if (seedData || !context.Students.Any())
    {
        var groups = context.Groups.ToList();
        var educations = context.Educations.ToList();
        var eduForms = context.EducationForms.ToList();
        var rnd = new Random(123);

        var surnames = new[] { "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов", "Васильев", "Соколов", "Михайлов", "Новиков", "Фёдоров", "Морозов", "Волков", "Алексеев", "Лебедев", "Семёнов", "Егоров", "Павлов", "Козлов", "Степанов" };
        var names = new[] { "Иван", "Пётр", "Сергей", "Алексей", "Дмитрий", "Андрей", "Михаил", "Николай", "Владимир", "Олег" };
        var patronymics = new[] { "Иванович", "Петрович", "Сергеевич", "Алексеевич", "Дмитриевич", "Андреевич", "Михайлович", "Николаевич", "Владимирович", "Олегович" };

        for (int i = 0; i < 40; i++)
        {
            var group = groups[rnd.Next(groups.Count)];
            bool isApplicant = i < 10; // первые 10 — абитуриенты
            bool isGraduated = i >= 10 && i < 15; // 10-15 — выпускники

            var student = new Student
            {
                Surname = surnames[rnd.Next(surnames.Length)] + (rnd.Next(2) == 0 ? "" : "а"),
                Name = names[rnd.Next(names.Length)],
                Patronymic = patronymics[rnd.Next(patronymics.Length)],
                BirthDate = DateTime.Now.AddYears(-rnd.Next(16, 25)).AddDays(-rnd.Next(365)),
                Phone = $"+7 (9{rnd.Next(10, 99)}) {rnd.Next(100, 999)}-{rnd.Next(10, 99)}-{rnd.Next(10, 99)}",
                Email = $"student{i}@example.com",
                RegistrationAddress = $"г. Москва, ул. Примерная, д. {rnd.Next(1, 100)}",
                ActualAddress = $"г. Москва, ул. Примерная, д. {rnd.Next(1, 100)}",
                EducationId = educations[rnd.Next(educations.Count)].Id,
                EducationFormId = eduForms[rnd.Next(eduForms.Count)].Id,
                GroupId = isApplicant ? null : group.Id,
                ContractNumber = isApplicant ? null : $"Д-{rnd.Next(1000, 9999)}",
                ContractDate = isApplicant ? null : DateTime.Now.AddYears(-rnd.Next(0, 3)),
                Passport = new PassModel
                {
                    Series = rnd.Next(1000, 9999).ToString(),
                    Number = rnd.Next(100000, 999999).ToString(),
                    WhoIssued = "ОВД г. Москвы",
                    IssueDate = DateTime.Now.AddYears(-rnd.Next(1, 10)),
                    Code = $"{rnd.Next(100, 999)}-{rnd.Next(100, 999)}"
                },
                Snils = new SnilsModel
                {
                    Number = $"{rnd.Next(100, 999)}-{rnd.Next(100, 999)}-{rnd.Next(100, 999)} {rnd.Next(10, 99)}",
                    BirthPlace = "г. Москва",
                    Sex = rnd.Next(2) == 0 ? "М" : "Ж"
                },
                Document = new EducationDocument
                {
                    OrganizationName = "МБОУ СОШ №" + rnd.Next(1, 200),
                    Series = rnd.Next(1000, 9999).ToString(),
                    Number = rnd.Next(100000, 999999).ToString(),
                    IssueDate = DateTime.Now.AddYears(-rnd.Next(1, 5)),
                    AverageScore = Math.Round(rnd.NextDouble() * 2 + 3, 2)
                },
                IsSurnameDeclinable = true
            };

            student.Declensions = new List<Declension>
            {
                new Declension { PartOfName = "Surname", Nominative = student.Surname, Genitive = student.Surname + "а", Dative = student.Surname + "у", Accusative = student.Surname + "а", Instrumental = student.Surname + "ым", Prepositional = student.Surname + "е" },
                new Declension { PartOfName = "Name", Nominative = student.Name, Genitive = student.Name + "а", Dative = student.Name + "у", Accusative = student.Name + "а", Instrumental = student.Name + "ом", Prepositional = student.Name + "е" },
                new Declension { PartOfName = "Patronymic", Nominative = student.Patronymic, Genitive = student.Patronymic + "а", Dative = student.Patronymic + "у", Accusative = student.Patronymic + "а", Instrumental = student.Patronymic + "ем", Prepositional = student.Patronymic + "е" }
            };

            context.Students.Add(student);
        }
        context.SaveChanges();
    }

    // === 8. УСПЕВАЕМОСТЬ ===
    if (seedData || !context.StudySyllabusAttestations.Any())
    {
        var students = context.Students.Where(s => s.GroupId != null).ToList();
        var syllabi = context.Syllabi.ToList();
        var grades = context.Grades.ToList();
        var rnd = new Random(456);

        foreach (var student in students)
        {
            var studentSyllabi = syllabi.Where(s => s.GroupId == student.GroupId).ToList();
            foreach (var syl in studentSyllabi.Take(rnd.Next(5, studentSyllabi.Count)))
            {
                context.StudySyllabusAttestations.Add(new StudySyllabusAttestation
                {
                    StudentId = student.Id,
                    SyllabusId = syl.Id,
                    GradeId = grades[rnd.Next(grades.Count)].Id
                });
            }
        }
        context.SaveChanges();
    }

    // === 9. ПОЛЬЗОВАТЕЛИ ===
    if (!context.Users.Any())
    {
        var users = new[]
        {
            new User { Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"), Role = "Admin" },
            new User { Username = "admin2", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin2"), Role = "Admin" },
            new User { Username = "admin3", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin3"), Role = "Admin" },
            new User { Username = "operator1", PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator1"), Role = "Operator" },
            new User { Username = "operator2", PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator2"), Role = "Operator" },
            new User { Username = "operator3", PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator3"), Role = "Operator" },
            new User { Username = "operator4", PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator4"), Role = "Operator" },
            new User { Username = "operator5", PasswordHash = BCrypt.Net.BCrypt.HashPassword("operator5"), Role = "Operator" }
        };
        context.Users.AddRange(users);
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();