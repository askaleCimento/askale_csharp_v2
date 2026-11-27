using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.BLL
{
	
	public partial class BLLActions
	{
        public class AnnualLeaveType : BaseBLL<AskalePortal.Data.Models.AnnualLeaveType>
        {
            public AnnualLeaveType(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
            {
            }

            public async Task<Data.Models.AnnualLeaveType?> Add(
                Data.Models.AnnualLeaveType entity,
                int userId)
            {
                entity.createdDate = DateTime.Now;
                entity.createdUserId = userId;
                entity.enabled = true;
                return await base.Add(entity);
            }

            public async Task<Data.Models.AnnualLeaveType> Update(
                Data.Models.AnnualLeaveType entity,
                int userId)
            {
                entity.updatedDate = DateTime.Now;
                entity.updatedUserId = userId;
                entity.enabled = true;
                return await base.Update(entity);
            }
        }
    }

}
