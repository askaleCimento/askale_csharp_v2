using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AskalePortal.Data.RequestModel
{
    public class IsgUserListDto
    {
        public int? id { get; set; }
        public string? company { get; set; }
        public string? user { get; set; }
        public string? email { get; set; }
        public bool enabled { get; set; }
    }
}
