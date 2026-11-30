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
    public class CustomerComplaintCloseController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public CustomerComplaintCloseController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region filterByPageable
        [HttpPost("filterByPageable")]
        // Flutter: customer_complaint_admin_close_list.dart:145 AppAccess.has('ROLE_${MODULES.MUSTERI_SIKAYET_CLOSE.value}_SEE'); CustomerComplaintClosePageableEvent onl
        [RequirePermission(AppModule.MUSTERI_SIKAYET_CLOSE, Permission.SEE)]
        public ActionResult<PageReturn<CustomerComplaintCloseDto>> filterPageable(
            [FromForm] FilterPageParam<CustomerComplaintCloseListDtoParameter> filterPageParam)
        {

            BLLActions.MusteriSikayetKapatma bllMusteriSikayetKapatma = new BLLActions.MusteriSikayetKapatma(_configuration, _env, _mapper);
            PageReturn<CustomerComplaintCloseDto> page = bllMusteriSikayetKapatma.listByPageable(filterPageParam);
            return Ok(page);
        }
        #endregion

        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested only from close_create.dart:167 (guard :59 CLOSE_ADD) and close_edit.dart:232 (guard :66 CLOSE_EDIT) -> close_repository_impl.dart:100.
        [RequireAnyPermission(AppModule.MUSTERI_SIKAYET_CLOSE, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<MusteriSikayetCloseSaveDto?>> save([FromForm] MusteriSikayetCloseSaveDto entity)
        {


            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.MusteriSikayetKapatma bllMusteriSikayetKapatma = new BLLActions.MusteriSikayetKapatma(_configuration, _env, _mapper);

                if (entity?.id != null)
                {

                    entity.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllMusteriSikayetKapatma.Update(_mapper.Map<MusteriSikayetKapatma>(entity));

                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId == 0 ? null : userId; ;
                    entity.enabled = true;
                    var saveData = await bllMusteriSikayetKapatma.Add(_mapper.Map<MusteriSikayetKapatma>(entity));
                    return Ok(_mapper.Map<MusteriSikayetCloseSaveDto>(saveData));
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller close_list.dart:627 DeleteRequested from icon visible with AppAccess.has('ROLE_${MODULES.MUSTERI_SIKAYET_CLOSE.value}_DELETE') (:593) -> c
        [RequirePermission(AppModule.MUSTERI_SIKAYET_CLOSE, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.MusteriSikayetKapatma bllMusteriSikayetKapatma = new BLLActions.MusteriSikayetKapatma(_configuration, _env, _mapper);
                bllMusteriSikayetKapatma.Delete(id);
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

        public ActionResult<MusteriSikayetCloseSaveDto?> getById([FromForm] int id)
        {
            BLLActions.MusteriSikayetKapatma bllMusteriSikayetKapatma = new BLLActions.MusteriSikayetKapatma(_configuration, _env, _mapper);

            MusteriSikayetKapatma? aksiyon = bllMusteriSikayetKapatma.GetByID(id);
            if (aksiyon == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<MusteriSikayetCloseSaveDto?>(aksiyon));


        }
        #endregion
        #region getAll
        [HttpPost("getAll")]

        public ActionResult<List<MusteriSikayetCloseSaveDto>> getAll()
        {
            BLLActions.MusteriSikayetKapatma bllMusteriSikayetKapatma = new BLLActions.MusteriSikayetKapatma(_configuration, _env, _mapper);

            List<MusteriSikayetKapatma>? listCustomerComplaintKapatma = bllMusteriSikayetKapatma.GetAll();
            return Ok(_mapper.Map<List<MusteriSikayetCloseSaveDto>>(listCustomerComplaintKapatma));

        }
        #endregion
    }
}
