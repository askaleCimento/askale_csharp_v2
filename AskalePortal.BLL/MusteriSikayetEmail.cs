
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class MusteriSikayetEmail : BaseBLL<AskalePortal.Data.Models.MusteriSikayetEmail>
        {
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;
            private readonly IMapper _mapper;
            public MusteriSikayetEmail(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper) : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
                _mapper = mapper;
            }
            #region GetAll
            public List<AskalePortal.Data.Models.MusteriSikayetEmail> GetAllEmail()
            {
                var q = dal.Get(k => k.enabled == true).OrderBy(k => k.Id);
                return q.ToList();
            }

            public List<AskalePortal.Data.Models.MusteriSikayetEmail> GetAll(int? Id, int? userId, int? CategoryId, int? createdUserId, DateTime? createdDate, bool seeLog, int pageNumber, int pageSize)
            {
                var q = dal.Get(k => (k.Id == Id) || (Id == null) || (Id == 0)
                && (k.userId == userId || userId == null || userId == 0)
                && (k.categoryId == CategoryId || CategoryId == null || CategoryId == 0)
                && k.enabled == true).OrderByDescending(k => k.createdDate);

                if (seeLog != true) q = q.Where(u => u.createdUserId == createdUserId).OrderByDescending(k => k.createdDate);
                return q.Skip(pageNumber * pageSize).Take(pageSize).ToList();
            }
            #endregion

            public List<int> findUserIdByCategoryIdAndEnabled(int? categoryId, bool enabled)
            {
                List<int> liste = [];
                if (categoryId != null)
                {
                    liste = dal.Get(u => u.enabled == enabled && u.categoryId == categoryId).Select(u => u.userId).ToList();
                }

                return liste;
            }

            public PageReturn<CustomerComplaintEmailDto> listByPageable(FilterPageParam<CustomerComplaintEmailListDtoParameter> filterPageParam)
            {
                int pageNumber = filterPageParam.page ?? 0;
                int pageSize = filterPageParam.size ?? 20;
                int userId = filterPageParam.liste?.userId
                    ?? throw new ArgumentException("userId zorunludur.", nameof(filterPageParam));
                int? categoryId = filterPageParam?.liste?.categoryId;
                int? searchUserId = filterPageParam?.liste?.searchUserId;
                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                var user = bllAdminUsers.GetByID(userId)
                    ?? throw new InvalidOperationException($"{userId} id'li kullanıcı bulunamadı.");

                var query = dal.Get(x =>
                    x.enabled == true &&
                    (user.roleId == 1 || x.createdUserId == userId) &&
                    (searchUserId == null || x.userId == searchUserId) &&
                    (categoryId == null || x.categoryId == categoryId));

                int totalElements = query.Count();

                var content = query
                    .OrderByDescending(x => x.createdDate)
                    .Skip(pageNumber * pageSize)
                    .Take(pageSize)
                    .Select(x => new CustomerComplaintEmailDto
                    {
                        id = x.Id,
                        userName = x.user.name,
                        categoryName = x.category.categoryName,
                        olusturmaTarihi = x.createdDate,
                        enabled = x.enabled,
                        olusturanKisi = x.createdUser.name
                    })
                    .ToList();

                return new PageReturn<CustomerComplaintEmailDto>
                {
                    content = content,
                    totalElements = totalElements
                };
            }
        }
    }
}
