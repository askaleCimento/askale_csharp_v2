using AskalePortal.Data.ResponseModels;
using Microsoft.Reporting.NETCore;

namespace AskalePortal.BLL
{
    public sealed record ReportOutputFormat(
        string RenderExtension,
        string FileExtension,
        string MimeType);

    public static class ReportExportHelper
    {
        public static ReportOutputFormat Resolve(string? format)
        {
            return format?.Trim().ToLowerInvariant() switch
            {
                null or "" or "pdf" => new ReportOutputFormat(
                    "PDF",
                    ".pdf",
                    "application/pdf"),
                "excel" or "xlsx" or "excelopenxml" =>
                    new ReportOutputFormat(
                        "EXCELOPENXML",
                        ".xlsx",
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"),
                "word" or "docx" or "wordopenxml" =>
                    new ReportOutputFormat(
                        "WORDOPENXML",
                        ".docx",
                        "application/vnd.openxmlformats-officedocument.wordprocessingml.document"),
                _ => throw new ArgumentException(
                    "format pdf, excel/xlsx veya word/docx olmalıdır.",
                    nameof(format))
            };
        }

        public static ResponseByteArray Render(
            LocalReport report,
            string fileBaseName,
            string? format)
        {
            ReportOutputFormat output = Resolve(format);
            byte[] content = report.Render(output.RenderExtension);

            return CreateResponse(content, fileBaseName, output);
        }

        public static ResponseByteArray CreateResponse(
            byte[] content,
            string fileBaseName,
            string? format)
        {
            return CreateResponse(content, fileBaseName, Resolve(format));
        }

        private static ResponseByteArray CreateResponse(
            byte[] content,
            string fileBaseName,
            ReportOutputFormat output)
        {
            return new ResponseByteArray
            {
                file = content,
                fileName = fileBaseName + output.FileExtension,
                name = output.MimeType
            };
        }
    }
}
