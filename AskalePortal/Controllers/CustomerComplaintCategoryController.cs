using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]

    public class CustomerComplaintCategoryController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public CustomerComplaintCategoryController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region filterByPageable
        [HttpPost("filterByPageable")]
        // Flutter: customer_complaint_admin_category_list.dart:133 AppAccess.has('ROLE_${MODULES.MUSTERI_SIKAYET_CATEGORY.value}_SEE'); CustomerComplaintCategoryPageable
        [RequirePermission(AppModule.MUSTERI_SIKAYET_CATEGORY, Permission.SEE)]
        public ActionResult<PageReturn<CustomerComplaintCategoryDto>> filterPageable(
            [FromForm] FilterPageParam<CustomerComplaintCategoryListDtoParameter> filterPageParam)
        {

            BLLActions.MusteriSikayetCategory bllMusteriSikayetCategory = new BLLActions.MusteriSikayetCategory(_configuration, _env, _mapper);
            PageReturn<CustomerComplaintCategoryDto> page = bllMusteriSikayetCategory.listByPageable(filterPageParam);
            return Ok(page);
        }
        #endregion

        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested only from category_create.dart:82 (guard :47 CATEGORY_ADD) and category_edit.dart:121 (guard :52 CATEGORY_EDIT) -> category_repository_i
        [RequireAnyPermission(AppModule.MUSTERI_SIKAYET_CATEGORY, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<MusteriSikayetCategorySaveDto?>> save([FromForm] MusteriSikayetCategorySaveDto entity)
        {
            

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.MusteriSikayetCategory bllMusteriSikayetCategory = new BLLActions.MusteriSikayetCategory(_configuration, _env, _mapper);

                if (entity?.id != null)
                {

                    entity.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllMusteriSikayetCategory.Update(_mapper.Map<MusteriSikayetCategory>(entity));

                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId == 0 ? null : userId; ;
                    entity.enabled = true;
                    var saveData = await bllMusteriSikayetCategory.Add(_mapper.Map<MusteriSikayetCategory>(entity));
                    return Ok(_mapper.Map<MusteriSikayetCategorySaveDto>(saveData));
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller category_list.dart:522 DeleteRequested from icon visible with AppAccess.has('ROLE_${MODULES.MUSTERI_SIKAYET_CATEGORY.value}_DELETE') (:487
        [RequirePermission(AppModule.MUSTERI_SIKAYET_CATEGORY, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.MusteriSikayetCategory bllMusteriSikayetCategory = new BLLActions.MusteriSikayetCategory(_configuration, _env, _mapper);
                bllMusteriSikayetCategory.Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }

        }
        #endregion

        #region getById
        [HttpPost("getById")]
        // Flutter: Only caller category_edit.dart:58 GetByIdRequested<MusteriSikayetCategory> inside build guarded at :52 CATEGORY_EDIT -> category_repository_impl.dart:
        [RequirePermission(AppModule.MUSTERI_SIKAYET_CATEGORY, Permission.EDIT)]

        public ActionResult<MusteriSikayetCategorySaveDto?> getById([FromForm] int id)
        {
            BLLActions.MusteriSikayetCategory bllMusteriSikayetCategory = new BLLActions.MusteriSikayetCategory(_configuration, _env, _mapper);

            MusteriSikayetCategory? category = bllMusteriSikayetCategory.GetByID(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<MusteriSikayetCategorySaveDto?>(category));


        }
        #endregion


        #region getAll
        [HttpPost("getAll")]

        public ActionResult<List<MusteriSikayetCategorySaveDto>> getAll()
        {
            BLLActions.MusteriSikayetCategory bllMusteriSikayetCategory = new BLLActions.MusteriSikayetCategory(_configuration, _env, _mapper);

            List<MusteriSikayetCategory>? listCustomerComplaintCategory = bllMusteriSikayetCategory.GetAll();
            return Ok(_mapper.Map<List<MusteriSikayetCategorySaveDto>>(listCustomerComplaintCategory));

        }
        #endregion

    }
}
