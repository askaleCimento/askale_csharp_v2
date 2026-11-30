using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class HelpDeskStatusController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public HelpDeskStatusController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }


        [HttpPost("save")]
        // Flutter: helpdeskstatus/save (help_desk_status_repository_impl.dart:40) only via SaveRequested at help_desk_status_add.dart:102 (gate :50 HELPDESK_STATUS_ADD)
        [RequireAnyPermission(AppModule.HELPDESK_STATUS, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<HelpDeskStatusSaveDto>> save(
          [FromForm] HelpDeskStatusSaveDto entity)
        {
            if (entity == null)
                return BadRequest();

            int userId = 0;

            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(
                    claimsIdentity.FindFirst("userId")?.Value ?? "0"
                );
            }

            BLLActions.HelpDeskStatuses bllHelpDeskStatuses =
                new BLLActions.HelpDeskStatuses(_configuration, _env);

            HelpDeskStatus helpDeskStatus;

            if (entity.id != null)
            {
                entity.updateDate = DateTime.Now;
                entity.updatedUserId = userId == 0 ? null : userId;

                helpDeskStatus = _mapper.Map<HelpDeskStatus>(entity);

                await bllHelpDeskStatuses.Update(helpDeskStatus);
            }
            else
            {
                entity.createdDate = DateTime.Now;
                entity.createdUserId = userId == 0 ? null : userId;
                entity.enabled = true;

                helpDeskStatus = _mapper.Map<HelpDeskStatus>(entity);

                await bllHelpDeskStatuses.Add(helpDeskStatus);
            }

            HelpDeskStatusSaveDto result =
                _mapper.Map<HelpDeskStatusSaveDto>(helpDeskStatus);

            return Ok(result);
        }
        #region delete
        [HttpPost("delete")]
        // Flutter: DeleteRequested<HelpDeskStatus> only in help_desk_status_list.dart:371 (_showDelete), called only from button :320 visible :316 HELPDESK_STATUS_DELETE
        [RequirePermission(AppModule.HELPDESK_STATUS, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.HelpDeskStatuses bllHelpDeskStatuses = new BLLActions.HelpDeskStatuses(_configuration, _env);
                bllHelpDeskStatuses.Delete(id);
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
        // Flutter: GetByIdRequested<HelpDeskStatus> only at help_desk_status_edit.dart:45 (inside build gate :44 HELPDESK_STATUS_EDIT); no untyped GetByIdRequested to He
        [RequirePermission(AppModule.HELPDESK_STATUS, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.HelpDeskStatuses bllHelpDeskStatuses = new BLLActions.HelpDeskStatuses(_configuration, _env);

            HelpDeskStatus? helpDeskStatus = bllHelpDeskStatuses.GetByID(id);
            if (helpDeskStatus == null)
            {
                return NotFound();
            }
            return Ok(helpDeskStatus);


        }
        #endregion


        #region getAll
        [HttpPost("getAll")]

        public ActionResult<object> getAll()
        {
            BLLActions.HelpDeskStatuses bllHelpDeskStatuses = new BLLActions.HelpDeskStatuses(_configuration, _env);

            List<HelpDeskStatus>? listHelpDeskStatuses = bllHelpDeskStatuses.GetAll();
            return Ok(listHelpDeskStatuses);

        }
        #endregion

        #region getAllFilter
        [HttpPost("getAllFilter")]
        // Flutter: helpdeskstatus/getAllFilter (help_desk_status_repository_impl.dart:83) only via ListFilterRequested<HelpDeskStatus> in help_desk_status_list.dart:65,9
        [RequireAnyPermission(AppModule.HELPDESK_STATUS, Permission.SEE, Permission.ADD, Permission.EDIT)]

        public ActionResult<object> getAllFilter([FromForm] FilterParam<HelpDeskStatusListDtoParameter> filterParam)
        {
            BLLActions.HelpDeskStatuses bllHelpDeskStatuses = new BLLActions.HelpDeskStatuses(_configuration, _env);

            List<HelpDeskStatus>? listHelpDeskStatuses = bllHelpDeskStatuses.GetAllFilter(filterParam);
            return Ok(listHelpDeskStatuses);

        }
        #endregion


    }
}
