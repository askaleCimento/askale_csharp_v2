using AskalePortal.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AskalePortal.API.Jobs;

public sealed class UserLogsDeletionJobOptions
{
    public const string SectionName = "Jobs:UserLogsDeletion";

    public bool Enabled { get; set; } = true;
    public int RetentionDays { get; set; } = 15;
    public int BatchSize { get; set; } = 2000;
    public TimeSpan RunAt { get; set; } = TimeSpan.FromHours(5);
}

public sealed class UserLogsDeletionJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<UserLogsDeletionJobOptions> _options;
    private readonly ILogger<UserLogsDeletionJob> _logger;

    public UserLogsDeletionJob(
        IServiceScopeFactory scopeFactory,
        IOptions<UserLogsDeletionJobOptions> options,
        ILogger<UserLogsDeletionJob> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Value.Enabled)
        {
            _logger.LogInformation("Kullanıcı giriş logu temizleme görevi devre dışı.");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            TimeSpan delay = DailyJobSchedule.DelayUntilNextRun(_options.Value.RunAt);
            await Task.Delay(delay, stoppingToken);

            try
            {
                int affectedRows = await DisableExpiredLogs(stoppingToken);
                _logger.LogInformation(
                    "{AffectedRows} adet süresi dolmuş kullanıcı giriş logu pasifleştirildi.",
                    affectedRows);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Kullanıcı giriş logu temizleme görevi çalıştırılamadı.");
            }
        }
    }

    private async Task<int> DisableExpiredLogs(CancellationToken stoppingToken)
    {
        UserLogsDeletionJobOptions options = _options.Value;
        int retentionDays = Math.Max(1, options.RetentionDays);
        int batchSize = Math.Clamp(options.BatchSize, 1, 2000);
        DateTime cutoffDate = DateTime.Now.AddDays(-retentionDays);
        int totalAffectedRows = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            DBDataContext dbContext = scope.ServiceProvider.GetRequiredService<DBDataContext>();

            List<int> ids = await dbContext.LoginLog
                .AsNoTracking()
                .Where(log => log.enabled && log.createdDate <= cutoffDate)
                .OrderBy(log => log.Id)
                .Select(log => log.Id)
                .Take(batchSize)
                .ToListAsync(stoppingToken);

            if (ids.Count == 0)
            {
                break;
            }

            int affectedRows = await dbContext.LoginLog
                .Where(log => ids.Contains(log.Id))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(log => log.enabled, false),
                    stoppingToken);

            totalAffectedRows += affectedRows;
        }

        return totalAffectedRows;
    }
}
