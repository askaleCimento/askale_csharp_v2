using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AskalePortal.BLL
{


    public partial class BLLActions
    {
        public class IcYazismalarDetayTable : BaseBLL<AskalePortal.Data.Models.IcYazismalarDetayTable>
        {
            public IcYazismalarDetayTable(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
            {

            }

            public async Task<Data.Models.IcYazismalarDetayTable?> Add(
                Data.Models.IcYazismalarDetayTable entity,
                int userId)
            {
                entity.createdDate = DateTime.Now;
                entity.createdUserId = userId;
                entity.enabled = true;
                return await base.Add(entity);
            }

            public async Task<Data.Models.IcYazismalarDetayTable> Update(
                Data.Models.IcYazismalarDetayTable entity,
                int userId)
            {
                entity.updatedDate = DateTime.Now;
                entity.updatedUserId = userId;
                return await base.Update(entity);
            }

            internal int approvalCount(int userId)
            {
                var count = (
    from a in dal.dB.IcYazismalarDetayTable
    join b in dal.dB.IcYazismalarTable
        on a.icYazismaId equals b.Id
    where
        a.approved == null &&
        a.userId == userId &&
        a.enabled == true &&
        b.onaylandiMi == false &&
        b.bittiMi == false &&
        b.enabled == true
    select a
)
.Count();
                return count;
            }

            public List<Data.Models.IcYazismalarDetayTable> findAllByEnabledAndIcYazismaId(bool enabled, int icYazismaId)
            {
                return dal.Get(u => u.enabled == enabled && u.icYazismaId == icYazismaId).ToList();
            }

            public List<Data.Models.IcYazismalarDetayTable> findAllByIcYazismaIdAndApprovedAndUserIdAndEnabled(int icYazismaId,
            bool? approved, int userId, bool enabled)
            {
                return dal.Get(u => u.icYazismaId == icYazismaId && u.approved == approved && u.userId == userId && u.enabled == enabled).ToList();
            }
        }
    }
}
