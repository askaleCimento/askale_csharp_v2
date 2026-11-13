using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.Data.RequestModel
{
    public class ISGUserListDtoParameter
    {
        public int? companyId { get; set; }
        public int? userId { get; set; }
        public string? email { get; set; }
    }
}
