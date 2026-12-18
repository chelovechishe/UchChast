using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Services
{
    public class DeclensionService : IDeclensionService
    {
        public Declension GenerateDeclensions(string partOfName, string value, bool isDeclinable)
        {
            var result = new Declension
            {
                PartOfName = partOfName,
                Nominative = value
            };

            // Если не склоняется (например, "Черных", "Добош") — все падежи одинаковые
            if (!isDeclinable || string.IsNullOrWhiteSpace(value))
            {
                result.Genitive = value;
                result.Dative = value;
                result.Accusative = value;
                result.Instrumental = value;
                result.Prepositional = value;
                return result;
            }

            // Приводим к нижнему регистру для анализа окончания, но сохраняем оригинал
            string lower = value.ToLower();

            // Определяем тип: мужской/женский/средний по окончанию
            char lastChar = lower[^1];

            switch (lastChar)
            {
                // === МУЖСКИЕ ФАМИЛИИ/ИМЕНА на согласную (Иванов, Петр, Алексей) ===
                case 'в':
                case 'н':
                case 'й':
                case 'р':
                case 'л':
                case 'м':
                case 'п':
                case 'с':
                case 'т':
                case 'ф':
                case 'ц':
                case 'ч':
                case 'ш':
                case 'щ':
                    // Иванов -> Иванова, Иванову, Иванова, Ивановым, об Иванове
                    result.Genitive = value + "а";
                    result.Dative = value + "у";
                    result.Accusative = value + "а";
                    result.Instrumental = value + "ым";
                    result.Prepositional = value + "е";
                    break;

                // === ЖЕНСКИЕ ФАМИЛИИ на -ОВА, -ЕВА, -ИНА (Иванова, Петрова) ===
                case 'а':
                    if (lower.EndsWith("ова") || lower.EndsWith("ева") || lower.EndsWith("ина"))
                    {
                        // Иванова -> Ивановой, Иванову, Иванову, Ивановой, об Ивановой
                        string root = value[..^1]; // отрезаем "а"
                        result.Genitive = root + "ой";
                        result.Dative = root + "ой";
                        result.Accusative = root + "у";
                        result.Instrumental = root + "ой";
                        result.Prepositional = root + "ой";
                    }
                    else if (lower.EndsWith("ая")) // Какая-нибудь редкая
                    {
                        result.Genitive = value[..^2] + "ой";
                        result.Dative = value[..^2] + "ой";
                        result.Accusative = value[..^2] + "ую";
                        result.Instrumental = value[..^2] + "ой";
                        result.Prepositional = value[..^2] + "ой";
                    }
                    else // Просто на -а (например, Ахмедова, Соколова)
                    {
                        result.Genitive = value[..^1] + "ы";
                        result.Dative = value[..^1] + "е";
                        result.Accusative = value[..^1] + "у";
                        result.Instrumental = value[..^1] + "ой";
                        result.Prepositional = value[..^1] + "е";
                    }
                    break;

                // === МУЖСКИЕ на -ИЙ (например, Чуракаев — не сюда, а на -й: Андрей, Николай) ===
                case 'я':
                    result.Genitive = value[..^1] + "и";
                    result.Dative = value[..^1] + "е";
                    result.Accusative = value[..^1] + "ю";
                    result.Instrumental = value[..^1] + "ей";
                    result.Prepositional = value[..^1] + "е";
                    break;

                // === ЖЕНСКИЕ на согласную (Любовь, Нинель) — сложный случай, часто не склоняются ===
                // === МУЖСКИЕ на -Ь (Игорь) — склоняются ===
                case 'ь':
                    // Считаем мужским (Игорь -> Игоря, Игорю...)
                    result.Genitive = value[..^1] + "я";
                    result.Dative = value[..^1] + "ю";
                    result.Accusative = value[..^1] + "я";
                    result.Instrumental = value[..^1] + "ем";
                    result.Prepositional = value[..^1] + "е";
                    break;

                // === Остальные (О, Е, У, Ю, Ы, Э) — обычно не склоняются ===
                default:
                    result.Genitive = value;
                    result.Dative = value;
                    result.Accusative = value;
                    result.Instrumental = value;
                    result.Prepositional = value;
                    break;
            }

            return result;
        }

        public IEnumerable<Declension> GenerateForStudent(Student student, bool isSurnameDeclinable)
        {
            var list = new List<Declension>();

            list.Add(GenerateDeclensions("Surname", student.Surname, isSurnameDeclinable));
            // Имя и отчество склоняются всегда (кроме редких случаев, но оператор поправит)
            list.Add(GenerateDeclensions("Name", student.Name, true));
            list.Add(GenerateDeclensions("Patronymic", student.Patronymic, true));

            return list;
        }
    }
}