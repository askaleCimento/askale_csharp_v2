using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EArsivFaturaController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;

        public EArsivFaturaController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region listMyIncoices 
        [HttpPost("listMyIncoices")]
        // Flutter: EArsivFaturaMyListRequested dispatched only by earsiv_fatura_console.dart:47/:286 and by bloc after EArsivFaturaFinishedEvent; page body requires ROLE
        [RequirePermission(AppModule.EARSIV, Permission.SEE)]
        public ActionResult<List<EArsivFaturaResponseDto>> listMyIncoices()
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.EArsivFatura bllEArsivFatura = new BLLActions.EArsivFatura(_configuration, _env, _mapper);
            List<EArsivFaturaResponseDto> listDto = bllEArsivFatura.listMyIncoices(userId, true, false);
            return Ok(listDto);
        }
        #endregion

        #region save 
        [HttpPost("save")]
        // Flutter: EArsivFaturaSaveRequested only at earsiv_fatura_console.dart:282 (showDialogCompany, opened from grid at :366 inside the ROLE_85_SEE branch :54). No o
        [RequirePermission(AppModule.EARSIV, Permission.SEE)]
        public async Task<ActionResult<EArsivFaturaSaveDto>> saveAsync([FromForm] EArsivFaturaSaveDto entity)
        {
            BLLActions.EArsivFatura bllEArsivFatura = new BLLActions.EArsivFatura(_configuration, _env, _mapper);
            EArsivFaturaSaveDto saveDto = await bllEArsivFatura.save(entity);
            return Ok(saveDto);
        }
        #endregion

        #region finished 
        [HttpPost("finished")]
        // Flutter: EArsivFaturaFinishedEvent only at earsiv_fatura_console.dart:527 (_showTamamlama, opened from grid at :491 inside the ROLE_85_SEE branch :54).
        [RequirePermission(AppModule.EARSIV, Permission.SEE)]
        public async Task<ActionResult<int>> finished([FromForm] string ettn)
        {

            BLLActions.EArsivFatura bllEArsivFatura = new BLLActions.EArsivFatura(_configuration, _env, _mapper);
            int deger =await bllEArsivFatura.finished(ettn);
            return Ok(deger);
        }
        #endregion

        #region listFinishedIncoices 
        [HttpPost("listFinishedIncoices")]
        // Flutter: EArsivFaturaListFinishedEvent only at earsiv_fatura_finished_console.dart:38; page body requires ROLE_85_SEE (:45) and is reached only from earsiv_fat
        [RequirePermission(AppModule.EARSIV, Permission.SEE)]
        public ActionResult<List<EArsivFaturaResponseDto>> listFinishedIncoices()
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.EArsivFatura bllEArsivFatura = new BLLActions.EArsivFatura(_configuration, _env, _mapper);
            List<EArsivFaturaResponseDto> liste = bllEArsivFatura.listMyIncoices(userId, true, true);
            return Ok(liste);
        }
        #endregion

    }
}
