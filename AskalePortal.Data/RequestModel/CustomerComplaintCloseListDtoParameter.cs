using AskalePortal.Data.RequestParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.Data.RequestModel
{
    public class CustomerComplaintCloseListDtoParameter
    {
        public int? directorId { get; set; }
        public int? companyId {get;set;}
        public int? userId { get; set; }
    }
}
