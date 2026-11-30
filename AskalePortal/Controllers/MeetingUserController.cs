#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static AskalePortal.BLL.BLLActions;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeetingUserController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        
        public MeetingUserController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }

        #region getAll
        [HttpPost("getAll")]

        public ActionResult<object> getAll()
        {
            BLL.BLLActions.MeetingUsers bllMeetingUsers = new BLL.BLLActions.MeetingUsers(_configuration, _env);

            List<MeetingUser>? listMeeting = bllMeetingUsers.GetAll();
            return Ok(listMeeting);

        }
        #endregion
       
        #region listAllMeetingUser
        [HttpPost("listAllMeetingUser")]
        public ActionResult<object> getListAllMeetingUser()
        {
            BLLActions.MeetingUsers bllMetingUsers = new BLLActions.MeetingUsers(_configuration, _env);
            List<MeetingUser> list = bllMetingUsers.listAllMeetingUser();
            return Ok(list);
        }
        #endregion

        #region Save
        [HttpPost("save")]
        // Flutter: SaveAndRefreshRequested<MeetingUser> only from meeting_user_create.dart:164 (guard :59 KATILIMCILARI_ADD) and meeting_user_edit.dart:190 (guard :64 KA
        [RequireAnyPermission(AppModule.TOPLANTI_KATILIMCILARI, Permission.ADD, Permission.EDIT)]

        public async Task<ActionResult<object>> save([FromForm] MeetingUserSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLL.BLLActions.MeetingUsers bllMeetingUsers = new BLL.BLLActions.MeetingUsers(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllMeetingUsers.Update(_mapper.Map<Data.Models.MeetingUser>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId;
                    entity.enabled = true;
                    await bllMeetingUsers.Add(_mapper.Map<Data.Models.MeetingUser>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller meeting_user_list.dart:343 DeleteAndRefreshRequested from icon visible with AppAccess.has('ROLE_${MODULES.TOPLANTI_KATILIMCILARI.value}_DE
        [RequirePermission(AppModule.TOPLANTI_KATILIMCILARI, Permission.DELETE)]
        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.MeetingUsers bllMeetingUsers = new BLLActions.MeetingUsers(_configuration, _env);
                bllMeetingUsers.Delete(id);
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
        // Flutter: Only caller meeting_user_edit.dart:68 GetByIdRequested<MeetingUser> inside build guarded at :64 KATILIMCILARI_EDIT -> meeting_user_repository_impl.dar
        [RequirePermission(AppModule.TOPLANTI_KATILIMCILARI, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLL.BLLActions.MeetingUsers bllMeetingUsers = new BLL.BLLActions.MeetingUsers(_configuration, _env);

            MeetingUser? meetingUsers = bllMeetingUsers.GetByID(id);
            if (meetingUsers == null)
            {
                return NotFound();
            }
            return Ok(meetingUsers);


        }
        #endregion

    }
}
