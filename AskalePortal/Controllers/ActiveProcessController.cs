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
using DetachedActiveProcessDto = AskalePortal.Data.Contracts.Detached.ActiveProcessDto;
using DetachedDtoMapper = AskalePortal.Data.Contracts.Detached.DetachedDtoMapper;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActiveProcessController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public ActiveProcessController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }

        private int GetCurrentUserId()
        {
            return HttpContext.User.Identity is ClaimsIdentity claimsIdentity
                && int.TryParse(claimsIdentity.FindFirst("userId")?.Value, out int userId)
                    ? userId
                    : 0;
        }

        // Generic CRUD: currentUserId / currentStateId / newValue (kredi limiti) alanlarını
        // doğrudan yazabildiği için onay süreci yöneticisine kısıtlandı.
        // Flutter istemcisi bu üç ucu (save/delete/getAll) kullanmıyor.
        [HttpPost("save")]
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.EDIT)]
        public async Task<ActionResult<DetachedActiveProcessDto>> Save(
            [FromForm] DetachedActiveProcessDto request)
        {
            BLLActions.ActiveProcesses bll = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            int userId = GetCurrentUserId();
            ActiveProcess entity = DetachedDtoMapper.ToEntity<ActiveProcess>(request);
            if (entity.Id == 0)
            {
                entity.createdDate = DateTime.Now;
                entity.createdUserId = userId;
                entity.enabled = true;
                ActiveProcess? created = await bll.Add(entity);
                return created == null
                    ? Problem("ActiveProcess kaydı oluşturulamadı.")
                    : Ok((DetachedActiveProcessDto)DetachedDtoMapper.ToDetached(created)!);
            }

            entity.updatedDate = DateTime.Now;
            entity.updatedUserId = userId;
            ActiveProcess updated = await bll.Update(entity);
            return Ok((DetachedActiveProcessDto)DetachedDtoMapper.ToDetached(updated)!);
        }

        [HttpPost("delete")]
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.DELETE)]
        public ActionResult<int> Delete([FromForm] int id)
        {
            BLLActions.ActiveProcesses bll = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            bll.Delete(id);
            return Ok(1);
        }

        [HttpPost("getAll")]
        [RequireAnyPermission(AppModule.APPROVAL_PROCESSES, Permission.SEE, Permission.EDIT)]
        public ActionResult<List<DetachedActiveProcessDto>> GetAll()
        {
            BLLActions.ActiveProcesses bll = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            List<DetachedActiveProcessDto> result = bll.GetAll()
                .Select(entity => (DetachedActiveProcessDto)DetachedDtoMapper.ToDetached(entity)!)
                .ToList();
            return Ok(result);
        }
        #region hasactiveprocess
        [HttpPost("hasactiveprocess")]
        // Flutter: Only caller: active_process_repository_impl.dart:26 via ActiveProcessHasOnayEvent/HasNewEvent/HasHaftalikEvent (active_process_bloc.dart:26/40/54), di
        [RequirePermission(AppModule.CUSTOMERS, Permission.SEE)]
        public ActionResult<bool> hasactiveprocess([FromForm] int processType, [FromForm] string relatedDataId, [FromForm] string? relatedDataDesc)
        {
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            bool sonuc = bllActiveProcesses.hasActiveProcess(processType, relatedDataId, relatedDataDesc);
            return Ok(sonuc);
        }
        #endregion

        #region changelimit
        [HttpPost("changelimit")]
        public async Task<ActionResult<bool>> changelimit([FromForm] string name1, [FromForm] string kunnr,
            [FromForm] string klimk, [FromForm] string dagitimKanali, [FromForm] decimal amount,
            [FromForm] string description, [FromForm] int processId)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            bool deger = await bllActiveProcesses.changeLimit(name1, kunnr, klimk, dagitimKanali, amount, description, userId, processId);
            return Ok(deger);
        }
        #endregion

        #region changealllimit
        [HttpPost("changealllimit")]
        // Flutter: Only caller: active_process_repository_impl.dart:132 via orchestration changeAllLimitAndReload (active_process_bloc.dart:74) <- ActiveProcessChangeAll
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.SEE)]

        public async Task<ActionResult<bool>> changealllimit([FromForm] bool approved, [FromForm] List<int> listInt)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            bool deger = await bllActiveProcesses.changeAllLimit(approved, listInt, userId);
            return Ok(deger);
        }
        #endregion

        #region changealldate
        [HttpPost("changealldate")]
        // Flutter: Only caller: active_process_repository_impl.dart:265 via orchestration changeAllDatesAndReload (active_process_bloc.dart:129) <- ActiveProcessChangeAl
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.SEE)]
        public async Task<ActionResult<bool>> changealldate([FromForm] bool approved, [FromForm] List<int> listInt)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            bool deger = await bllActiveProcesses.changeAllDate(approved, listInt, userId);

            return Ok(deger);
        }
        #endregion

        #region changedate
        [HttpPost("changedate")]
        // Flutter: Callers: active_process_repository_impl.dart:157 (changeDate) and :200 (changeDateWithCheck) via orchestration changeDateAndSaveRelations (active_proc
        [RequirePermission(AppModule.CUSTOMERS, Permission.SEE)]
        public async Task<ActionResult<ActiveProcessSaveDto>> changedate([FromForm] string bukrs, [FromForm] int gjahr,
            [FromForm] string name1, [FromForm] string kunnr, [FromForm] string faedt,
            [FromForm] string belnr, [FromForm] string zfbdt, [FromForm] string dagitimKanali,
            [FromForm] int newValue, [FromForm] string? description, [FromForm] string belgeTutari)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            ActiveProcessSaveDto deger = await bllActiveProcesses.changedate(bukrs, gjahr, name1, kunnr, faedt, belnr, zfbdt,
                    dagitimKanali, newValue, description, userId, belgeTutari);

            return Ok(deger);
        }
        #endregion

        #region listFilterByStateIdAndTypeId
        [HttpPost("listFilterByStateIdAndTypeId")]
        // Flutter: Only caller: active_process_repository_impl.dart:84 via ActiveProcessFilterListRequested (active_process_bloc.dart:225), dispatched only from credit_l
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.SEE)]
        public ActionResult<PageReturn<ActiveProcessDto>> listFilterByStateIdAndTypeId(
            [FromForm] FilterPageParam<ActiveProcessListParameter> filterPageParam)
        {
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            PageReturn<ActiveProcessDto> page = bllActiveProcesses.listFilterByStateIdAndTypeId(filterPageParam);
            return Ok(page);
        }
        #endregion

        #region mylist
        [HttpPost("mylist")]
        // Flutter: Only caller: active_process_repository_impl.dart:212 via ActiveProcessFilterMyListRequested (active_process_bloc.dart:239), reload helpers (:290, orch
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.SEE)]
        public ActionResult<PageReturn<ActiveProcessDto>> myList([FromForm] FilterPageParam<ActiveProsessMyListDtoParameter> filterPageParam)
        {
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);

            return Ok(bllActiveProcesses.mylist(filterPageParam));
        }
        #endregion

        #region approved
        [HttpPost("approved")]

        public ActionResult<string> approved([FromForm] string guid)
        {
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            AdminUser? user = bllAdminUsers.GetByID(userId);
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            string deger = bllActiveProcesses.approved(guid, user);
            return Ok(deger);
        }
        #endregion

        #region reject
        [HttpPost("reject")]
        public ActionResult<string> reject([FromForm] string guid)
        {

            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);

            AdminUser? user = bllAdminUsers.GetByID(userId);
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            string deger = bllActiveProcesses.reject(guid, user);

            return Ok(deger);
        }
        #endregion

        #region setCustomerSanalLimit
        [HttpPost("setCustomerSanalLimit")]
        // Flutter: Only caller: active_process_repository_impl.dart:252 via ActiveProcessSanalLimitEvent (active_process_bloc.dart:253) dispatched only in virtual_limit_
        [RequirePermission(AppModule.SATIS_FIYAT_ONAYI, Permission.SEE)]
        public ActionResult<string> setCustomerSanalLimit([FromForm] string kunnr, [FromForm] double dmbtr,
            [FromForm] string yeniMusteriMi)
        {
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            AdminUser? username = bllAdminUsers.GetByID(userId);
            string nameString = username?.username.ToUpper() ?? "";
            nameString = nameString.Replace('İ', 'I').Replace('Ü', 'U').Replace('Ğ', 'G').Replace('Ö', 'O')
                    .Replace('Ç', 'C').Replace('Ş', 'S');
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);

            string deger = bllActiveProcesses.setCustomerSanalLimit(kunnr, dmbtr, yeniMusteriMi, nameString);

            return Ok(deger);
        }
        #endregion
       
        #region getAvgVadeDays
        [HttpPost("getAvgVadeDays")]
        public ActionResult<AvgVadeDaysDto> getAvgVadeDays([FromForm] string kunnr)
        {
            BLLActions.ActiveProcesses bllActiveProcesses = new BLLActions.ActiveProcesses(_configuration, _env, _mapper);
            AvgVadeDaysDto dto = bllActiveProcesses.getAvgVadeDays(kunnr);
            return Ok(dto);
        }
        #endregion

        #region changealldatewithCheck
        [HttpPost("changealldatewithCheck")]
        // Flutter: Only caller: active_process_repository_impl.dart:277 via orchestration changeAllDatesAndReload (same ActiveProcessChangeAllDateEvent path as changeall
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.SEE)]
        public async Task<ActionResult<bool>> changealldateWithCheck(
            [FromForm] bool approved,
            [FromForm] List<int> listInt)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.ActiveProcesses bllActiveProcesses =
                new BLLActions.ActiveProcesses(_configuration, _env, _mapper);

            bool deger = await bllActiveProcesses.changeAllDateWithCheck(
                approved,
                listInt,
                userId);

            return Ok(deger);
        }
        #endregion


        #region getbyId
        [HttpPost("getbyId")]
        // Flutter: Flutter calls 'activeprocess/getById' (active_process_repository_impl.dart:47; ASP.NET route match is case-insensitive). Only caller: expiry_limit_act
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.SEE)]
        public ActionResult<DetachedActiveProcessDto> GetById([FromForm] int id)
        {
            BLLActions.ActiveProcesses bllActiveProcesses =
                new BLLActions.ActiveProcesses(_configuration, _env, _mapper);

            ActiveProcess? process =  bllActiveProcesses.GetByID(id);

            return process == null
                ? NotFound()
                : Ok((DetachedActiveProcessDto)DetachedDtoMapper.ToDetached(process)!);
        }
        #endregion
    }
}
