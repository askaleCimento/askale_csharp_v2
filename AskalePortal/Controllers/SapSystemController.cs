#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.Data.Contracts.Detached;
﻿using AskalePortal.BLL;
using AskalePortal.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Flutter: side_menu → AppAccess.hasModule(MODULES.AYARLAR)
    [RequireModule(AppModule.AYARLAR)]
    public class SapSystemController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        public SapSystemController(IConfiguration configuration, IWebHostEnvironment env)
        {

            _env = env;
            _configuration = configuration;
        }

        [HttpGet("getSystem")]

        public ActionResult<object> getSystem()
        {
            BLLActions.Configs bllCongfigs = new BLLActions.Configs(_configuration, _env);

            return bllCongfigs.GetFirst();
        }

        [HttpPost("save")]
        // Flutter: system_config.dart → AppAccess.has('ROLE_${MODULES.AYARLAR.value}_EDIT')
        [RequirePermission(AppModule.AYARLAR, Permission.EDIT)]
        public async Task<ActionResult<object>> save([FromForm] ConfigDto request)
        {
            int userId = User.GetUserId();
            Config config = request.ToEntity<Config>();
            BLLActions.Configs bllCongfigs = new BLLActions.Configs(_configuration, _env);

            return await bllCongfigs.save(config, userId);
        }
    }
}
