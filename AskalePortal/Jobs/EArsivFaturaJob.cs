using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using AskalePortal.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AskalePortal.API.Jobs;

public sealed class EArsivFaturaJobOptions
{
    public const string SectionName = "Jobs:EArsivFatura";

    public bool Enabled { get; set; }
    public int LookbackMonths { get; set; } = 2;
    public TimeSpan RunAt { get; set; } = TimeSpan.FromHours(5);
    public string ServiceBaseUrl { get; set; } =
        "https://earsivportal.efatura.gov.tr/earsiv-services";
    public List<EArsivFaturaAccountOptions> Accounts { get; set; } = new();
}

public sealed class EArsivFaturaAccountOptions
{
    public string Name { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public string UserId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Password2 { get; set; } = string.Empty;
    public string Parola { get; set; } = string.Empty;
}

public sealed class EArsivFaturaJob : BackgroundService
{
    public const string HttpClientName = "EArsivFaturaJob";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IOptions<EArsivFaturaJobOptions> _options;
    private readonly ILogger<EArsivFaturaJob> _logger;

    public EArsivFaturaJob(
        IServiceScopeFactory scopeFactory,
        IHttpClientFactory httpClientFactory,
        IOptions<EArsivFaturaJobOptions> options,
        ILogger<EArsivFaturaJob> logger)
    {
        _scopeFactory = scopeFactory;
        _httpClientFactory = httpClientFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Value.Enabled)
        {
            _logger.LogInformation("E-Arşiv fatura aktarma görevi devre dışı.");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            TimeSpan delay = DailyJobSchedule.DelayUntilNextRun(_options.Value.RunAt);
            await Task.Delay(delay, stoppingToken);

            try
            {
                await ExecuteOnce(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "E-Arşiv fatura aktarma görevi çalıştırılamadı.");
            }
        }
    }

