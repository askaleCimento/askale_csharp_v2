#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static AskalePortal.BLL.BLLActions;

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
        public ActionResult<object> getAll()
        {
            BLLActions.MeetingDetails bllMeetingDetails = new BLLActions.MeetingDetails(_configuration, _env);

            List<MeetingDetail> roles = bllMeetingDetails.GetAll();
            return Ok(roles);

        }       
        #endregion


        #region Save
        [HttpPost("save")]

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
