using AskalePortal.Data.RequestParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.Data.RequestModel
{
    public class CustomerComplaintTypeListDtoParameter
    {
        public int? userId { get; set; }
        public int? categoryId  {get;set;}
        public string? typeName { get; set; }
    }
}
