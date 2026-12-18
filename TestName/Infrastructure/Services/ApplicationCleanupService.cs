using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class ApplicationCleanupService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<ApplicationCleanupService> _logger;
        private bool _cleanedThisYear;

        public ApplicationCleanupService(IServiceProvider services, ILogger<ApplicationCleanupService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;
                    // 1 октября, 00:00–01:00 — чистим
                    if (now.Month == 10 && now.Day == 1 && now.Hour < 2 && !_cleanedThisYear)
                    {
                        using var scope = _services.CreateScope();
                        var context = scope.ServiceProvider.GetRequiredService<Context>();

                        var toDelete = await context.Applications
                            .Where(a => a.CreatedAt.Year != now.Year || a.CreatedAt.Month != 9)
                            .ToListAsync(stoppingToken);

                        if (toDelete.Any())
                        {
                            context.Applications.RemoveRange(toDelete);
                            await context.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation("Удалено заявок: {Count}", toDelete.Count);
                        }
                        _cleanedThisYear = true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка очистки заявок");
                }

                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }
}