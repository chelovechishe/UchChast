using Microsoft.AspNetCore.Hosting;

namespace Infrastructure.Services
{
    public class NameValidatorService
    {
        private readonly HashSet<string> _names;
        private readonly HashSet<string> _surnames;

        public NameValidatorService(IWebHostEnvironment env)
        {
            var webRoot = env.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
            _names = LoadSet(Path.Combine(webRoot, "data", "names.txt"));
            _surnames = LoadSet(Path.Combine(webRoot, "data", "surnames.txt"));
        }

        private static HashSet<string> LoadSet(string path)
        {
            if (!File.Exists(path)) return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            return File.ReadAllLines(path)
                .Select(l => l.TrimStart('\uFEFF').Trim())
                .Where(l => !string.IsNullOrEmpty(l))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        public bool IsNameValid(string? name) => string.IsNullOrEmpty(name) || _names.Contains(name);
        public bool IsSurnameValid(string? surname) => string.IsNullOrEmpty(surname) || _surnames.Contains(surname);
    }
}