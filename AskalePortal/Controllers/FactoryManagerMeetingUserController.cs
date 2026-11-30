#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.BLL;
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
    public class FactoryManagerMeetingUserController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public FactoryManagerMeetingUserController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region getAll
        [HttpPost("getAll")]

        public ActionResult<object> getAll()
        {
            BLL.BLLActions.FactoryManagerMeetingUsers bllFactoryManagerMeetingUsers = new BLL.BLLActions.FactoryManagerMeetingUsers(_configuration, _env);

            List<FactoryManagerMeetingUser>? listMeeting = bllFactoryManagerMeetingUsers.GetAll();
            return Ok(listMeeting);

        }
        #endregion

        #region listAllMeetingUser
        [HttpPost("listAllMeetingUser")]
        public ActionResult<object> getListAllMeetingUser()
        {
            BLLActions.FactoryManagerMeetingUsers bllFactoryManagerMetingUsers = new BLLActions.FactoryManagerMeetingUsers(_configuration, _env);
            List<FactoryManagerMeetingUser> list = bllFactoryManagerMetingUsers.listAllMeetingUser();
            return Ok(list);
        }
        #endregion

        #region getById
        [HttpPost("getById")]
        // Flutter: Only caller factory_manager_meeting_user_edit.dart:72 GetByIdRequested inside build guarded at :66 KATILIMCILARI_EDIT -> user_repository_impl.dart:33.
        [RequirePermission(AppModule.FABRIKAMUDURLERITOPLANTI_KATILIMCILARI, Permission.EDIT)]
        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.FactoryManagerMeetingUsers bllFactoryManagerMeetingUsers = new BLLActions.FactoryManagerMeetingUsers(_configuration, _env);

            FactoryManagerMeetingUser? factoryManagerMeetingPerformanceUser = bllFactoryManagerMeetingUsers.GetByID(id);
            if (factoryManagerMeetingPerformanceUser == null)
            {
                return NotFound();
            }
            return Ok(factoryManagerMeetingPerformanceUser);


        }
        #endregion

        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested only from factory_manager_meeting_user_create.dart:159 (guard :63 KATILIMCILARI_ADD) and _edit.dart:181 (guard :66 KATILIMCILARI_EDIT) -
        [RequireAnyPermission(AppModule.FABRIKAMUDURLERITOPLANTI_KATILIMCILARI, Permission.ADD, Permission.EDIT)]

        public async Task<ActionResult<object>> save([FromForm] FactoryManagerMeetingUserSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.FactoryManagerMeetingUsers bllFactoryManagerMeetingUsers = new BLLActions.FactoryManagerMeetingUsers(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllFactoryManagerMeetingUsers.Update(_mapper.Map<Data.Models.FactoryManagerMeetingUser>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId;
                    entity.enabled = true;
                    await bllFactoryManagerMeetingUsers.Add(_mapper.Map<Data.Models.FactoryManagerMeetingUser>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion



        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller factory_manager_meeting_user_list.dart:372 DeleteRequested from icon visible with AppAccess.has('ROLE_${MODULES.FABRIKAMUDURLERITOPLANTI_K
        [RequirePermission(AppModule.FABRIKAMUDURLERITOPLANTI_KATILIMCILARI, Permission.DELETE)]
        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.FactoryManagerMeetingUsers bllFactoryManagerMeetingUsers = new BLLActions.FactoryManagerMeetingUsers(_configuration, _env);
                bllFactoryManagerMeetingUsers.Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }

        }
        #endregion

    }
}
