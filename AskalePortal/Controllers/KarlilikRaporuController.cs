using AutoMapper;
using AskalePortal.BLL;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.ResponseModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KarlilikRaporuController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public KarlilikRaporuController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }

        [HttpPost("getKarlilikRaporList")]
        public ActionResult<List<KarlilikRaporuListDto>> GetKarlilikRaporList(
            [FromForm] KarlilikRaporuRequestDto request)
        {
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                int.TryParse(identity.FindFirst("userId")?.Value, out userId);
            }

            BLLActions.KarlilikRaporu bllKarlilikRaporu =
                new(_configuration, _env, _mapper);

            return Ok(bllKarlilikRaporu.GetKarlilikRaporuList(request, userId));
        }
    }
}
