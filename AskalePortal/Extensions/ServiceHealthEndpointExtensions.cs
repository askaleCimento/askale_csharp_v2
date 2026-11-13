using System.Net;
using System.Reflection;
using System.Text;
using AskalePortal.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace AskalePortal.API.Extensions;

public static class ServiceHealthEndpointExtensions
{
    private const string ServiceName = "AskalePortal.API";

    public static IEndpointRouteBuilder MapServiceHealthEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", () => Results.Redirect("/api/status"))
            .AllowAnonymous();

        endpoints.MapGet("/api/health", GetHealthAsync)
            .AllowAnonymous();

        endpoints.MapGet("/api/status", GetStatusPageAsync)
            .AllowAnonymous();

        return endpoints;
    }

    private static async Task<IResult> GetHealthAsync(
        HttpContext httpContext,
        DBDataContext dbContext,
        IWebHostEnvironment environment,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var report = await CreateReportAsync(
            httpContext,
            dbContext,
            environment,
            loggerFactory,
            cancellationToken);

        var browserRequestedHtml =
            !string.Equals(
                httpContext.Request.Query["format"],
                "json",
                StringComparison.OrdinalIgnoreCase) &&
            httpContext.Request.Headers.Accept.Any(value =>
                value?.Contains("text/html", StringComparison.OrdinalIgnoreCase) == true);

        return browserRequestedHtml
            ? CreateHtmlResult(report)
            : CreateJsonResult(report);
    }

    private static async Task<IResult> GetStatusPageAsync(
        HttpContext httpContext,
        DBDataContext dbContext,
        IWebHostEnvironment environment,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var report = await CreateReportAsync(
            httpContext,
            dbContext,
            environment,
            loggerFactory,
            cancellationToken);

        return CreateHtmlResult(report);
    }

    private static async Task<ServiceHealthReport> CreateReportAsync(
        HttpContext httpContext,
        DBDataContext dbContext,
        IWebHostEnvironment environment,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var databaseHealthy = false;
        string databaseMessage;
        string? databaseErrorCode = null;

        try
        {
            databaseHealthy = await dbContext.Database.CanConnectAsync(
                cancellationToken);

            if (databaseHealthy)
            {
                databaseMessage = "Veritabanı bağlantısı başarılı.";
            }
            else
            {
                databaseMessage = "Veritabanına bağlantı kurulamadı.";
                databaseErrorCode = "DATABASE_UNAVAILABLE";
            }
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            databaseMessage =
                "Veritabanı kontrolü sırasında beklenmeyen bir hata oluştu.";
            databaseErrorCode = "DATABASE_CHECK_FAILED";

            loggerFactory
                .CreateLogger("ServiceHealth")
                .LogError(
                    exception,
                    "Database health check failed. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);
        }

        var status = databaseHealthy ? "healthy" : "unhealthy";
        var message = databaseHealthy
            ? "API çalışıyor ve veritabanı bağlantısı başarılı."
            : "API çalışıyor ancak veritabanı bağlantısında sorun var.";

        return new ServiceHealthReport(
            Status: status,
            Message: message,
            Service: ServiceName,
            Environment: environment.EnvironmentName,
            Version: Assembly.GetExecutingAssembly().GetName().Version?.ToString()
                ?? "bilinmiyor",
            Utc: DateTimeOffset.UtcNow,
            TraceId: httpContext.TraceIdentifier,
            Checks: new Dictionary<string, ServiceHealthCheckResult>
            {
                ["api"] = new(
                    Status: "healthy",
                    Message: "API çalışıyor ve istek kabul ediyor.",
                    ErrorCode: null),
                ["database"] = new(
                    Status: databaseHealthy ? "healthy" : "unhealthy",
                    Message: databaseMessage,
                    ErrorCode: databaseErrorCode)
            });
    }

    private static IResult CreateJsonResult(ServiceHealthReport report) =>
        Results.Json(
            report,
            statusCode: report.IsHealthy
                ? StatusCodes.Status200OK
                : StatusCodes.Status503ServiceUnavailable);

    private static IResult CreateHtmlResult(ServiceHealthReport report)
    {
        var statusCode = report.IsHealthy
            ? StatusCodes.Status200OK
            : StatusCodes.Status503ServiceUnavailable;

        return Results.Content(
            RenderStatusPage(report),
            "text/html; charset=utf-8",
            Encoding.UTF8,
            statusCode);
    }

    private static string RenderStatusPage(ServiceHealthReport report)
    {
        static string Encode(string? value) =>
            WebUtility.HtmlEncode(value ?? string.Empty);

        static string CheckCard(
            string title,
            ServiceHealthCheckResult check)
        {
            var healthy = check.Status == "healthy";
            var icon = healthy ? "✓" : "!";
            var cssClass = healthy ? "healthy" : "unhealthy";
            var errorCode = string.IsNullOrWhiteSpace(check.ErrorCode)
                ? string.Empty
                : $"<div class=\"error-code\">Hata kodu: {Encode(check.ErrorCode)}</div>";

            return $$"""
                <section class="check-card {{cssClass}}">
                    <div class="check-icon" aria-hidden="true">{{icon}}</div>
                    <div>
                        <h2>{{Encode(title)}}</h2>
                        <p>{{Encode(check.Message)}}</p>
                        {{errorCode}}
                    </div>
                </section>
                """;
        }

        var healthy = report.IsHealthy;
        var pageClass = healthy ? "healthy" : "unhealthy";
        var pageTitle = healthy ? "Sistem çalışıyor" : "Sistemde sorun var";
        var apiCheck = report.Checks["api"];
        var databaseCheck = report.Checks["database"];

        return $$"""
            <!doctype html>
            <html lang="tr">
            <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <meta http-equiv="refresh" content="30">
                <title>{{Encode(report.Service)}} - Sistem Durumu</title>
                <style>
                    :root { color-scheme: light; font-family: Inter, "Segoe UI", Arial, sans-serif; }
                    * { box-sizing: border-box; }
                    body { margin: 0; min-height: 100vh; background: #f4f6f8; color: #20242a; }
                    main { width: min(760px, calc(100% - 32px)); margin: 48px auto; }
                    .summary { padding: 32px; border-radius: 18px; color: white; box-shadow: 0 14px 36px rgba(31, 41, 55, .14); }
                    .summary.healthy { background: linear-gradient(135deg, #137a43, #1ea866); }
                    .summary.unhealthy { background: linear-gradient(135deg, #a61b1b, #df3434); }
                    .eyebrow { margin: 0 0 8px; opacity: .82; font-size: 14px; font-weight: 700; letter-spacing: .08em; text-transform: uppercase; }
                    h1 { margin: 0 0 10px; font-size: clamp(30px, 6vw, 48px); }
                    .summary-message { margin: 0; font-size: 17px; line-height: 1.55; }
                    .checks { display: grid; gap: 14px; margin-top: 20px; }
                    .check-card { display: flex; gap: 16px; padding: 20px; background: white; border: 1px solid #e4e8ed; border-radius: 14px; box-shadow: 0 7px 20px rgba(31, 41, 55, .06); }
                    .check-card.healthy { border-left: 5px solid #1b9a59; }
                    .check-card.unhealthy { border-left: 5px solid #d92d20; }
                    .check-icon { display: grid; place-items: center; flex: 0 0 34px; height: 34px; border-radius: 50%; color: white; font-weight: 900; }
                    .healthy .check-icon { background: #1b9a59; }
                    .unhealthy .check-icon { background: #d92d20; }
                    h2 { margin: 2px 0 6px; font-size: 18px; }
                    .check-card p { margin: 0; color: #59616c; line-height: 1.45; }
                    .error-code { margin-top: 8px; color: #a61b1b; font-family: Consolas, monospace; font-size: 13px; }
                    .details { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 10px 24px; margin-top: 20px; padding: 20px; background: white; border-radius: 14px; border: 1px solid #e4e8ed; }
                    .detail-label { color: #707985; font-size: 12px; text-transform: uppercase; letter-spacing: .05em; }
                    .detail-value { margin-top: 4px; font-weight: 650; overflow-wrap: anywhere; }
                    footer { margin: 18px 4px; color: #707985; font-size: 13px; text-align: center; }
                    footer a { color: #3b65a7; }
                    @media (max-width: 560px) { main { margin: 20px auto; } .summary { padding: 24px; } .details { grid-template-columns: 1fr; } }
                </style>
            </head>
            <body>
                <main>
                    <header class="summary {{pageClass}}">
                        <p class="eyebrow">{{Encode(report.Service)}}</p>
                        <h1>{{pageTitle}}</h1>
                        <p class="summary-message">{{Encode(report.Message)}}</p>
                    </header>

                    <div class="checks">
                        {{CheckCard("API", apiCheck)}}
                        {{CheckCard("Veritabanı", databaseCheck)}}
                    </div>

                    <section class="details" aria-label="Servis bilgileri">
                        <div><div class="detail-label">Ortam</div><div class="detail-value">{{Encode(report.Environment)}}</div></div>
                        <div><div class="detail-label">Sürüm</div><div class="detail-value">{{Encode(report.Version)}}</div></div>
                        <div><div class="detail-label">UTC zamanı</div><div class="detail-value">{{report.Utc:yyyy-MM-dd HH:mm:ss 'UTC'}}</div></div>
                        <div><div class="detail-label">İzleme kodu</div><div class="detail-value">{{Encode(report.TraceId)}}</div></div>
                    </section>

                    <footer>
                        Sayfa 30 saniyede bir yenilenir ·
                        <a href="/api/health?format=json">JSON çıktısını göster</a>
                    </footer>
                </main>
            </body>
            </html>
            """;
    }

    private sealed record ServiceHealthReport(
        string Status,
        string Message,
        string Service,
        string Environment,
        string Version,
        DateTimeOffset Utc,
        string TraceId,
        IReadOnlyDictionary<string, ServiceHealthCheckResult> Checks)
    {
        internal bool IsHealthy => Status == "healthy";
    }

    private sealed record ServiceHealthCheckResult(
        string Status,
        string Message,
        string? ErrorCode);
}
