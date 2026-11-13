using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AskalePortal.Data.RequestModel
{
    public class CustomerComplaintCloseDto
    {
        public int? id{get;set;}
        public string? kapatmaAdi{get;set;}
        public string? companyName{get;set;}
        public string? directorName{get;set;}
        public DateTime? olusturmaTarihi{get;set;}
        public bool? enabled{get;set;}
        public string? olusturanKisi{get;set;}
    }
}
