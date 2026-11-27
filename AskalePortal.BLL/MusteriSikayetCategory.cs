#nullable disable warnings // Legacy code: nullable annotations are incomplete.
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
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.BLL
{
	public partial class BLLActions
	{
		public class MusteriSikayetCategory : BaseBLL<AskalePortal.Data.Models.MusteriSikayetCategory>
		{
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;
            private readonly IMapper _mapper;
            public MusteriSikayetCategory(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper) : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
                _mapper = mapper;
            }
            #region GetAll

            public List<AskalePortal.Data.Models.MusteriSikayetCategory> GetAllCategory()
			{
				var q = dal.Get(k => k.enabled == true).OrderBy(k => k.Id);
				return q.ToList();
			}

			
			public AskalePortal.Data.Models.MusteriSikayetCategory GetByName(string name)
			{
				var q = dal.Get(k => k.categoryName == name).FirstOrDefault();
				return q;
			}
			public List<AskalePortal.Data.Models.MusteriSikayetCategory> GetAll(int? Id, string CategoryName, int? createdUserId, DateTime? createdDate, bool seeLog, int pageNumber, int pageSize)
			{
				var q = dal.Get(k => (k.Id == Id) || (Id == null) || (Id == 0)
				&& (k.categoryName == CategoryName || CategoryName == null || string.IsNullOrEmpty(CategoryName))
				&& k.enabled == true)
				.OrderByDescending(k => k.createdDate);
				if (seeLog != true)
					q = q.Where(u => u.createdUserId == createdUserId).OrderByDescending(k => k.createdDate);
				return q.Skip(pageNumber * pageSize).Take(pageSize).ToList();
			}

            public PageReturn<CustomerComplaintCategoryDto> listByPageable(FilterPageParam<CustomerComplaintCategoryListDtoParameter> filterPageParam)
            {
                int pageNumber = filterPageParam.page ?? 0;
                int pageSize = filterPageParam.size ?? 20;
                int userId = filterPageParam.liste?.userId
                    ?? throw new ArgumentException("userId zorunludur.", nameof(filterPageParam));
                string categoryName =
                    filterPageParam?.liste?.categoryName ?? string.Empty;
                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                var user = bllAdminUsers.GetByID(userId)
                    ?? throw new InvalidOperationException($"{userId} id'li kullanıcı bulunamadı.");

                var query = dal.Get(x =>
                    x.enabled == true &&
                    (categoryName == string.Empty ||
                     x.categoryName.Contains(categoryName)) &&
                    (user.roleId == 1 || x.createdUserId == userId));

                int totalElements = query.Count();

                var content = query
                    .OrderByDescending(x => x.createdDate)
                    .Skip(pageNumber * pageSize)
                    .Take(pageSize)
                    .Select(x => new CustomerComplaintCategoryDto
                    {
                        id = x.Id,
                        categoryName = x.categoryName,
                        olusturmaTarihi = x.createdDate,
                        enabled = x.enabled,
                        olusturanKisi = x.createdUser.name
                    })
                    .ToList();

                return new PageReturn<CustomerComplaintCategoryDto>
                {
                    content = content,
                    totalElements = totalElements
                };
            }
            #endregion

        }
	}
	
}
