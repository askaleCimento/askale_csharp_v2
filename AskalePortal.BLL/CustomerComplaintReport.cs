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
        public sealed class CustomerComplaintReport
            : BaseBLL<AskalePortal.Data.Models.MusteriSikayetForm>
        {
            private const string ReportFileName =
                "MusteriSikayetRaporu.rdl";

            private const string ReportDataSetName =
                "CustomerComplaintDataSet";

            private readonly IWebHostEnvironment _env;

            public CustomerComplaintReport(
                IConfiguration configuration,
                IWebHostEnvironment env)
                : base(configuration, env)
            {
                _env = env;
            }

            public ResponseByteArray CreatePdf(
                int? companyId,
                int? categoryId,
                int? sikayetTuruId,
                string? musteriId,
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

                string? musteriKodu = string.IsNullOrWhiteSpace(musteriId)
                    ? null
                    : musteriId.Trim();

                IQueryable<AskalePortal.Data.Models.MusteriSikayetForm>
                    query = dal.dB.MusteriSikayetForm
                        .AsNoTracking()
                        .Include(item => item.company)
                        .Include(item => item.category)
                        .Include(item => item.sikayetTipi)
                        .Include(item => item.user)
                        .Where(item =>
                            (!companyId.HasValue ||
                                item.companyId == companyId.Value) &&
                            (!categoryId.HasValue ||
                                item.categoryId == categoryId.Value) &&
                            (!sikayetTuruId.HasValue ||
                                item.sikayetTipiId == sikayetTuruId.Value) &&
                            (musteriKodu == null ||
                                item.musteriKodu == musteriKodu) &&
                            (!baslangicTarihi.HasValue ||
                                item.createdDate >= baslangicTarihi.Value) &&
                            (!bitisTarihiExclusive.HasValue ||
                                item.createdDate <
                                    bitisTarihiExclusive.Value));

                List<AskalePortal.Data.Models.MusteriSikayetForm>
                    complaints = query
                        .OrderByDescending(item => item.createdDate)
                        .ThenByDescending(item => item.Id)
                        .ToList();

                DataTable reportData = CreateReportData(complaints);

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
                        $"MusteriSikayetRaporu_{DateTime.Now:yyyyMMddHHmmss}.pdf",
                    name = "application/pdf"
                };
            }

            private static DataTable CreateReportData(
                IEnumerable<AskalePortal.Data.Models.MusteriSikayetForm>
                    complaints)
            {
                DataTable table = new DataTable(ReportDataSetName);
                table.Columns.Add("Id", typeof(int));
                table.Columns.Add("FactoryCategory", typeof(string));
                table.Columns.Add("Customer", typeof(string));
                table.Columns.Add("ComplaintType", typeof(string));
                table.Columns.Add("Material", typeof(string));
                table.Columns.Add("Description", typeof(string));
                table.Columns.Add("Representative", typeof(string));
                table.Columns.Add("Contact", typeof(string));
                table.Columns.Add("CreatedBy", typeof(string));
                table.Columns.Add("CreatedDate", typeof(string));
                table.Columns.Add("StatusText", typeof(string));
                table.Columns.Add("IsActive", typeof(bool));

                foreach (
                    AskalePortal.Data.Models.MusteriSikayetForm complaint
                    in complaints)
                {
                    string factoryCategory = JoinLines(
                        complaint.company?.vtext,
                        complaint.category?.categoryName);

                    string customer = JoinLines(
                        complaint.musteriKodu,
                        complaint.musteriAdi);

                    string material = JoinLines(
                        complaint.malzemeTuru,
                        FormatAmount(complaint.malzemeMiktari));

                    string contact = JoinLines(
                        complaint.musteriTel,
                        complaint.musteriEmail);

                    table.Rows.Add(
                        complaint.Id,
                        factoryCategory,
                        customer,
                        complaint.sikayetTipi?.sikayetTipi ??
                            string.Empty,
                        material,
                        HtmlToPlainText(complaint.description),
                        complaint.musteriTemsilcisi ?? string.Empty,
                        contact,
                        complaint.user?.name ?? string.Empty,
                        complaint.createdDate.ToString("dd.MM.yyyy"),
                        complaint.enabled ? "Aktif" : "Pasif",
                        complaint.enabled);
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

                string[] formats =
                {
                    "yyyy-MM-dd",
                    "dd.MM.yyyy"
                };

                if (DateTime.TryParseExact(
                        value.Trim(),
                        formats,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime date))
                {
                    return date.Date;
                }

                throw new ArgumentException(
                    $"{parameterName} yyyy-MM-dd veya dd.MM.yyyy " +
                    "formatında olmalıdır.",
                    parameterName);
            }

            private static string FormatAmount(decimal? value)
            {
                return value.HasValue
                    ? value.Value.ToString(
                        "0.##",
                        CultureInfo.GetCultureInfo("tr-TR"))
                    : string.Empty;
            }

            private static string JoinLines(
                string? first,
                string? second)
            {
                return string.Join(
                    Environment.NewLine,
                    new[] { first, second }
                        .Where(value =>
                            !string.IsNullOrWhiteSpace(value))
                        .Select(value => value!.Trim()));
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
                    @"<\s*br\s*/?\s*>",
                    Environment.NewLine,
                    RegexOptions.IgnoreCase);

                text = Regex.Replace(
                    text,
                    @"<\s*/\s*(p|div|li|tr|h[1-6])\s*>",
                    Environment.NewLine,
                    RegexOptions.IgnoreCase);

                text = Regex.Replace(
                    text,
                    @"<\s*li(?:\s+[^>]*)?>",
                    "• ",
                    RegexOptions.IgnoreCase);

                text = Regex.Replace(text, @"<[^>]+>", string.Empty);
                text = WebUtility.HtmlDecode(text);
                text = text.Replace('\u00A0', ' ');

                text = Regex.Replace(
                    text,
                    @"[ \t]+",
                    " ");

                text = Regex.Replace(
                    text,
                    @"(?:\r?\n\s*){3,}",
                    Environment.NewLine + Environment.NewLine);

                return text.Trim();
            }
        }
    }
}
