using AskalePortal.Data.ResponseModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Reporting.NETCore;
using System.Data;
using System.Net;
using System.Text.RegularExpressions;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public sealed class IcYazismalarReport
            : BaseBLL<AskalePortal.Data.Models.IcYazismalarTable>
        {
            private const string ReportFileName = "DahiliYazisma.rdl";
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;

            public IcYazismalarReport(
                IConfiguration configuration,
                IWebHostEnvironment env)
                : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
            }

            public ResponseByteArray CreatePdf(int icYazismaId)
            {
                AskalePortal.Data.Models.IcYazismalarTable? correspondence =
                    dal.dB.IcYazismalarTable
                        .AsNoTracking()
                        .SingleOrDefault(item => item.Id == icYazismaId && item.enabled);

                if (correspondence == null)
                {
                    throw new KeyNotFoundException(
                        $"{icYazismaId} numaralı iç yazışma bulunamadı.");
                }

                string channelName = correspondence.kanalId.HasValue
                    ? dal.dB.IcYazismaHierarchyTable
                        .AsNoTracking()
                        .Where(item => item.Id == correspondence.kanalId.Value && item.enabled)
                        .Select(item => item.bolumAdi)
                        .FirstOrDefault() ?? string.Empty
                    : string.Empty;

                using LocalReport localReport = new LocalReport
                {
                    ReportPath = ResolveReportPath()
                };

                localReport.DataSources.Add(new ReportDataSource(
                    "ApprovalDataSet",
                    CreateApprovalDataTable(correspondence)));

                localReport.SetParameters(new[]
                {
                    new ReportParameter("ReportParameter1", correspondence.servisi ?? string.Empty),
                    new ReportParameter("ReportParameter2", correspondence.konu ?? string.Empty),
                    new ReportParameter(
                        "ReportParameter3",
                        (correspondence.tarih ?? correspondence.createdDate ?? DateTime.Now)
                            .ToString("dd.MM.yyyy")),
                    new ReportParameter("ReportParameter4", correspondence.Id.ToString()),
                    new ReportParameter("ReportParameter5", channelName),
                    new ReportParameter("ReportParameter6", HtmlToPlainText(correspondence.icerik))
                });

                byte[] pdf = localReport.Render("PDF");
                return new ResponseByteArray
                {
                    file = pdf,
                    fileName = "rapor",
                    name = "rapor"
                };
            }

            private DataTable CreateApprovalDataTable(
                AskalePortal.Data.Models.IcYazismalarTable correspondence)
            {
                DataTable table = new DataTable("ApprovalDataSet");
                table.Columns.Add("Photo", typeof(byte[]));
                table.Columns.Add("PhotoMimeType", typeof(string));
                table.Columns.Add("UserName", typeof(string));
                table.Columns.Add("StatusText", typeof(string));
                table.Columns.Add("StatusColor", typeof(string));

                List<int> userIds = new List<int>();
                AddUser(userIds, correspondence.onaylayici1);
                AddUser(userIds, correspondence.onaylayici2);
                AddUser(userIds, correspondence.onaylayici3);
                AddUser(userIds, correspondence.onaylayici4);

                int? channelUserId = correspondence.kanalId.HasValue
                    ? dal.dB.IcYazismaHierarchyTable
                        .AsNoTracking()
                        .Where(item => item.Id == correspondence.kanalId.Value && item.enabled)
                        .Select(item => item.userId)
                        .FirstOrDefault()
                    : null;
                AddUser(userIds, channelUserId);

                if (userIds.Count == 0)
                {
                    return table;
                }

                int[] distinctUserIds = userIds.Distinct().ToArray();
                Dictionary<int, AskalePortal.Data.Models.AdminUser> users = dal.dB.AdminUser
                    .AsNoTracking()
                    .Where(item => distinctUserIds.Contains(item.Id))
                    .ToDictionary(item => item.Id);

                List<AskalePortal.Data.Models.IcYazismalarDetayTable> details =
                    dal.dB.IcYazismalarDetayTable
                        .AsNoTracking()
                        .Where(item =>
                            item.enabled &&
                            item.icYazismaId == correspondence.Id &&
                            item.userId.HasValue &&
                            distinctUserIds.Contains(item.userId.Value))
                        .OrderByDescending(item => item.createdDate)
                        .ToList();

                foreach (int userId in userIds)
                {
                    if (!users.TryGetValue(userId, out AskalePortal.Data.Models.AdminUser? user))
                    {
                        continue;
                    }

                    AskalePortal.Data.Models.IcYazismalarDetayTable? detail =
                        details.FirstOrDefault(item => item.userId == userId && !item.sonOnayMi);
                    (string statusText, string statusColor) = GetApprovalStatus(detail);
                    (byte[]? photo, string mimeType) = ReadUserPhoto(user.imageUrl);

                    DataRow row = table.NewRow();
                    row["Photo"] = photo == null ? DBNull.Value : photo;
                    row["PhotoMimeType"] = mimeType;
                    row["UserName"] = user.name ?? string.Empty;
                    row["StatusText"] = statusText;
                    row["StatusColor"] = statusColor;
                    table.Rows.Add(row);
                }

                return table;
            }

            private static void AddUser(ICollection<int> users, int? userId)
            {
                if (userId.HasValue && userId.Value > 0)
                {
                    users.Add(userId.Value);
                }
            }

            private static (string StatusText, string StatusColor) GetApprovalStatus(
                AskalePortal.Data.Models.IcYazismalarDetayTable? detail)
            {
                if (detail == null)
                {
                    return (string.Empty, "#FCF8E3");
                }

                if (!detail.approved.HasValue)
                {
                    return ("ONAYI BEKLENİYOR...", "#D9EDF7");
                }

                string date = detail.replyDate?.ToString("dd.MM.yyyy HH:mm") ?? string.Empty;
                return detail.approved.Value
                    ? ($"Onaylama Tarihi: {date}", "#DFF0D8")
                    : ($"Reddetme Tarihi: {date}", "#F2DEDE");
            }

            private (byte[]? Photo, string MimeType) ReadUserPhoto(string? fileName)
            {
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    return (null, "image/png");
                }

                string basePath = _env.IsDevelopment()
                    ? _configuration["FilePath:local"] ?? string.Empty
                    : _env.IsProduction()
                        ? _configuration["FilePath:server"] ?? string.Empty
                        : _configuration["FilePath:test"] ?? string.Empty;
                string fullPath = Path.Combine(
                    basePath,
                    "adminusers",
                    "images",
                    Path.GetFileName(fileName));

                if (!File.Exists(fullPath))
                {
                    return (null, "image/png");
                }

                string mimeType = Path.GetExtension(fullPath).ToLowerInvariant() switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".gif" => "image/gif",
                    ".bmp" => "image/bmp",
                    _ => "image/png"
                };

                try
                {
                    return (File.ReadAllBytes(fullPath), mimeType);
                }
                catch (IOException)
                {
                    return (null, mimeType);
                }
                catch (UnauthorizedAccessException)
                {
                    return (null, mimeType);
                }
            }

            private string ResolveReportPath()
            {
                string[] candidates =
                {
                    Path.Combine(_env.ContentRootPath, "Raporlar", "DahiliYazisma", ReportFileName),
                    Path.Combine(_env.ContentRootPath, "AskalePortal.BLL", "Raporlar", "DahiliYazisma", ReportFileName),
                    Path.GetFullPath(Path.Combine(_env.ContentRootPath, "..", "AskalePortal.BLL", "Raporlar", "DahiliYazisma", ReportFileName)),
                    Path.Combine(AppContext.BaseDirectory, "Raporlar", "DahiliYazisma", ReportFileName),
                    Path.Combine(AppContext.BaseDirectory, "AskalePortal.BLL", "Raporlar", "DahiliYazisma", ReportFileName)
                };

                return candidates.FirstOrDefault(File.Exists)
                    ?? throw new FileNotFoundException(
                        $"{ReportFileName} rapor dosyası bulunamadı. " +
                        $"Kontrol edilen yollar: {string.Join("; ", candidates)}");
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
                    RegexOptions.IgnoreCase | RegexOptions.Singleline);
                text = Regex.Replace(text, @"<br\s*/?>", Environment.NewLine, RegexOptions.IgnoreCase);
                text = Regex.Replace(
                    text,
                    @"</(p|div|li|tr|h[1-6])\s*>",
                    Environment.NewLine,
                    RegexOptions.IgnoreCase);
                text = Regex.Replace(text, @"<[^>]+>", string.Empty);
                return WebUtility.HtmlDecode(text).Trim();
            }
        }
    }
}
