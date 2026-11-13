using AskalePortal.Data.RequestParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.Data.RequestModel
{
    public class CustomerComplaintActionTypeListDtoParameter
    {
        public int? userId { get; set; }
        public string? actionType { get; set; }
    }
}
