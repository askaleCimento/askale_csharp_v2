#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FactoryManagerMeetingController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public FactoryManagerMeetingController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }


        #region getAll
        [HttpPost("getAll")]
        // Flutter: ListRequested<FactoryManagerMeeting> only in factory_manager_meeting_list.dart:45 (initState), :98, :191, :235 (guard :59 FABRIKAMUDURLERITOPLANTI_SEE
        [RequirePermission(AppModule.FABRIKAMUDURLERITOPLANTI, Permission.SEE)]

        public ActionResult<object> getAll()
        {
            BLL.BLLActions.FactoryManagerMeetings bllFactoryManagerMeetings = new BLL.BLLActions.FactoryManagerMeetings(_configuration, _env);

            List<FactoryManagerMeetingSaveDto>? listMeeting = bllFactoryManagerMeetings.GetAllDto();
            return Ok(listMeeting);

        }
        #endregion


        #region getById
        [HttpPost("getById")]
        // Flutter: Only caller factory_manager_meeting_edit.dart:100 GetByIdRequested inside build guarded at :93 AppAccess.has('ROLE_${MODULES.FABRIKAMUDURLERITOPLANTI.
        [RequirePermission(AppModule.FABRIKAMUDURLERITOPLANTI, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLL.BLLActions.FactoryManagerMeetings bllFactoryManagerMeeting = new BLL.BLLActions.FactoryManagerMeetings(_configuration, _env);

            FactoryManagerMeeting? meeting = bllFactoryManagerMeeting.GetByID(id);
            if (meeting == null)
            {
                return NotFound();
            }
            return Ok(meeting);


        }
        #endregion


        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested only from factory_manager_meeting_create.dart:175 (guard :64 FABRIKAMUDURLERITOPLANTI_ADD) and factory_manager_meeting_edit.dart:253 (gu
        [RequireAnyPermission(AppModule.FABRIKAMUDURLERITOPLANTI, Permission.ADD, Permission.EDIT)]

        public async Task<ActionResult<object>> save([FromForm] FactoryManagerMeetingSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLL.BLLActions.FactoryManagerMeetings bllFactoryManagerMeetings = new BLL.BLLActions.FactoryManagerMeetings(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllFactoryManagerMeetings.Update(_mapper.Map<Data.Models.FactoryManagerMeeting>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId;
                    entity.enabled = true;
                    await bllFactoryManagerMeetings.Add(_mapper.Map<Data.Models.FactoryManagerMeeting>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion

    }
}
