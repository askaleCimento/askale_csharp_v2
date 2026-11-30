#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerComplaintTypeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public CustomerComplaintTypeController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        [HttpPost("getByCategoryId")]
        // Flutter: CustomerComplaintTypeByCategoryIdEvent dispatched only in customer_complaint_create.dart:420 (page guard :205 FORM_ADD) and the complaint-list filter
        [RequireAnyPermission(AppModule.MUSTERI_SIKAYET_FORM, Permission.SEE, Permission.ADD)]
        public ActionResult<List<MusteriSikayetTipiSaveDto>> filterPageable([FromForm] int categoryId)
        {
            BLLActions.MusteriSikayetTipi bllMusteriSikayetTipi = new BLLActions.MusteriSikayetTipi(_configuration, _env, _mapper);
            List<MusteriSikayetTipiSaveDto> liste = bllMusteriSikayetTipi.getByCategoryId(categoryId);
            return Ok(liste);
        }
        #region getAll
        [HttpPost("getAll")]
        // Flutter: Only ListRequested<MusteriSikayetTipi> in lib: customer_complaint_report.dart:54 (initState); report page guard :70 FORM_SEE and it is reachable only
        [RequirePermission(AppModule.MUSTERI_SIKAYET_FORM, Permission.SEE)]

        public ActionResult<List<MusteriSikayetTipiSaveDto>> getAll()
        {
            BLLActions.MusteriSikayetTipi bllMusteriSikayetTipi = new BLLActions.MusteriSikayetTipi(_configuration, _env, _mapper);

            List<MusteriSikayetTipiSaveDto>? listCustomerComplaintTipi = bllMusteriSikayetTipi.GetAllDto();
            return Ok(listCustomerComplaintTipi);

        }
        #endregion

        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested only from type_create.dart:125 (guard :60 TIPI_ADD) and type_edit.dart:155 (guard :56 TIPI_EDIT) -> type_repository_impl.dart:96.
        [RequireAnyPermission(AppModule.MUSTERI_SIKAYET_TIPI, Permission.ADD, Permission.EDIT)]

        public async Task<ActionResult<MusteriSikayetTipiSaveDto?>> save([FromForm] MusteriSikayetTipiSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.MusteriSikayetTipi bllMusteriSikayetTipi = new BLLActions.MusteriSikayetTipi(_configuration, _env, _mapper);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllMusteriSikayetTipi.Update(_mapper.Map<Data.Models.MusteriSikayetTipi>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId;
                    entity.enabled = true;
                    await bllMusteriSikayetTipi.Add(_mapper.Map<Data.Models.MusteriSikayetTipi>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller type_list.dart:569 DeleteRequested; delete icon (:538) has NO visibility guard, only the list page guard :145 TIPI_SEE. Requiring DELETE w
        [RequirePermission(AppModule.MUSTERI_SIKAYET_TIPI, Permission.SEE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.MusteriSikayetTipi bllMusteriSikayetTipi = new BLLActions.MusteriSikayetTipi(_configuration, _env, _mapper);
                bllMusteriSikayetTipi.Delete(id);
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
        // Flutter: Only caller type_edit.dart:61 GetByIdRequested inside build guarded at :56 TIPI_EDIT -> type_repository_impl.dart:48.
        [RequirePermission(AppModule.MUSTERI_SIKAYET_TIPI, Permission.EDIT)]

        public ActionResult<MusteriSikayetTipiSaveDto?> getById([FromForm] int id)
        {
            BLLActions.MusteriSikayetTipi bllMusteriSikayetTipi = new BLLActions.MusteriSikayetTipi(_configuration, _env, _mapper);

            MusteriSikayetTipi? tip = bllMusteriSikayetTipi.GetByID(id);
            if (tip == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<MusteriSikayetTipiSaveDto?>(tip));


        }
        #endregion

        #region filterByPageable
        [HttpPost("filterByPageable")]
        // Flutter: customer_complaint_admin_type_list.dart:145 AppAccess.has('ROLE_${MODULES.MUSTERI_SIKAYET_TIPI.value}_SEE'); CustomerComplaintTypePageableEvent only d
        [RequirePermission(AppModule.MUSTERI_SIKAYET_TIPI, Permission.SEE)]
        public ActionResult<PageReturn<CustomerComplaintTypeDto>> filterPageable(
            [FromForm] FilterPageParam<CustomerComplaintTypeListDtoParameter> filterPageParam)
        {

            BLLActions.MusteriSikayetTipi bllMusteriSikayetTipi = new BLLActions.MusteriSikayetTipi(_configuration, _env, _mapper);
            PageReturn<CustomerComplaintTypeDto> page = bllMusteriSikayetTipi.listByPageable(filterPageParam);
            return Ok(page);
        }
        #endregion
    }
}
