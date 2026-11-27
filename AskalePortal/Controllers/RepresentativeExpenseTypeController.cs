using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RepresentativeExpenseTypeController : ControllerBase
    {
        private readonly IConfiguration _configuration; private readonly IWebHostEnvironment _env;
       
        public RepresentativeExpenseTypeController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        #region getAll
        [HttpPost("getAll")]
        public ActionResult<object> getAll()
        {
            BLLActions.RepresentativeExpenseType bllRepresentativeExpenseType = new BLLActions.RepresentativeExpenseType(_configuration, _env);

            List<RepresentativeExpenseType>? listRepresentativeExpenseType = bllRepresentativeExpenseType.GetAll().OrderByDescending(u => u.Id).ToList();
            return Ok(listRepresentativeExpenseType);

        }
        #endregion

        [HttpPost("getById")]
        public ActionResult<RepresentativeExpenseType> getById([FromForm] int id)
        {
            BLLActions.RepresentativeExpenseType bll =
                new BLLActions.RepresentativeExpenseType(_configuration, _env);
            RepresentativeExpenseType? entity = bll.GetByID(id);
            return entity == null ? NotFound() : Ok(entity);
        }

        [HttpPost("save")]
        public async Task<ActionResult<RepresentativeExpenseType>> save(
            [FromForm] RepresentativeExpenseType entity)
        {
            int userId = GetLoggedUserId();
            BLLActions.RepresentativeExpenseType bll =
                new BLLActions.RepresentativeExpenseType(_configuration, _env);
            return Ok(await bll.Save(entity, userId));
        }

        [HttpPost("delete")]
        public async Task<ActionResult<int>> delete([FromForm] int id)
        {
            int userId = GetLoggedUserId();
            BLLActions.RepresentativeExpenseType bll =
                new BLLActions.RepresentativeExpenseType(_configuration, _env);
            return Ok(await bll.DeleteTemporaryAsync(id, userId));
        }

        private int GetLoggedUserId()
        {
            if (HttpContext.User.Identity is not ClaimsIdentity claimsIdentity)
                return 0;

            return int.TryParse(claimsIdentity.FindFirst("userId")?.Value, out int userId)
                ? userId
                : 0;
        }
    }
}
