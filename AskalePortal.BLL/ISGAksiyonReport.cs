using AskalePortal.Data.ResponseModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Reporting.NETCore;
using System.Data;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public sealed class ISGAksiyonReport
            : BaseBLL<AskalePortal.Data.Models.ISGAksiyonTable>
        {
            private const string ReportFileName = "IsTakipReport.rdl";
            private const string ReportDataSetName = "DataSet1";
            private readonly IWebHostEnvironment _env;

            public ISGAksiyonReport(
                IConfiguration configuration,
                IWebHostEnvironment env)
                : base(configuration, env)
            {
                _env = env;
            }

            public ResponseByteArray CreatePdf(
                int? idParam,
                int? companyParam,
                int? uygunsuzlukKaynagiParam,
                int? birimParam,
                bool? bittimiParam,
                string? baslangicTarihiParam,
                string? bitisTarihiParam)
            {
                DateTime? baslangicTarihi = ParseDate(
                    baslangicTarihiParam,
                    nameof(baslangicTarihiParam));

                DateTime? bitisTarihi = ParseDate(
                    bitisTarihiParam,
                    nameof(bitisTarihiParam));

                DateTime? bitisTarihiExclusive =
                    bitisTarihi?.Date.AddDays(1);

                IQueryable<AskalePortal.Data.Models.ISGAksiyonTable> query =
                    dal.Get(item => item.enabled)
                        .AsNoTracking()
                        .Include(item => item.company)
                        .Include(item => item.uygunsuzlukBulunanUnite)
                        .Include(item => item.uygunsuzlukKaynagi)
                        .Include(item => item.bidirimdeBulunanNavigation)
                        .Include(item => item.ISGAksiyonTakipTable)
                        .Where(item =>
                            (!idParam.HasValue ||
                                item.Id == idParam.Value) &&
                            (!companyParam.HasValue ||
                                item.companyId == companyParam.Value) &&
                            (!uygunsuzlukKaynagiParam.HasValue ||
                                item.uygunsuzlukKaynagiId ==
                                    uygunsuzlukKaynagiParam.Value) &&
                            (!birimParam.HasValue ||
                                item.uygunsuzlukBulunanUniteId ==
                                    birimParam.Value) &&
                            (!bittimiParam.HasValue ||
                                item.bittiMi == bittimiParam.Value) &&
                            (!baslangicTarihi.HasValue ||
                                item.uygunsuzlukTarihi >=
                                    baslangicTarihi.Value) &&
                            (!bitisTarihiExclusive.HasValue ||
                                item.uygunsuzlukTarihi <
                                    bitisTarihiExclusive.Value));

                List<AskalePortal.Data.Models.ISGAksiyonTable> aksiyonlar =
                    query
                        .OrderByDescending(item => item.Id)
                        .ToList();

                DataTable reportData = CreateReportData(aksiyonlar);

                using LocalReport localReport = new LocalReport
                {
                    ReportPath = ResolveReportPath()
                };

                localReport.DataSources.Add(new ReportDataSource(
                    ReportDataSetName,
                    reportData));

                byte[] pdf = localReport.Render("PDF");

                return new ResponseByteArray
                {
                    file = pdf,
                    fileName =
                        $"ISGAksiyonRaporu_{DateTime.Now:yyyyMMddHHmmss}.pdf",
                    name = "application/pdf"
                };
            }

            private static DataTable CreateReportData(
                IEnumerable<AskalePortal.Data.Models.ISGAksiyonTable> aksiyonlar)
            {
                DataTable table = new DataTable(ReportDataSetName);
                table.Columns.Add("Id", typeof(int));
                table.Columns.Add("ReporterName", typeof(string));
                table.Columns.Add("CompanyName", typeof(string));
                table.Columns.Add("SourceName", typeof(string));
                table.Columns.Add("ActionDate", typeof(string));
                table.Columns.Add("UnitName", typeof(string));
                table.Columns.Add("Description", typeof(string));
                table.Columns.Add("Suggestion", typeof(string));
                table.Columns.Add("IsCompleted", typeof(bool));
                table.Columns.Add("status", typeof(string));
                table.Columns.Add("StatusText", typeof(string));
                table.Columns.Add("RiskValue", typeof(double));
                table.Columns.Add("RiskText", typeof(string));

                foreach (
                    AskalePortal.Data.Models.ISGAksiyonTable aksiyon
                    in aksiyonlar)
                {
                    string status = aksiyon.bittiMi
                        ? "COMPLETED"
                        : "CONTINUING";

                    List<double> activeRisks = aksiyon
                        .ISGAksiyonTakipTable
                        .Where(takip => takip.enabled)
                        .Select(takip => takip.oncekiRisk)
                        .ToList();

                    double riskValue = activeRisks.Count > 0
                        ? activeRisks.Max()
                        : -1d;

                    string riskText = riskValue >= 0
                        ? riskValue.ToString(
                            "0.##",
                            CultureInfo.InvariantCulture)
                        : "-";

                    table.Rows.Add(
                        aksiyon.Id,
                        aksiyon.bidirimdeBulunanNavigation?.name ??
                            string.Empty,
                        aksiyon.company?.vtext ?? string.Empty,
                        aksiyon.uygunsuzlukKaynagi
                            ?.uygunsuzlukKaynagi ?? string.Empty,
                        FormatDate(aksiyon.uygunsuzlukTarihi),
                        aksiyon.uygunsuzlukBulunanUnite?.section ??
                            string.Empty,
                        HtmlToPlainText(aksiyon.uygunsuzlukAciklama),
                        HtmlToPlainText(aksiyon.uygunsuzlukOneri),
                        aksiyon.bittiMi,
                        status,
                        aksiyon.bittiMi
                            ? "Bitti"
                            : "Devam Ediyor",
                        riskValue,
                        riskText);
                }

                return table;
            }

            private static DateTime? ParseDate(
                string? value,
                string parameterName)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return null;
                }

                if (DateTime.TryParseExact(
                        value,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime date))
                {
                    return date.Date;
                }

                throw new ArgumentException(
                    $"{parameterName} yyyy-MM-dd formatında olmalıdır.",
                    parameterName);
            }

            private static string FormatDate(DateTime? value)
            {
                return value.HasValue
                    ? value.Value.ToString("dd.MM.yyyy")
                    : string.Empty;
            }

            private string ResolveReportPath()
            {
                string[] candidates =
                {
                    Path.Combine(
                        _env.ContentRootPath,
                        "Raporlar",
                        ReportFileName),
                    Path.Combine(
                        _env.ContentRootPath,
                        "AskalePortal.BLL",
                        "Raporlar",
                        ReportFileName),
                    Path.GetFullPath(Path.Combine(
                        _env.ContentRootPath,
                        "..",
                        "AskalePortal.BLL",
                        "Raporlar",
                        ReportFileName)),
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "Raporlar",
                        ReportFileName),
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "AskalePortal.BLL",
                        "Raporlar",
                        ReportFileName)
                };

                string? reportPath =
                    candidates.FirstOrDefault(File.Exists);

                if (reportPath == null)
                {
                    throw new FileNotFoundException(
                        $"{ReportFileName} rapor dosyası bulunamadı. " +
                        $"Kontrol edilen yollar: " +
                        $"{string.Join("; ", candidates)}");
                }

                return reportPath;
            }

            private static string HtmlToPlainText(string? html)
            {
                if (string.IsNullOrWhiteSpace(html))
                {
                    return string.Empty;
                }

                string text = Regex.Replace(
                    html,
                    @"<(script|style)\b[^>]*>.*?</\1>",
                    string.Empty,
                    RegexOptions.IgnoreCase |
                    RegexOptions.Singleline);

                text = Regex.Replace(
                    text,
                    @"<br\s*/?>",
                    Environment.NewLine,
                    RegexOptions.IgnoreCase);

                text = Regex.Replace(
                    text,
                    @"</(p|div|li|tr|h[1-6])\s*>",
                    Environment.NewLine,
                    RegexOptions.IgnoreCase);

                text = Regex.Replace(
                    text,
                    @"<[^>]+>",
                    string.Empty);

                return WebUtility.HtmlDecode(text).Trim();
            }
        }
    }
}
