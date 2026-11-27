using AskalePortal.Data.SAP.Models;
using SapNwRfc;

namespace AskalePortal.Data.SAP.OutputParams
{
    public class KarlilikRaporuSapOutput
    {
        [SapName("OUTPUT")]
        public KarlilikRaporuSapRow[]? Rows { get; set; }
    }
}
