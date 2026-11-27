using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AskalePortal.API.Controllers
{
    [Route("api/icyazismalarmesaj")]
    [ApiController]
    public class IcYazismalarMesajController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;

        public IcYazismalarMesajController(
            IConfiguration configuration,
            IWebHostEnvironment env,
            IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }

        [HttpPost("save")]
        public async Task<ActionResult<IcYazismalarMesajTableSaveDto?>> save(
            [FromForm] IcYazismalarMesajTableSaveDto request)
        {
            BLLActions.IcYazismalarMesajTable bll = new(_configuration, _env);
            int userId = GetUserId();
            IcYazismalarMesajTable entity = _mapper.Map<IcYazismalarMesajTable>(request);
            IcYazismalarMesajTable? saved = entity.Id == 0
                ? await bll.Add(entity, userId)
                : await bll.Update(entity, userId);
            return Ok(_mapper.Map<IcYazismalarMesajTableSaveDto?>(saved));
        }

        [HttpPost("delete")]
        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                new BLLActions.IcYazismalarMesajTable(_configuration, _env).Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }
        }

        [HttpPost("getById")]
        public ActionResult<IcYazismalarMesajTableSaveDto> getById([FromForm] int id)
        {
            IcYazismalarMesajTable? entity =
                new BLLActions.IcYazismalarMesajTable(_configuration, _env).GetByID(id);
            return entity == null
                ? NotFound()
                : Ok(_mapper.Map<IcYazismalarMesajTableSaveDto>(entity));
        }

        [HttpPost("getAll")]
        public ActionResult<List<IcYazismalarMesajTableSaveDto>> getAll()
        {
            List<IcYazismalarMesajTable> entities =
                new BLLActions.IcYazismalarMesajTable(_configuration, _env).GetAll();
            return Ok(_mapper.Map<List<IcYazismalarMesajTableSaveDto>>(entities));
        }

        [HttpPost("getallbyid")]
        public ActionResult<List<IcYazismalarMesajTableSaveDto>> getallbyid(
            [FromForm] int icYazismaId)
        {
            BLLActions.IcYazismalarMesajTable bll = new(_configuration, _env);
            List<IcYazismalarMesajTable> entities =
                bll.findAllByIcYazismaIdAndEnabledOrderByCreatedDate(icYazismaId, true);
            return Ok(_mapper.Map<List<IcYazismalarMesajTableSaveDto>>(entities));
        }

        private int GetUserId()
        {
            return HttpContext.User.Identity is ClaimsIdentity claimsIdentity
                ? int.Parse(claimsIdentity.FindFirst("userId")?.Value ?? "0")
                : 0;
        }
    }
}
