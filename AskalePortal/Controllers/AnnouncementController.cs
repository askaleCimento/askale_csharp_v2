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
    public class AnnouncementController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public AnnouncementController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }


        #region Save
        [HttpPost("save")]
        // Flutter: SaveAndRefreshRequested<Announcement> is dispatched only from announcement_create.dart (build gated ANNOUNCEMENTS_ADD :49) and announcement_edit.dart
        [RequireAnyPermission(AppModule.ANNOUNCEMENTS, Permission.ADD, Permission.EDIT)]

        public async Task<ActionResult<object>> save([FromForm] AnnouncementSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
               BLLActions.Announcements bllAnnouncement = new BLLActions.Announcements(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllAnnouncement.Update(_mapper.Map<Data.Models.Announcement>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity.createdDate = DateTime.Now.ToString();
                    entity.createdUserId =  userId;
                    entity.enabled = true;
                    await bllAnnouncement.Add(_mapper.Map<Data.Models.Announcement>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: Delete icon visible only with ANNOUNCEMENTS_DELETE (announcement_list.dart:279) -> _showDelete -> DeleteAndRefreshRequested<Announcement> (:310). Only
        [RequirePermission(AppModule.ANNOUNCEMENTS, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
               BLLActions.Announcements bllAnnouncement = new BLLActions.Announcements(_configuration, _env);
                bllAnnouncement.Delete(id);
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

        public ActionResult<object> getById([FromForm] int id)
        {
           BLLActions.Announcements bllAnnouncement = new BLLActions.Announcements(_configuration, _env);

            Announcement? announcement = bllAnnouncement.GetByID(id);
            if (announcement == null)
            {
                return NotFound();
            }
            return Ok(announcement);


        }
        #endregion


        #region getAll
        [HttpPost("getAll")]

        public ActionResult<AnnouncementSaveDto> getAll()
        {
           BLLActions.Announcements bllAnnouncement = new BLLActions.Announcements(_configuration, _env);

            List<AnnouncementSaveDto>? listAnnouncement = bllAnnouncement.GetAllDto();
            return Ok(listAnnouncement);

        }
        #endregion


    }
}
