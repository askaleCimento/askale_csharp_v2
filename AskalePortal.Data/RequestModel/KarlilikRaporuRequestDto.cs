namespace AskalePortal.Data.RequestModel
{
    public class KarlilikRaporuRequestDto
    {
        public List<KarlilikRaporuSelectOptionDto>? lv_date { get; set; }
        public List<KarlilikRaporuSelectOptionDto>? lv_company { get; set; }
        public List<KarlilikRaporuSelectOptionDto>? lv_matnr { get; set; }
        public List<KarlilikRaporuSelectOptionDto>? lv_kunnr { get; set; }
        public List<KarlilikRaporuSelectOptionDto>? lv_vtweg { get; set; }
        public List<KarlilikRaporuSelectOptionDto>? lv_prodh { get; set; }
    }

    public class KarlilikRaporuSelectOptionDto
    {
        public string sign { get; set; } = string.Empty;
        public string option { get; set; } = string.Empty;
        public string low { get; set; } = string.Empty;
        public string? high { get; set; }
    }
}
