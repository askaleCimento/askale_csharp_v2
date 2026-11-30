using AskalePortal.BLL;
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
    // Flutter: transfer ödeme ekranları da ACCOUNTPAYMENT (74) modülüyle açılır.
    [RequireModule(AppModule.ACCOUNTPAYMENT)]
    public class TransferPaymentKalemSAPController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        private readonly ISftpServer _server;

        public TransferPaymentKalemSAPController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper, ISftpServer server)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
            _server = server;
        }

        private int GetCurrentUserId()
        {
            string? claimValue =
                User.FindFirst("userId")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                User.FindFirst("sub")?.Value;

            return int.TryParse(claimValue, out int userId) ? userId : 0;
        }

        [HttpPost("save")]
        // Generic CRUD: IBAN/onay alanlarını yazabildiği için yalnızca EDIT yetkisi.
        // Flutter istemcisi bu ucu kullanmıyor.
        [RequirePermission(AppModule.ACCOUNTPAYMENT, Permission.EDIT)]
        public async Task<ActionResult<TransferPaymentKalemSAPSaveDto?>> save(
            [FromForm] TransferPaymentKalemSAPSaveDto request)
        {
            int userId = GetCurrentUserId();
            AskalePortal.Data.Models.TransferPaymentKalemSAPTable entity =
                _mapper.Map<AskalePortal.Data.Models.TransferPaymentKalemSAPTable>(request);
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable =
                new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env, _mapper, _server);

            if (entity.Id == 0)
            {
                entity.createdDate = DateTime.Now;
                entity.createdUserId = userId;
                AskalePortal.Data.Models.TransferPaymentKalemSAPTable? created =
                    await bllTransferPaymentKalemSAPTable.Add(entity);
                return Ok(_mapper.Map<TransferPaymentKalemSAPSaveDto?>(created));
            }

            entity.updatedDate = DateTime.Now;
            entity.updatedUserId = userId;
            AskalePortal.Data.Models.TransferPaymentKalemSAPTable updated =
                await bllTransferPaymentKalemSAPTable.Update(entity);
            return Ok(_mapper.Map<TransferPaymentKalemSAPSaveDto>(updated));
        }

        [HttpPost("delete")]
        // Flutter: transfer_payment_active (sil butonu) → AppAccess.has('ROLE_${MODULES.ACCOUNTPAYMENT.value}_SEE_LOGS')
        [RequireAnyPermission(AppModule.ACCOUNTPAYMENT, Permission.SEE_LOGS, Permission.DELETE)]
        public IActionResult delete([FromForm] int id)
        {
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable =
                new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            if (bllTransferPaymentKalemSAPTable.GetByID(id) == null)
            {
                return Ok(0);
            }

            bllTransferPaymentKalemSAPTable.Delete(id);
            return Ok(1);
        }

        [HttpPost("getById")]
        // IBAN dahil tüm alanları döner; Flutter istemcisi kullanmıyor.
        [RequireAnyPermission(AppModule.ACCOUNTPAYMENT, Permission.SEE_LOGS, Permission.EDIT)]
        public ActionResult<TransferPaymentKalemSAPSaveDto> getById([FromForm] int id)
        {
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable =
                new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            AskalePortal.Data.Models.TransferPaymentKalemSAPTable? entity = bllTransferPaymentKalemSAPTable.GetByID(id);
            return entity == null
                ? NotFound()
                : Ok(_mapper.Map<TransferPaymentKalemSAPSaveDto>(entity));
        }

        [HttpPost("getAll")]
        // Tüm tedarikçi IBAN'larını döner; Flutter istemcisi kullanmıyor.
        [RequireAnyPermission(AppModule.ACCOUNTPAYMENT, Permission.SEE_LOGS, Permission.EDIT)]
        public ActionResult<List<TransferPaymentKalemSAPSaveDto>> getAll()
        {
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable =
                new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            return Ok(_mapper.Map<List<TransferPaymentKalemSAPSaveDto>>(
                bllTransferPaymentKalemSAPTable.GetAll()));
        }

        #region listFilterByName1 
        [HttpPost("listFilterByName1")]
        public ActionResult<List<TransferPaymentKalemActiveDto>> listFilterByCompanyIdAndVendorCode([FromForm] FilterParam<TransferPaymentKalemActiveDtoParameter> filterParam)
        {
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable = new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env,_mapper, _server);
            List<TransferPaymentKalemActiveDto> liste = bllTransferPaymentKalemSAPTable.listFilterByCompanyIdAndVendorCode(filterParam);
            return Ok(liste);
        }
        #endregion

        #region mylist 
        [HttpPost("mylist")]
        public ActionResult<List<TransferPaymentKalemActiveDto>> mylist([FromForm] FilterParam<TransferPaymentKalemMyListDtoParameter> filterParam)
        {
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable = new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            List<TransferPaymentKalemActiveDto> liste = bllTransferPaymentKalemSAPTable.mylist(filterParam);
            return Ok(liste);
        }
        #endregion

        #region completed 
        [HttpPost("completed")]
        public ActionResult<PageReturn<TransferPaymentKalemActiveDto>> completed([FromForm] FilterPageParam<TransferPaymentKalemMyListDtoParameter> filterPageParam)
        {
            int userId = GetCurrentUserId();
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable = new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            PageReturn<TransferPaymentKalemActiveDto> page = bllTransferPaymentKalemSAPTable.completed(filterPageParam, userId);
            return Ok(page);
        }
        #endregion

        #region mylistdetail 
        [HttpPost("mylistdetail/{id:int}")]
        public ActionResult<TransferPaymentKalemMyListDetailDto> mylistdetail([FromRoute] int id)
        {
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable = new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            TransferPaymentKalemMyListDetailDto dto = bllTransferPaymentKalemSAPTable.mylistdetail(id);
            return Ok(dto);
        }
        #endregion

        #region approved 
        [HttpPost("approved")]
        public async Task<ActionResult<bool>> approved([FromForm] bool approved, [FromForm] List<int> list)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.TransferPaymentKalemSAPTable bllTransferPaymentKalemSAPTable = new BLLActions.TransferPaymentKalemSAPTable(_configuration, _env, _mapper, _server);

            bool sonuc =await bllTransferPaymentKalemSAPTable.approved(approved, list, userId);
            return Ok(sonuc);
        }
        #endregion

    }
}
