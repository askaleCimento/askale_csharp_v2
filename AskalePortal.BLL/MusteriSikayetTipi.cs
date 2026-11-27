
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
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
		public class MusteriSikayetTipi:BaseBLL<AskalePortal.Data.Models.MusteriSikayetTipi>
		{
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;
            private readonly IMapper _mapper;
            public MusteriSikayetTipi(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper) : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
                _mapper = mapper;
            }
            #region GetAll
            public List<AskalePortal.Data.Models.MusteriSikayetTipi> GetAllTipi()
			{

				var q = dal.Get(k => k.enabled == true).OrderBy(k => k.createdDate);
				return q.ToList();

			}
			public List<AskalePortal.Data.Models.MusteriSikayetTipi> GetAll(int? Id, string SikayetTipi,int? categoryId, int? createdUserId, DateTime? createdDate, bool seeLog, int pageNumber, int pageSize)
			{
				var q = dal.Get(k => (k.Id == Id) || (Id == null) || (Id == 0)
				&& (k.categoryId == categoryId) || (categoryId == null) || (categoryId == 0)
				&& (k.sikayetTipi == SikayetTipi || SikayetTipi == null || string.IsNullOrEmpty(SikayetTipi))
				&& k.enabled == true)
				.OrderByDescending(k => k.createdDate);
				if (seeLog != true)
					q = q.Where(u => u.createdUserId == createdUserId).OrderByDescending(k => k.createdDate);
				return q.Skip(pageNumber * pageSize).Take(pageSize).ToList();
			}

            public List<MusteriSikayetTipiSaveDto> getByCategoryId(int categoryId)
            {
				List<MusteriSikayetTipiSaveDto> liste = dal.Get(u => u.enabled == true && u.categoryId == categoryId).Select(u => new MusteriSikayetTipiSaveDto
				{
					 categoryId=u.categoryId,
					  enabled=u.enabled,
					   createdDate=u.createdDate.ToString(),
					    createdUserId=u.createdUserId,
						 id=u.Id,
						  sikayetTipi=u.sikayetTipi,
						   updateDate=u.updatedDate.ToString(),
						    updatedUserId=u.updatedUserId,
				}
					
					).ToList();
				return liste;
            }

            public List<MusteriSikayetTipiSaveDto>? GetAllDto()
            {
				List<MusteriSikayetTipiSaveDto> liste = dal.Get(u => u.enabled == true).Select(u => new MusteriSikayetTipiSaveDto
				{
					enabled = u.enabled,
					categoryId = u.categoryId,

					 createdDate=u.createdDate.ToString(),
					createdUserId=u.createdUserId,
					  id=u.Id,
					   sikayetTipi=u.sikayetTipi,
					    updateDate=u.updatedDate.ToString(),
						 updatedUserId=u.updatedUserId

				}).ToList();
				return liste;

            }
            #endregion

            public PageReturn<CustomerComplaintTypeDto> listByPageable(
    FilterPageParam<CustomerComplaintTypeListDtoParameter> filterPageParam)
            {
                int pageNumber = filterPageParam.page ?? 0;
                int pageSize = filterPageParam.size ?? 20;
                int userId = filterPageParam.liste?.userId
                    ?? throw new ArgumentException("userId zorunludur.", nameof(filterPageParam));
                int? categoryId = filterPageParam?.liste?.categoryId;
                string typeName =
                    filterPageParam?.liste?.typeName ?? string.Empty;
                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                var user = bllAdminUsers.GetByID(userId)
                    ?? throw new InvalidOperationException($"{userId} id'li kullanıcı bulunamadı.");

                var query = dal.Get(x =>
                    x.enabled == true &&
                    (user.roleId == 1 || x.createdUserId == userId) &&
                    (categoryId == null || x.categoryId == categoryId) &&
                    (typeName == string.Empty ||
                     x.sikayetTipi.Contains(typeName)));

                int totalElements = query.Count();

                var content = query
                    .OrderByDescending(x => x.createdDate)
                    .Skip(pageNumber * pageSize)
                    .Take(pageSize)
                    .Select(x => new CustomerComplaintTypeDto
                    {
                        id = x.Id,

                        typeName = x.sikayetTipi,
                        categoryName = x.category.categoryName,
                        olusturmaTarihi = x.createdDate,
                        enabled = x.enabled,
                        olusturanKisi = x.createdUser.name
                    })
                    .ToList();

                return new PageReturn<CustomerComplaintTypeDto>
                {
                    content = content,
                    totalElements = totalElements
                };
            }
        }
	}
}
