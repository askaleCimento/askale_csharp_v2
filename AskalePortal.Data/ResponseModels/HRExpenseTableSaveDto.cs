using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Globalization;

namespace AskalePortal.Data.ResponseModels
{
    public class HRExpenseTableSaveDto
    {
        public int? id { get; set; }
        public bool? enabled { get; set; }
        public int? createdUserId { get; set; }
        [JsonConverter(typeof(HRExpenseNullableDateConverter))]
        public DateTime? createdDate { get; set; }
        public int? updatedUserId { get; set; }
        [JsonConverter(typeof(HRExpenseNullableDateConverter))]
        public DateTime? updateDate { get; set; }
        public int? tripId { get; set; }
        public int? islemTuruId { get; set; }
        public int? expenseTypeId { get; set; }
        public int? currentUserId { get; set; }
        public int? currentStateId { get; set; }
        public string? plaka { get; set; }
        public int? aracTuruId { get; set; }
        public decimal? amount { get; set; }
        public decimal? totalLimitAmount { get; set; }
        public decimal? approvedAmount { get; set; }
        public int? kalinanGunSayisi { get; set; }
        public int? otoparkGunSayisi { get; set; }
        public string? kdvOrani { get; set; }
        public decimal? kdvDegeri { get; set; }
        [JsonConverter(typeof(HRExpenseNullableDateConverter))]
        public DateTime? spendingTime { get; set; }
        public string? expenseDescription { get; set; }
        public string? fileNames { get; set; }
        public bool? approval { get; set; }
        public bool? lastApproved { get; set; }
        public int? onaySirasi { get; set; }
        public bool? gunlukMu { get; set; }
        public string? hrNot { get; set; }
    }

    public sealed class HRExpenseNullableDateConverter : JsonConverter<DateTime?>
    {
        private static readonly string[] AcceptedFormats =
        {
            "dd.MM.yyyy",
            "dd.MM.yyyy HH:mm",
            "dd.MM.yyyy HH:mm:ss",
            "yyyy-MM-dd",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss.FFFFFFFK"
        };

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            string? value = reader.GetString();
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (DateTime.TryParseExact(value, AcceptedFormats, CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces, out DateTime parsed) ||
                DateTime.TryParse(value, CultureInfo.GetCultureInfo("tr-TR"),
                    DateTimeStyles.AllowWhiteSpaces, out parsed))
            {
                return parsed;
            }

            throw new JsonException($"'{value}' geçerli bir tarih değil.");
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (!value.HasValue)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStringValue(value.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
        }
    }
}
