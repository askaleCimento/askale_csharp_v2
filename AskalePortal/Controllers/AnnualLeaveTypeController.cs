using AskalePortal.BLL;
using AskalePortal.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnualLeaveTypeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        public AnnualLeaveTypeController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        [HttpPost("getAll")]
        public ActionResult<object> getAll()
        {
            BLLActions.AnnualLeaveType bllAnnualLeaveType=new BLLActions.AnnualLeaveType(_configuration, _env);
            return Ok(bllAnnualLeaveType.GetAll());
        }

        [HttpPost("getById")]
        public ActionResult<AnnualLeaveType> getById([FromForm] int id)
        {
            AnnualLeaveType? entity =
                new BLLActions.AnnualLeaveType(_configuration, _env).GetByID(id);
            return entity == null ? NotFound() : Ok(entity);
        }

        [HttpPost("save")]
        public async Task<ActionResult<AnnualLeaveType?>> save(
            [FromForm] AnnualLeaveType entity)
        {
            int userId = GetCurrentUserId();
            if (userId <= 0)
            {
                return Unauthorized();
            }

            BLLActions.AnnualLeaveType bllAnnualLeaveType =
                new BLLActions.AnnualLeaveType(_configuration, _env);
            return Ok(entity.Id == 0
                ? await bllAnnualLeaveType.Add(entity, userId)
                : await bllAnnualLeaveType.Update(entity, userId));
        }

        [HttpPost("delete")]
        public ActionResult<int> delete([FromForm] int id)
        {
            BLLActions.AnnualLeaveType bllAnnualLeaveType =
                new BLLActions.AnnualLeaveType(_configuration, _env);
            if (bllAnnualLeaveType.GetByID(id) == null)
            {
                return Ok(0);
            }

            bllAnnualLeaveType.Delete(id);
            return Ok(1);
        }

        private int GetCurrentUserId()
        {
            string? value =
                User.FindFirst("userId")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                User.FindFirst("sub")?.Value;
            return int.TryParse(value, out int userId) ? userId : 0;
        }
    }
}
