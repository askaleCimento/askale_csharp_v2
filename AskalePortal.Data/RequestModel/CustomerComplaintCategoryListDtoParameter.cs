using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.Data.RequestModel
{
    public class CustomerComplaintCategoryListDtoParameter
    {
        public int? userId { get; set; }
        public string? categoryName { get; set; }
    }
}
