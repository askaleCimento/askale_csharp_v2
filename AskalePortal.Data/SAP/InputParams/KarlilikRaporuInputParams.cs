using AskalePortal.Data.SAP.Models;
using SapNwRfc;

namespace AskalePortal.Data.SAP.InputParams
{
    public class KarlilikRaporuInputParams
    {
        [SapName("LV_DATE")]
        public SelectOption[]? LvDate { get; set; }

        [SapName("LV_COMPANY")]
        public SelectOption[]? LvCompany { get; set; }

        [SapName("LV_MATNR")]
        public SelectOption[]? LvMatnr { get; set; }

        [SapName("LV_KUNNR")]
        public SelectOption[]? LvKunnr { get; set; }

        [SapName("LV_VTWEG")]
        public SelectOption[]? LvVtweg { get; set; }

        [SapName("LV_PRODH")]
        public SelectOption[]? LvProdh { get; set; }
    }
}
