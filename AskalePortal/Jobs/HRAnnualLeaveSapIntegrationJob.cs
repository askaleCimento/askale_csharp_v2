using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AutoMapper;
using Microsoft.Extensions.Options;

namespace AskalePortal.API.Jobs;

public sealed class HRAnnualLeaveSapIntegrationJobOptions
{
    public const string SectionName = "Jobs:HRAnnualLeaveSapIntegration";

    public bool Enabled { get; set; } = true;
    public int IntervalSeconds { get; set; } = 60;
}

public sealed class HRAnnualLeaveSapIntegrationJob : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _env;
    private readonly IMapper _mapper;
    private readonly IOptions<HRAnnualLeaveSapIntegrationJobOptions> _options;
    private readonly ILogger<HRAnnualLeaveSapIntegrationJob> _logger;

    public HRAnnualLeaveSapIntegrationJob(
        IConfiguration configuration,
        IWebHostEnvironment env,
        IMapper mapper,
        IOptions<HRAnnualLeaveSapIntegrationJobOptions> options,
        ILogger<HRAnnualLeaveSapIntegrationJob> logger)
    {
        _configuration = configuration;
        _env = env;
        _mapper = mapper;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Value.Enabled)
        {
            _logger.LogInformation("Yıllık izin SAP entegrasyon görevi devre dışı.");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            DateTime startedAt = DateTime.UtcNow;
            try
            {
                await ProcessPendingRecords(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Yıllık izin SAP entegrasyon görevi çalıştırılamadı.");
            }

            TimeSpan interval = TimeSpan.FromSeconds(
                Math.Max(1, _options.Value.IntervalSeconds));
            TimeSpan remainingDelay = interval - (DateTime.UtcNow - startedAt);
            if (remainingDelay <= TimeSpan.Zero)
            {
                continue;
            }

            try
            {
                await Task.Delay(remainingDelay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
        }
    }

    private async Task ProcessPendingRecords(CancellationToken stoppingToken)
    {
        BLLActions.HRAnnualSapIntegration integrationBll =
            new BLLActions.HRAnnualSapIntegration(_configuration, _env);

        List<HRAnnualSapIntegration> pendingRecords = integrationBll.getNotGoSap();
        foreach (HRAnnualSapIntegration record in pendingRecords)
        {
            stoppingToken.ThrowIfCancellationRequested();

            string result;
            try
            {
                result = integrationBll.sentToSap(record.Id) ?? "ERROR";
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "{AnnualLeaveId} numaralı yıllık izin SAP'ye gönderilemedi.",
                    record.yillikIzinId);
                result = "ERROR";
            }

            record.sapControl = string.Equals(result, "OK", StringComparison.Ordinal);
            record.approval = true;
            record.updatedDate = DateTime.Now;
            record.updatedUserId = record.userId;
            await integrationBll.Update(record);

            if (!record.sapControl)
            {
                try
                {
                    await AddFailureEmail(record, result);
                }
                catch (Exception exception)
                {
                    _logger.LogError(
                        exception,
                        "{AnnualLeaveId} numaralı yıllık izin için SAP hata e-postası oluşturulamadı.",
                        record.yillikIzinId);
                }
            }
        }
    }

    private async Task AddFailureEmail(
        HRAnnualSapIntegration record,
        string result)
    {
        BLLActions.AdminUsers adminUsers =
            new BLLActions.AdminUsers(_configuration, _env, _mapper);
        AdminUser? user = adminUsers.GetByID(record.userId);
        if (user == null || string.IsNullOrWhiteSpace(user.email))
        {
            return;
        }

        EmailMessage emailMessage = new EmailMessage
        {
            mailTuru = 1,
            toAddress = user.email,
            subject = "Yıllık İzin SAP kaydı hk.",
            plannedDate = DateTime.Now,
            isSent = false,
            emailText =
                $"<h2>Sayın {user.name}</h2><br/>" +
                $"<h4>{record.yillikIzinId} Id'li yıllık izin SAP entegrasyonu " +
                "yapılamamıştır. Lütfen manuel giriniz.<br/><br/>" +
                $"<h3>Açıklaması</h3><br/>{result}</h4>",
            enabled = true
        };

        BLLActions.EmailMessages emailMessages =
            new BLLActions.EmailMessages(_configuration, _env);
        await emailMessages.Add(emailMessage, record.userId);
    }
}
