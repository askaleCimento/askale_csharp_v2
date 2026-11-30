using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AutoMapper;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using DetachedActiveProcessDetailDto = AskalePortal.Data.Contracts.Detached.ActiveProcessDetailDto;
using DetachedDtoMapper = AskalePortal.Data.Contracts.Detached.DetachedDtoMapper;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActiveProcessDetailController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public ActiveProcessDetailController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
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
        public async Task<ActionResult<DetachedActiveProcessDetailDto>> Save(
            [FromForm] DetachedActiveProcessDetailDto request)
        {
            BLLActions.ActiveProcessDetails bll = new BLLActions.ActiveProcessDetails(_configuration, _env);
            int userId = GetCurrentUserId();
            ActiveProcessDetail entity = DetachedDtoMapper.ToEntity<ActiveProcessDetail>(request);
            if (entity.Id == 0)
            {
                entity.guid = entity.guid == Guid.Empty ? Guid.NewGuid() : entity.guid;
                entity.createdDate = DateTime.Now;
                entity.createdUserId = userId;
                entity.enabled = true;
                ActiveProcessDetail? created = await bll.Add(entity);
                return created == null
                    ? Problem("ActiveProcessDetail kaydı oluşturulamadı.")
                    : Ok((DetachedActiveProcessDetailDto)DetachedDtoMapper.ToDetached(created)!);
            }

            entity.updatedDate = DateTime.Now;
            entity.updatedUserId = userId;
            ActiveProcessDetail updated = await bll.Update(entity);
            return Ok((DetachedActiveProcessDetailDto)DetachedDtoMapper.ToDetached(updated)!);
        }

        [HttpPost("delete")]
        public ActionResult<int> Delete([FromForm] int id)
        {
            BLLActions.ActiveProcessDetails bll = new BLLActions.ActiveProcessDetails(_configuration, _env);
            bll.Delete(id);
            return Ok(1);
        }

        [HttpPost("getById")]
        public ActionResult<DetachedActiveProcessDetailDto> GetById([FromForm] int id)
        {
            BLLActions.ActiveProcessDetails bll = new BLLActions.ActiveProcessDetails(_configuration, _env);
            ActiveProcessDetail? entity = bll.GetByID(id);
            return entity == null
                ? NotFound()
                : Ok((DetachedActiveProcessDetailDto)DetachedDtoMapper.ToDetached(entity)!);
        }

        [HttpPost("getAll")]
        public ActionResult<List<DetachedActiveProcessDetailDto>> GetAll()
        {
            BLLActions.ActiveProcessDetails bll = new BLLActions.ActiveProcessDetails(_configuration, _env);
            List<DetachedActiveProcessDetailDto> result = bll.GetAll()
                .Select(entity => (DetachedActiveProcessDetailDto)DetachedDtoMapper.ToDetached(entity)!)
                .ToList();
            return Ok(result);
        }

        #region getbyactiveprocess
        [HttpPost("getbyactiveprocess")]
        // Flutter: Only caller: active_process_detail_repository_impl.dart:107 via ListByActiveProcessIdEvent (active_process_detail_bloc.dart:13), dispatched only from
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.SEE)]
        public ActionResult<List<DetachedActiveProcessDetailDto>> getbyactiveprocess([FromForm] int processId)
        {
            BLLActions.ActiveProcessDetails bllActiveProcessDetails = new BLLActions.ActiveProcessDetails(_configuration, _env);
            List<ActiveProcessDetail> liste = bllActiveProcessDetails.findAllByActiveProcessIdAndEnabled(processId, true);
            List<DetachedActiveProcessDetailDto> result = liste
                .Select(entity => (DetachedActiveProcessDetailDto)DetachedDtoMapper.ToDetached(entity)!)
                .ToList();
            return Ok(result);
        }
        #endregion


        #region getGuid
        [HttpPost("getGuid")]
        public ActionResult<string> getGuid([FromForm] int activeProcessId)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.ActiveProcessDetails bllActiveProcessDetails = new BLLActions.ActiveProcessDetails(_configuration, _env);
            string deger = bllActiveProcessDetails.getGuid(activeProcessId, userId, true);
            return Ok(deger);
        }
        #endregion

    }
}
