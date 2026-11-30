using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SozlesmeCinsiTableController : ControllerBase
    {
        private readonly IConfiguration _configuration; private readonly IWebHostEnvironment _env;

        public SozlesmeCinsiTableController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }


        [HttpPost("getAll")]
        // Flutter: SozlesmeCinsiTableBloc/ListRequested<SozlesmeCinsiTable> is used only by the contract pages: list (SEE gate :107), create (ADD gate :176), edit (EDIT
        [RequireAnyPermission(AppModule.SOZLESMEGIRIS, Permission.SEE, Permission.ADD, Permission.EDIT)]
        public ActionResult<object> getAll()
        {
            BLLActions.SozlesmeCinsiTable bllSozlesmeCinsiTable = new BLLActions.SozlesmeCinsiTable(_configuration, _env);

            List<SozlesmeCinsiTable> list = bllSozlesmeCinsiTable.GetAll();
            return Ok(list);

        }
    }
}
