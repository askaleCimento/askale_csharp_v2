using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalProcessDetailController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public ApprovalProcessDetailController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region getByProcessId
        [HttpPost("getByProcessId")]
        public async Task<ActionResult<object>> getByProcessId([FromForm] int processId)
        {

            BLLActions.ApprovalProcessDetails bllApprovalProcessDetails = new BLLActions.ApprovalProcessDetails(_configuration, _env, _mapper);
            List<ApprovalProcessDetail> listApprovalProcessDetail = await bllApprovalProcessDetails.GetAll(processId);
            return Ok(listApprovalProcessDetail);
        }
        #endregion

        #region changeOrder
        [HttpPost("changeOrder")]
        // Flutter: Only caller: approval_process_detail_repository_impl.dart:123 via approval_admin_edit.dart:417 (_onReorder). Edit page guarded ROLE_40_EDIT (:85) and
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.EDIT)]
        public async Task<ActionResult<bool>> changeOrder([FromForm] int processId, [FromForm] int oldIndex, [FromForm] int newIndex)
        {
            BLLActions.ApprovalProcessDetails bllApprovalProcessDetails = new BLLActions.ApprovalProcessDetails(_configuration, _env,_mapper);
            bool deger = await bllApprovalProcessDetails.changeOrder(processId, oldIndex, newIndex);
            return Ok(deger);
        }
        #endregion

        #region save
        [HttpPost("save")]
        // Flutter: Only caller: approval_process_detail_repository_impl.dart:85 via SaveRequested<ApprovalProcessDetail> at approval_admin_edit.dart:262 (edit page, ROLE
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.EDIT)]
        public async Task<ActionResult<ApprovalProcessDetailSaveDto>> save([FromForm] ApprovalProcessDetailSaveDto entity)
        {
            BLLActions.ApprovalProcessDetails bllApprovalProcessDetails = new BLLActions.ApprovalProcessDetails(_configuration, _env, _mapper);

            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            ApprovalProcessDetailSaveDto dto =await bllApprovalProcessDetails.save(entity, userId);
            return Ok(dto);
        }
        #endregion

        #region getById
        [HttpPost("getById")]
        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.ApprovalProcessDetails bllApprovalProcessDetails = new BLLActions.ApprovalProcessDetails(_configuration, _env, _mapper);
            ApprovalProcessDetail? detail = bllApprovalProcessDetails.GetByID(id);
            return Ok(detail);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller: approval_process_detail_repository_impl.dart:25 via DeleteRequested<ApprovalProcessDetail> at approval_admin_edit.dart:392 (_showDelete f
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.EDIT)]
        public ActionResult<int> delete([FromForm] int id)
        {

            try
            {
                BLLActions.ApprovalProcessDetails bllApprovalProcessDetails = new BLLActions.ApprovalProcessDetails(_configuration, _env, _mapper);
                bllApprovalProcessDetails.Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }
        }
        #endregion

        [Authorize]
        [HttpPost("getBulkTemplate")]
        public async Task<ActionResult<BulkApprovalProcessTemplateDto>> getBulkTemplate([FromForm] int typeId)
        {
            if (!TryGetBulkAdmin(out _))
            {
                return Forbid();
            }

            BLLActions.ApprovalProcessDetails bllApprovalProcessDetails = new(_configuration, _env, _mapper);
            BulkApprovalProcessTemplateDto template = await bllApprovalProcessDetails.GetBulkTemplate(typeId);
            return Ok(template);
        }

        [Authorize]
        [HttpPost("applyBulkApprovers")]
        public async Task<ActionResult<BulkApprovalProcessApplyResultDto>> applyBulkApprovers(
            [FromBody] BulkApprovalProcessApplyRequest request)
        {
            if (!TryGetBulkAdmin(out int userId))
            {
                return Forbid();
            }

            try
            {
                BLLActions.ApprovalProcessDetails bllApprovalProcessDetails = new(_configuration, _env, _mapper);
                int affectedProcessCount = await bllApprovalProcessDetails.ApplyBulkApprovers(
                    request.typeId,
                    request.userIds ?? [],
                    userId);
                return Ok(new BulkApprovalProcessApplyResultDto
                {
                    affectedProcessCount = affectedProcessCount
                });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
        }

        private bool TryGetBulkAdmin(out int userId)
        {
            userId = 0;
            if (!int.TryParse(User.FindFirst("userId")?.Value, out userId))
            {
                return false;
            }

            BLLActions.AdminUsers bllAdminUsers = new(_configuration, _env, _mapper);
            return bllAdminUsers.GetByID(userId)?.roleId == 1;
        }

    }
}
