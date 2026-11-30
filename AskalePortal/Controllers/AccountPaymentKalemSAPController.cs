using AskalePortal.BLL;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Flutter: tüm ödeme ekranları ROLE_74_SEE veya ROLE_74_SEE_LOGS ile açılır.
    [RequireModule(AppModule.ACCOUNTPAYMENT)]
    public class AccountPaymentKalemSAPController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        private readonly ISftpServer _server;

        public AccountPaymentKalemSAPController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper, ISftpServer server)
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
        public async Task<ActionResult<AccountPaymentKalemSAPSaveDto?>> save(
            [FromForm] AccountPaymentKalemSAPSaveDto request)
        {
            BLLActions.AccountPaymentKalemSAPTable bll = new(_configuration, _env, _mapper, _server);
            int userId = GetCurrentUserId();
            AskalePortal.Data.Models.AccountPaymentKalemSAPTable entity =
                _mapper.Map<AskalePortal.Data.Models.AccountPaymentKalemSAPTable>(request);
            entity.enabled = true;

            if (entity.Id == 0)
            {
                entity.createdDate = DateTime.Now;
                entity.createdUserId = userId;
                AskalePortal.Data.Models.AccountPaymentKalemSAPTable? created = await bll.Add(entity);
                return Ok(_mapper.Map<AccountPaymentKalemSAPSaveDto?>(created));
            }

            entity.updatedDate = DateTime.Now;
            entity.updatedUserId = userId;
            AskalePortal.Data.Models.AccountPaymentKalemSAPTable updated = await bll.Update(entity);
            return Ok(_mapper.Map<AccountPaymentKalemSAPSaveDto>(updated));
        }

        [HttpPost("delete")]
        // Flutter: account_payment_active (sil butonu) → AppAccess.has('ROLE_${MODULES.ACCOUNTPAYMENT.value}_SEE_LOGS')
        [RequireAnyPermission(AppModule.ACCOUNTPAYMENT, Permission.SEE_LOGS, Permission.DELETE)]
        public ActionResult<int> delete([FromForm] int id)
        {
            BLLActions.AccountPaymentKalemSAPTable bll = new(_configuration, _env, _mapper, _server);
            if (bll.GetByID(id) == null)
            {
                return Ok(0);
            }

            bll.Delete(id);
            return Ok(1);
        }

        [HttpPost("getById")]
        // IBAN dahil tüm alanları döner; Flutter istemcisi kullanmıyor.
        [RequireAnyPermission(AppModule.ACCOUNTPAYMENT, Permission.SEE_LOGS, Permission.EDIT)]
        public ActionResult<AccountPaymentKalemSAPSaveDto?> getById([FromForm] int id)
        {
            BLLActions.AccountPaymentKalemSAPTable bll = new(_configuration, _env, _mapper, _server);
            AskalePortal.Data.Models.AccountPaymentKalemSAPTable? entity = bll.GetByID(id);
            return Ok(_mapper.Map<AccountPaymentKalemSAPSaveDto?>(entity));
        }

        [HttpPost("getAll")]
        // Tüm tedarikçi IBAN'larını döner; Flutter istemcisi kullanmıyor.
        [RequireAnyPermission(AppModule.ACCOUNTPAYMENT, Permission.SEE_LOGS, Permission.EDIT)]
        public ActionResult<List<AccountPaymentKalemSAPSaveDto>> getAll()
        {
            BLLActions.AccountPaymentKalemSAPTable bll = new(_configuration, _env, _mapper, _server);
            return Ok(_mapper.Map<List<AccountPaymentKalemSAPSaveDto>>(bll.GetAll()));
        }

        #region completed 
        [HttpPost("completed")]
        //[Authorize(Roles = "ROLE_74_SEE")]
        public ActionResult<PageReturn<AccountPaymentKalemActiveDto>> completed([FromForm] FilterPageParam<AccountPaymentKalemCompletedDtoParameter> filterPageParam)
        {
            BLLActions.AccountPaymentKalemSAPTable bllAccountPaymentKalemSAPTable = new BLLActions.AccountPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            int userId = GetCurrentUserId();
            PageReturn<AccountPaymentKalemActiveDto> page = bllAccountPaymentKalemSAPTable.completed(filterPageParam, userId);
            return Ok(page);
        }
        #endregion

        #region mylistdetail 
        [HttpPost("mylistdetail/{id:int}")]
        //[Authorize(Roles = "ROLE_74_SEE")]
        public ActionResult<AccountPaymentKalemMyListDetailDto> mylistdetail([FromRoute] int id)
        {
            BLLActions.AccountPaymentKalemSAPTable bllAccountPaymentKalemSAPTable = new BLLActions.AccountPaymentKalemSAPTable(_configuration, _env, _mapper, _server);

            AccountPaymentKalemMyListDetailDto page = bllAccountPaymentKalemSAPTable.mylistdetail(id);
            return Ok(page);
        }
        #endregion
        #region mylist 
        [HttpPost("mylist")]
        [Authorize(Roles = "ROLE_74_SEE")]
        public ActionResult<List<AccountPaymentKalemActiveDto>> mylist([FromForm] FilterParam<AccountPaymentKalemCompletedDtoParameter> filterParam)
        {
            BLLActions.AccountPaymentKalemSAPTable bllAccountPaymentKalemSAPTable = new BLLActions.AccountPaymentKalemSAPTable(_configuration, _env, _mapper, _server);

            List<AccountPaymentKalemActiveDto> list = bllAccountPaymentKalemSAPTable.mylist(filterParam);
            return Ok(list);
        }
        #endregion

        #region approved 
        [HttpPost("approved")]
        public async Task<ActionResult<bool>> approved([FromForm] bool approved, [FromForm] List<int> list)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.AccountPaymentKalemSAPTable bllAccountPaymentKalemSAPTable = new BLLActions.AccountPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            bool deger = await bllAccountPaymentKalemSAPTable.approved(approved, list, userId);
            return Ok(deger);
        }
        #endregion

        #region listFilterByName1 
        [HttpPost("listFilterByName1")]
        public ActionResult<List<AccountPaymentKalemActiveDto>> listFilterByCompanyIdAndVendorCode([FromForm] FilterParam<AccountPaymentKalemActiveDtoParameter> filterParam)
        {
            BLLActions.AccountPaymentKalemSAPTable bllAccountPaymentKalemSAPTable = new BLLActions.AccountPaymentKalemSAPTable(_configuration, _env, _mapper, _server);
            List<AccountPaymentKalemActiveDto> liste = bllAccountPaymentKalemSAPTable.listFilterByCompanyIdAndVendorCode(filterParam);
            return Ok(liste);
        }
        #endregion

    }

}
