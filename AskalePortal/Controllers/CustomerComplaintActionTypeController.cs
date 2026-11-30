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
    public class CustomerComplaintActionTypeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public CustomerComplaintActionTypeController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region filterByPageable
        [HttpPost("filterByPageable")]
        // Flutter: customer_complaint_admin_actiontype_list.dart:133 AppAccess.has('ROLE_${MODULES.MUSTERI_SIKAYET_AKSIYON.value}_SEE'); CustomerComplaintActionTypePagea
        [RequirePermission(AppModule.MUSTERI_SIKAYET_AKSIYON, Permission.SEE)]
        public ActionResult<PageReturn<CustomerComplaintActionTypeDto>> filterPageable(
            [FromForm] FilterPageParam<CustomerComplaintActionTypeListDtoParameter> filterPageParam)
        {

            BLLActions.MusteriSikayetAksiyonTipi bllMusteriSikayetAksiyonTipi = new BLLActions.MusteriSikayetAksiyonTipi(_configuration, _env, _mapper);
            PageReturn<CustomerComplaintActionTypeDto> page = bllMusteriSikayetAksiyonTipi.listByPageable(filterPageParam);
            return Ok(page);
        }
        #endregion

        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested only from actiontype_create.dart:85 (page guard :50 AKSIYON_ADD) and actiontype_edit.dart:128 (page guard :58 AKSIYON_EDIT) -> actiontyp
        [RequireAnyPermission(AppModule.MUSTERI_SIKAYET_AKSIYON, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<MusteriSikayetActionTypeSaveDto?>> save([FromForm] MusteriSikayetActionTypeSaveDto entity)
        {


            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.MusteriSikayetAksiyonTipi bllMusteriSikayetAksiyonTipi = new BLLActions.MusteriSikayetAksiyonTipi(_configuration, _env,_mapper);

                if (entity?.id != null)
                {

                    entity.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllMusteriSikayetAksiyonTipi.Update(_mapper.Map<MusteriSikayetAksiyonTipi>(entity));

                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId == 0 ? null : userId; ;
                    entity.enabled = true;
                    var saveData = await bllMusteriSikayetAksiyonTipi.Add(_mapper.Map<MusteriSikayetAksiyonTipi>(entity));
                    return Ok(_mapper.Map<MusteriSikayetActionTypeSaveDto>(saveData));
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller actiontype_list.dart:525 DeleteRequested from delete icon visible only with AppAccess.has('ROLE_${MODULES.MUSTERI_SIKAYET_AKSIYON.value}_D
        [RequirePermission(AppModule.MUSTERI_SIKAYET_AKSIYON, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.MusteriSikayetAksiyonTipi bllMusteriSikayetAksiyonTipi = new BLLActions.MusteriSikayetAksiyonTipi(_configuration, _env, _mapper);
                bllMusteriSikayetAksiyonTipi.Delete(id);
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

        public ActionResult<MusteriSikayetActionTypeSaveDto?> getById([FromForm] int id)
        {
            BLLActions.MusteriSikayetAksiyonTipi bllMusteriSikayetAksiyonTipi = new BLLActions.MusteriSikayetAksiyonTipi(_configuration, _env, _mapper);

            MusteriSikayetAksiyonTipi? aksiyon = bllMusteriSikayetAksiyonTipi.GetByID(id);
            if (aksiyon == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<MusteriSikayetActionTypeSaveDto?>(aksiyon));


        }
        #endregion
        #region getAll
        [HttpPost("getAll")]
        // Flutter: Only ListRequested<MusteriSikayetAksiyonTipi> in lib is customer_complaint_action_create.dart:64 (initState) -> actiontype_repository_impl.dart:63. Ac
        [RequirePermission(AppModule.MUSTERI_SIKAYET_FORM, Permission.SEE)]

        public ActionResult<List<MusteriSikayetActionTypeSaveDto>> getAll()
        {
            BLLActions.MusteriSikayetAksiyonTipi bllMusteriSikayetAksiyonTipi = new BLLActions.MusteriSikayetAksiyonTipi(_configuration, _env, _mapper);

            List<MusteriSikayetAksiyonTipi>? listCustomerComplaintAksiyonTipi = bllMusteriSikayetAksiyonTipi.GetAll();
            return Ok(_mapper.Map<List<MusteriSikayetActionTypeSaveDto>>(listCustomerComplaintAksiyonTipi));

        }
        #endregion
    }
}
