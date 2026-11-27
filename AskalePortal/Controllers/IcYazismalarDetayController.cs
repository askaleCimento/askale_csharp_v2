using AskalePortal.BLL;
using AskalePortal.Data.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AskalePortal.API.Controllers
{
    [Route("api/icyazismalardetay")]
    [ApiController]
    public class IcYazismalarDetayController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public IcYazismalarDetayController(
            IConfiguration configuration,
            IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        [HttpPost("save")]
        public async Task<ActionResult<IcYazismalarDetayTable?>> save(
            [FromForm] IcYazismalarDetayTable entity)
        {
            BLLActions.IcYazismalarDetayTable bll = new(_configuration, _env);
            int userId = GetUserId();
            return Ok(entity.Id == 0
                ? await bll.Add(entity, userId)
                : await bll.Update(entity, userId));
        }

        [HttpPost("delete")]
        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                new BLLActions.IcYazismalarDetayTable(_configuration, _env).Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }
        }

        [HttpPost("getById")]
        public ActionResult<IcYazismalarDetayTable> getById([FromForm] int id)
        {
            IcYazismalarDetayTable? entity =
                new BLLActions.IcYazismalarDetayTable(_configuration, _env).GetByID(id);
            return entity == null ? NotFound() : Ok(entity);
        }

        [HttpPost("getAll")]
        public ActionResult<List<IcYazismalarDetayTable>> getAll()
        {
            return Ok(new BLLActions.IcYazismalarDetayTable(_configuration, _env).GetAll());
        }

        [HttpPost("getByYazismaId")]
        public ActionResult<List<IcYazismalarDetayTable>> getByYazismaId(
            [FromForm] int tripId)
        {
            BLLActions.IcYazismalarDetayTable bll = new(_configuration, _env);
            return Ok(bll.findAllByEnabledAndIcYazismaId(true, tripId));
        }

        private int GetUserId()
        {
            return HttpContext.User.Identity is ClaimsIdentity claimsIdentity
                ? int.Parse(claimsIdentity.FindFirst("userId")?.Value ?? "0")
                : 0;
        }
    }
}
