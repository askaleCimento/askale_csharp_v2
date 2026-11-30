using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using DetachedActiveProcessInvoiceDto = AskalePortal.Data.Contracts.Detached.ActiveProcessInvoiceDto;
using DetachedDtoMapper = AskalePortal.Data.Contracts.Detached.DetachedDtoMapper;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActiveProcessInvoiceController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public ActiveProcessInvoiceController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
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

        [HttpPost("save")]
        public async Task<ActionResult<DetachedActiveProcessInvoiceDto>> Save(
            [FromForm] DetachedActiveProcessInvoiceDto request)
        {
            BLLActions.ActiveProcessInvoices bll = new BLLActions.ActiveProcessInvoices(_configuration, _env, _mapper);
            int userId = GetCurrentUserId();
            ActiveProcessInvoice entity = DetachedDtoMapper.ToEntity<ActiveProcessInvoice>(request);
            if (entity.Id == 0)
            {
                entity.createdDate = DateTime.Now;
                entity.createdUserId = userId;
                entity.enabled = true;
                ActiveProcessInvoice? created = await bll.Add(entity);
                return created == null
                    ? Problem("ActiveProcessInvoice kaydı oluşturulamadı.")
                    : Ok((DetachedActiveProcessInvoiceDto)DetachedDtoMapper.ToDetached(created)!);
            }

            entity.updatedDate = DateTime.Now;
            entity.updatedUserId = userId;
            ActiveProcessInvoice updated = await bll.Update(entity);
            return Ok((DetachedActiveProcessInvoiceDto)DetachedDtoMapper.ToDetached(updated)!);
        }

        [HttpPost("delete")]
        public ActionResult<int> Delete([FromForm] int id)
        {
            BLLActions.ActiveProcessInvoices bll = new BLLActions.ActiveProcessInvoices(_configuration, _env, _mapper);
            bll.Delete(id);
            return Ok(1);
        }

        [HttpPost("getById")]
        public ActionResult<DetachedActiveProcessInvoiceDto> GetById([FromForm] int id)
        {
            BLLActions.ActiveProcessInvoices bll = new BLLActions.ActiveProcessInvoices(_configuration, _env, _mapper);
            ActiveProcessInvoice? entity = bll.GetByID(id);
            return entity == null
                ? NotFound()
                : Ok((DetachedActiveProcessInvoiceDto)DetachedDtoMapper.ToDetached(entity)!);
        }

        [HttpPost("getAll")]
        public ActionResult<List<DetachedActiveProcessInvoiceDto>> GetAll()
        {
            BLLActions.ActiveProcessInvoices bll = new BLLActions.ActiveProcessInvoices(_configuration, _env, _mapper);
            List<DetachedActiveProcessInvoiceDto> result = bll.GetAll()
                .Select(entity => (DetachedActiveProcessInvoiceDto)DetachedDtoMapper.ToDetached(entity)!)
                .ToList();
            return Ok(result);
        }
        #region getByActiveProcessId
        [HttpPost("getByActiveProcessId")]
        // Flutter: Only caller: active_process_invoice_repository_impl.dart:90, used only in expiry_limit_active_sections_1.dart:63, expiry_limit_finished.dart:603, expi
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.SEE)]
        public ActionResult<List<DetachedActiveProcessInvoiceDto>> getByActiveProcessId([FromForm] int activeProcessId)
        {
            BLLActions.ActiveProcessInvoices bllActiveProcessInvoices = new BLLActions.ActiveProcessInvoices(_configuration, _env, _mapper);
            List<ActiveProcessInvoice> liste = bllActiveProcessInvoices.getByActiveProcessId(activeProcessId);
            List<DetachedActiveProcessInvoiceDto> result = liste
                .Select(entity => (DetachedActiveProcessInvoiceDto)DetachedDtoMapper.ToDetached(entity)!)
                .ToList();
            return Ok(result);
        }
        #endregion

        #region saveActiveProcessInvoice
        [HttpPost("saveActiveProcessInvoice")]
        // Flutter: Only caller: active_process_invoice_repository_impl.dart:113 via active_process_orchestration_use_case.dart (changeDateAndSaveRelations, _invoices.sav
        [RequirePermission(AppModule.CUSTOMERS, Permission.SEE)]
        public async Task<ActionResult<bool>> saveActiveProcessInvoice([FromForm] ActiveProcessInvoiceSaveDto request)
        {
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            BLLActions.ActiveProcessInvoices bllActiveProcessInvoices = new BLLActions.ActiveProcessInvoices(_configuration, _env, _mapper);
            bool deger = await bllActiveProcessInvoices.saveActiveProcessInvoice(request.listCustomerDocumentSap ?? [], request.activeProcessId, userId);
            return Ok(deger);
        }
        #endregion


    }
}
