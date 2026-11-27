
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
		public class MusteriSikayetKapatma: BaseBLL<AskalePortal.Data.Models.MusteriSikayetKapatma>
		{
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;
            private readonly IMapper _mapper;
            public MusteriSikayetKapatma(IConfiguration configuration, IWebHostEnvironment env,IMapper mapper) : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
                _mapper = mapper;
            }

            public List<AskalePortal.Data.Models.MusteriSikayetKapatma> GetBydirectorId(int directorId)
			{
				var q = dal.Get(k => k.directorId == directorId).OrderBy(k => k.Id);
				return q.ToList();
			}

			public List<AskalePortal.Data.Models.MusteriSikayetKapatma> GetByfabrikaId(int fabrikaId)
			{
				var q = dal.Get(k => k.fabrikaId == fabrikaId).OrderBy(k => k.Id);
				return q.ToList();
			}

			public List<AskalePortal.Data.Models.MusteriSikayetKapatma> GetAll(int? Id, string KapatmaAdi, int? createdUserId, DateTime? createdDate, bool seeLog, int pageNumber, int pageSize)
			{
				var q = dal.Get(k => (k.Id == Id) || (Id == null) || (Id == 0)
				&& (k.kapatmaAdi == KapatmaAdi || KapatmaAdi == null || string.IsNullOrEmpty(KapatmaAdi))
				&& k.enabled == true)
				.OrderBy(k => k.director.name);
				if (seeLog != true)
					q = q.Where(u => u.createdUserId == createdUserId).OrderByDescending(k => k.createdDate);

				return q.Skip(pageNumber * pageSize).Take(pageSize).ToList();
			}

            public PageReturn<CustomerComplaintCloseDto> listByPageable(FilterPageParam<CustomerComplaintCloseListDtoParameter> filterPageParam)
            {
                int pageNumber = filterPageParam.page ?? 0;
                int pageSize = filterPageParam.size ?? 20;
                int? directorId = filterPageParam.liste?.directorId;
                int? companyId = filterPageParam.liste?.companyId;
                int userId = filterPageParam.liste?.userId
                    ?? throw new ArgumentException("userId zorunludur.", nameof(filterPageParam));
                BLLActions.AdminUsers  bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                var user = bllAdminUsers.GetByID(userId)
                    ?? throw new InvalidOperationException($"{userId} id'li kullanıcı bulunamadı.");

                var query = dal.Get(x =>
                    x.enabled == true &&
                    (user.roleId == 1 || x.createdUserId == userId) &&
                    (directorId == null || x.directorId == directorId) &&
                    (companyId == null || x.fabrikaId == companyId));

                int totalElements = query.Count();

                var content = query
                    .OrderByDescending(x => x.createdDate)
                    .Skip(pageNumber * pageSize)
                    .Take(pageSize)
                    .Select(x => new CustomerComplaintCloseDto
                    {
                        id = x.Id,
                        kapatmaAdi = x.kapatmaAdi,
                        companyName = x.fabrika.vtext,
                        directorName = x.director.name,
                        olusturmaTarihi = x.createdDate,
                        enabled = x.enabled,
                        olusturanKisi = x.createdUser.name
                    })
                    .ToList();

                return new PageReturn<CustomerComplaintCloseDto>
                {
                    content = content,
                    totalElements = totalElements
                };
            }
        }
	
			
		

	}
}
