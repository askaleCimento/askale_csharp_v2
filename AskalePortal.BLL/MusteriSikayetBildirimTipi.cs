#nullable disable warnings // Legacy code: nullable annotations are incomplete.

using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.BLL
{
	public partial class BLLActions
	{
		public class MusteriSikayetAksiyonTipi : BaseBLL<AskalePortal.Data.Models.MusteriSikayetAksiyonTipi>
        {
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;
            private readonly IMapper _mapper;

            public MusteriSikayetAksiyonTipi(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper) : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
                _mapper = mapper;
            }

            #region GetAll

            public List<AskalePortal.Data.Models.MusteriSikayetAksiyonTipi> GetAllAksiyonTipi()
			{
				var q = dal.Get(k => k.enabled == true).OrderBy(k => k.Id);
				return q.ToList();
			}

			public AskalePortal.Data.Models.MusteriSikayetAksiyonTipi GetByName(string name)
			{
				var q = dal.Get(k => k.enabled == true && k.aksiyonTipi == name).FirstOrDefault();
				return q;
			}
			
			public List<AskalePortal.Data.Models.MusteriSikayetAksiyonTipi> GetAll(int? Id, string AksiyonTipi, int? createdUserId, DateTime? createdDate, bool seeLog, int pageNumber, int pageSize)
			{
				var q = dal.Get(k => (k.Id == Id) || (Id == null) || (Id == 0)
			
				&& (k.aksiyonTipi == AksiyonTipi || AksiyonTipi == null || string.IsNullOrEmpty(AksiyonTipi))
				&& k.enabled == true)
				.OrderByDescending(k => k.createdDate);
				if (seeLog != true)
					q = q.Where(u => u.createdUserId == createdUserId).OrderByDescending(k => k.createdDate);
				return q.Skip(pageNumber* pageSize).Take(pageSize).ToList();
			}

            public PageReturn<CustomerComplaintActionTypeDto> listByPageable(FilterPageParam<CustomerComplaintActionTypeListDtoParameter> filterPageParam)
            {
                int pageNumber = filterPageParam.page ?? 0;
                int pageSize = filterPageParam.size ?? 20;
                int userId = filterPageParam.liste?.userId
                    ?? throw new ArgumentException("userId zorunludur.", nameof(filterPageParam));
                string actionType =
                    filterPageParam?.liste?.actionType ?? string.Empty;
                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                var user = bllAdminUsers.GetByID(userId)
                    ?? throw new InvalidOperationException($"{userId} id'li kullanıcı bulunamadı.");

                var query = dal.Get(x =>
                    x.enabled == true &&
                    (user.roleId == 1 || x.createdUserId == userId) &&
                    (actionType == string.Empty ||
                     x.aksiyonTipi.Contains(actionType)));

                int totalElements = query.Count();

                var content = query
                    .OrderByDescending(x => x.createdDate)
                    .Skip(pageNumber * pageSize)
                    .Take(pageSize)
                    .Select(x => new CustomerComplaintActionTypeDto
                    {
                        id = x.Id,
                        aksiyonTipi = x.aksiyonTipi,
                        olusturmaTarihi = x.createdDate,
                        enabled = x.enabled,
                        olusturanKisi = x.createdUser.name
                    })
                    .ToList();

                return new PageReturn<CustomerComplaintActionTypeDto>
                {
                    content = content,
                    totalElements = totalElements
                };
            }
            #endregion

        }
	}
	
}