    private async Task ExecuteOnce(CancellationToken stoppingToken)
    {
        EArsivFaturaJobOptions options = _options.Value;
        List<EArsivFaturaAccountOptions> accounts = options.Accounts
            .Where(IsConfiguredAccount)
            .ToList();

        if (accounts.Count == 0)
        {
            _logger.LogWarning(
                "E-Arşiv fatura görevi etkin fakat yapılandırılmış etkin hesap bulunamadı.");
            return;
        }

        DateTime endDate = DateTime.Today;
        DateTime startDate = endDate.AddMonths(-Math.Max(1, options.LookbackMonths));

        foreach (EArsivFaturaAccountOptions account in accounts)
        {
            stoppingToken.ThrowIfCancellationRequested();

            try
            {
                int addedCount = await ProcessAccount(
                    account,
                    startDate,
                    endDate,
                    options.ServiceBaseUrl,
                    stoppingToken);

                _logger.LogInformation(
                    "{AccountName} E-Arşiv hesabından {AddedCount} yeni fatura aktarıldı.",
                    account.Name,
                    addedCount);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "{AccountName} E-Arşiv hesabı işlenemedi.",
                    account.Name);
            }
        }
    }

    private async Task<int> ProcessAccount(
        EArsivFaturaAccountOptions account,
        DateTime startDate,
        DateTime endDate,
        string serviceBaseUrl,
        CancellationToken stoppingToken)
    {
        HttpClient httpClient = _httpClientFactory.CreateClient(HttpClientName);
        string? token = null;

        try
        {
            token = await Login(httpClient, serviceBaseUrl, account, stoppingToken);
            List<EArsivInvoiceDto> invoices = await GetInvoices(
                httpClient,
                serviceBaseUrl,
                token,
                startDate,
                endDate,
                stoppingToken);

            return await SaveNewInvoices(invoices, stoppingToken);
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(token))
            {
                try
                {
                    await Logout(httpClient, serviceBaseUrl, token, stoppingToken);
                }
                catch (Exception exception)
                {
                    _logger.LogWarning(
                        exception,
                        "{AccountName} E-Arşiv oturumu kapatılamadı.",
                        account.Name);
                }
            }
        }
    }

    private static async Task<string> Login(
        HttpClient httpClient,
        string serviceBaseUrl,
        EArsivFaturaAccountOptions account,
        CancellationToken stoppingToken)
    {
        string loginUrl = BuildUrl(
            serviceBaseUrl,
            "assos-login",
            new Dictionary<string, string?>
            {
                ["assoscmd"] = "anologin",
                ["rtype"] = "json",
                ["userid"] = account.UserId,
                ["sifre"] = account.Password,
                ["sifre2"] = string.IsNullOrWhiteSpace(account.Password2)
                    ? account.Password
                    : account.Password2,
                ["parola"] = string.IsNullOrWhiteSpace(account.Parola)
                    ? account.Password
                    : account.Parola
            });

        using HttpRequestMessage request = CreatePostRequest(loginUrl);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));
        request.Headers.AcceptLanguage.ParseAdd("tr,en-US;q=0.9,en;q=0.8");
        request.Headers.CacheControl = new CacheControlHeaderValue { NoCache = true };
        request.Headers.Referrer = new Uri(
            "https://earsivportal.efatura.gov.tr/intragiris.html");

        using HttpResponseMessage response = await httpClient.SendAsync(request, stoppingToken);
        response.EnsureSuccessStatusCode();

        EArsivTokenDto? result = await JsonSerializer.DeserializeAsync<EArsivTokenDto>(
            await response.Content.ReadAsStreamAsync(stoppingToken),
            SerializerOptions,
            stoppingToken);

        return !string.IsNullOrWhiteSpace(result?.Token)
            ? result.Token
            : throw new InvalidOperationException("E-Arşiv servisi token döndürmedi.");
    }

    private static async Task<List<EArsivInvoiceDto>> GetInvoices(
        HttpClient httpClient,
        string serviceBaseUrl,
        string token,
        DateTime startDate,
        DateTime endDate,
        CancellationToken stoppingToken)
    {
        string parameter = JsonSerializer.Serialize(new
        {
            baslangic = startDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            bitis = endDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            hourlySearchInterval = "NONE"
        });

        string dispatchUrl = BuildUrl(
            serviceBaseUrl,
            "dispatch",
            new Dictionary<string, string?>
            {
                ["cmd"] = "EARSIV_PORTAL_ADIMA_KESILEN_BELGELERI_GETIR",
                ["pageName"] = "RG_ALICI_TASLAKLAR",
                ["token"] = token,
                ["callid"] = string.Empty,
                ["jp"] = parameter
            });

        using HttpRequestMessage request = CreatePostRequest(dispatchUrl);
        using HttpResponseMessage response = await httpClient.SendAsync(request, stoppingToken);
        response.EnsureSuccessStatusCode();

        EArsivInvoiceEnvelope? result =
            await JsonSerializer.DeserializeAsync<EArsivInvoiceEnvelope>(
                await response.Content.ReadAsStreamAsync(stoppingToken),
                SerializerOptions,
                stoppingToken);

        return result?.Data?
            .Where(invoice => !string.IsNullOrWhiteSpace(invoice.Ettn))
            .GroupBy(invoice => invoice.Ettn, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .ToList() ?? new List<EArsivInvoiceDto>();
    }

    private async Task<int> SaveNewInvoices(
        List<EArsivInvoiceDto> invoices,
        CancellationToken stoppingToken)
    {
        if (invoices.Count == 0)
        {
            return 0;
        }

        using IServiceScope scope = _scopeFactory.CreateScope();
        DBDataContext dbContext = scope.ServiceProvider.GetRequiredService<DBDataContext>();

        string[] invoiceIds = invoices
            .Select(invoice => invoice.Ettn!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        HashSet<string> existingIds = new(StringComparer.OrdinalIgnoreCase);
        foreach (string[] idBatch in invoiceIds.Chunk(1000))
        {
            List<string> batchExistingIds = await dbContext.EArsivFatura
                .AsNoTracking()
                .Where(invoice => idBatch.Contains(invoice.ettn))
                .Select(invoice => invoice.ettn)
                .ToListAsync(stoppingToken);

            existingIds.UnionWith(batchExistingIds);
        }

        DateTime pullTime = DateTime.Now;
        List<EArsivFatura> newInvoices = invoices
            .Where(invoice => !existingIds.Contains(invoice.Ettn!))
            .Select(invoice => MapInvoice(invoice, pullTime))
            .ToList();

        if (newInvoices.Count == 0)
        {
            return 0;
        }

        await dbContext.EArsivFatura.AddRangeAsync(newInvoices, stoppingToken);
        await dbContext.SaveChangesAsync(stoppingToken);
        return newInvoices.Count;
    }

    private static EArsivFatura MapInvoice(EArsivInvoiceDto invoice, DateTime pullTime)
    {
        bool enabled = invoice.Enabled ?? true;
        bool completed = invoice.Enabled.HasValue
            ? invoice.BittiMi ?? false
            : false;

        return new EArsivFatura
        {
            ettn = invoice.Ettn!,
            belgeNumarasi = invoice.BelgeNumarasi ?? string.Empty,
            saticiVknTckn = invoice.SaticiVknTckn ?? string.Empty,
            saticiUnvanAdSoyad = invoice.SaticiUnvanAdSoyad ?? string.Empty,
            belgeTarihi = ParseInvoiceDate(invoice.BelgeTarihi),
            belgeTuru = invoice.BelgeTuru ?? string.Empty,
            onayDurumu = invoice.OnayDurumu ?? string.Empty,
            companyId = invoice.CompanyId,
            userId = invoice.UserId,
            iptalItiraz = invoice.IptalItiraz,
            talepDurum = invoice.TalepDurum,
            bittiMi = completed,
            enabled = enabled,
            pullTime = pullTime
        };
    }

    private static DateTime? ParseInvoiceDate(string? value)
    {
        return DateTime.TryParseExact(
            value,
            "dd-MM-yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime parsed)
            ? parsed.Date
            : null;
    }

    private static async Task Logout(
        HttpClient httpClient,
        string serviceBaseUrl,
        string token,
        CancellationToken stoppingToken)
    {
        string logoutUrl = BuildUrl(
            serviceBaseUrl,
            "assos-login",
            new Dictionary<string, string?>
            {
                ["assoscmd"] = "logout",
                ["token"] = token
            });

        using HttpRequestMessage request = CreatePostRequest(logoutUrl);
        using HttpResponseMessage response = await httpClient.SendAsync(request, stoppingToken);
        response.EnsureSuccessStatusCode();
    }

    private static HttpRequestMessage CreatePostRequest(string url)
    {
        return new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new FormUrlEncodedContent(Array.Empty<KeyValuePair<string, string>>())
        };
    }

    private static string BuildUrl(
        string baseUrl,
        string path,
        IReadOnlyDictionary<string, string?> parameters)
    {
        string query = string.Join(
            "&",
            parameters.Select(parameter =>
                $"{Uri.EscapeDataString(parameter.Key)}=" +
                Uri.EscapeDataString(parameter.Value ?? string.Empty)));

        return $"{baseUrl.TrimEnd('/')}/{path}?{query}";
    }

    private static bool IsConfiguredAccount(EArsivFaturaAccountOptions account)
    {
        return account.Enabled &&
               !string.IsNullOrWhiteSpace(account.UserId) &&
               !string.IsNullOrWhiteSpace(account.Password);
    }

    private sealed class EArsivTokenDto
    {
        [JsonPropertyName("token")]
        public string? Token { get; init; }
    }

    private sealed class EArsivInvoiceEnvelope
    {
        [JsonPropertyName("data")]
        public EArsivInvoiceDto[]? Data { get; init; }
    }

    private sealed class EArsivInvoiceDto
    {
        [JsonPropertyName("ettn")]
        public string? Ettn { get; init; }

        [JsonPropertyName("belgeNumarasi")]
        public string? BelgeNumarasi { get; init; }

        [JsonPropertyName("saticiVknTckn")]
        public string? SaticiVknTckn { get; init; }

        [JsonPropertyName("saticiUnvanAdSoyad")]
        public string? SaticiUnvanAdSoyad { get; init; }

        [JsonPropertyName("belgeTarihi")]
        public string? BelgeTarihi { get; init; }

        [JsonPropertyName("belgeTuru")]
        public string? BelgeTuru { get; init; }

        [JsonPropertyName("onayDurumu")]
        public string? OnayDurumu { get; init; }

        [JsonPropertyName("companyId")]
        public int? CompanyId { get; init; }

        [JsonPropertyName("userId")]
        public int? UserId { get; init; }

        [JsonPropertyName("iptalItiraz")]
        public int? IptalItiraz { get; init; }

        [JsonPropertyName("talepDurum")]
        public int? TalepDurum { get; init; }

        [JsonPropertyName("bittiMi")]
        public bool? BittiMi { get; init; }

        [JsonPropertyName("enabled")]
        public bool? Enabled { get; init; }
    }
}
