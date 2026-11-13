using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AskalePortal.Data.Contracts.Detached;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class ISGUser : BaseBLL<AskalePortal.Data.Models.ISGUser>
        {

            public ISGUser(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
            {
            }
            public AskalePortal.Data.Models.ISGUser GetByCompanyId(int companyID)
            {
                return dal.Get(u => u.companyId == companyID && u.enabled == true).FirstOrDefault() ?? new AskalePortal.Data.Models.ISGUser();
            }

            public List<AskalePortal.Data.Models.ISGUser> GetAll(int? Id, int? companyId, int? isgID, int pageNumber, int pageSize)
            {
                var q = dal.Get(k => (k.Id == Id) || (Id == null) || (Id == 0)
                 && (k.companyId == companyId || companyId == null || companyId == 0)
                 && ( isgID == null || isgID == 0)
                 && k.enabled == true).OrderByDescending(u=>u.Id);
                return q.Skip(pageNumber * pageSize).Take(pageSize).ToList();
            }

            internal Data.Models.ISGUser? findByCompanyId(int companyId)
            {
                return dal.Get(u => u.enabled == true && u.companyId == companyId).FirstOrDefault();
            }

            public List<IsgUserListDto> getFilterList(FilterParam<ISGUserListDtoParameter> filterParam)
            {
                int? companyId = null;
                int? userId = null;
                string email = "";
                if (filterParam?.liste?.companyId != null)
                {
                    companyId = filterParam.liste.companyId;
                }
                if (filterParam?.liste?.userId != null)
                {
                    userId = filterParam.liste.userId;
                }
                if (filterParam?.liste?.email != null)
                {
                    email = filterParam.liste.email;
                }
                return dal.Get(u =>
            u.enabled == true &&
            (companyId == null || u.companyId == companyId) &&
            (userId == null || u.userId == userId) &&
            (email == string.Empty ||
             (u.planliBakimEmail != null &&
              u.planliBakimEmail.Contains(email))))
        .Select(u => new IsgUserListDto
        {
            id = u.Id,
            company = u.company.vtext,
            user = u.user.name,
            email = u.planliBakimEmail,
            enabled = u.enabled
        })
        .ToList();
            }
        }
    }
}