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
    public class MeetingDetailController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public MeetingDetailController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region listByMeetingId
        [HttpPost("listByMeetingId")]
        public ActionResult<object> getListMeetingId([FromForm] int meetingId)
        {
            BLLActions.MeetingDetails bllMeetingDetails = new BLLActions.MeetingDetails(_configuration, _env);
            List<MeetingDetail> list = bllMeetingDetails.listByMeetingId(meetingId);
            return Ok(list);
        }
        #endregion

        #region getById
        [HttpPost("getById")]
        // Flutter: Callers: meeting_detail_edit.dart:83 GetByIdRequested (guard :79 DETAYLARI_EDIT) and the completion-note dialog meeting_detail_list.dart:333 (direct M
        [RequireAnyPermission(AppModule.TOPLANTI_DETAYLARI, Permission.SEE, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLL.BLLActions.MeetingDetails bllMeetingDetail = new BLL.BLLActions.MeetingDetails(_configuration, _env);

            MeetingDetail? meetingDetail = bllMeetingDetail.GetByID(id);
            if (meetingDetail == null)
            {
                return NotFound();
            }
            return Ok(meetingDetail);


        }
        #endregion
        #region getAll
        [HttpPost("getAll")]
        // Flutter: ListRequested<MeetingDetail> at meeting_detail_list.dart:65/:215/:266 (guard :77 DETAYLARI_SEE). MeetingDetailBloc.loadListAfterMutation (meeting_deta
        [RequireAnyPermission(AppModule.TOPLANTI_DETAYLARI, Permission.SEE, Permission.ADD, Permission.EDIT)]
        public ActionResult<object> getAll()
        {
            BLLActions.MeetingDetails bllMeetingDetails = new BLLActions.MeetingDetails(_configuration, _env);

            List<MeetingDetail> roles = bllMeetingDetails.GetAll();
            return Ok(roles);

        }       
        #endregion


        #region Save
        [HttpPost("save")]
        // Flutter: SaveAndRefreshRequested<MeetingDetail> from meeting_detail_create.dart:266 (guard :70 DETAYLARI_ADD; page reached from meeting_edit.dart:291 under TOP
        [RequireAnyPermission(AppModule.TOPLANTI_DETAYLARI, Permission.SEE, Permission.ADD, Permission.EDIT)]

        public async Task<ActionResult<object>> save([FromForm] MeetingDetailSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLL.BLLActions.MeetingDetails bllMeetingDetails = new BLL.BLLActions.MeetingDetails(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllMeetingDetails.Update(_mapper.Map<Data.Models.MeetingDetail>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId;
                    entity.enabled = true;
                    await bllMeetingDetails.Add(_mapper.Map<Data.Models.MeetingDetail>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.MeetingDetails bllMeetingDetails = new BLLActions.MeetingDetails(_configuration, _env);
                bllMeetingDetails.Delete(id);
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
