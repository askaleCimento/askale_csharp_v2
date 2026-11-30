using AskalePortal.BLL;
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
    public class EArsivFaturaYetkilerController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;

        public EArsivFaturaYetkilerController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region saveTotal 
        [HttpPost("saveTotal")]
        // Flutter: earsiv_fatura_yetkiler_create → ROLE_85_ADD, _edit → ROLE_85_EDIT
        [RequireAnyPermission(AppModule.EARSIV, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<string>> saveTotal([FromForm] int selectedUserId,
            [FromForm] List<int> selectedCompanyIds)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.EArsivFaturaYetkiler bllEArsivFaturaYetkiler = new BLLActions.EArsivFaturaYetkiler(_configuration, _env, _mapper);
            string deger = await bllEArsivFaturaYetkiler.saveTotal(userId, selectedUserId, selectedCompanyIds);
            return Ok(deger);
        }
        #endregion

        #region listDtoByEnabled 
        [HttpPost("listDtoByEnabled")]
        // Flutter: EArsivFaturaYetkilerListRequested only in earsiv_fatura_yetkiler_list.dart (:41, :74, :149, :190); list body requires ROLE_85_SEE_LOGS (:64); page rea
        [RequirePermission(AppModule.EARSIV, Permission.SEE_LOGS)]
        public ActionResult<List<EArsivFaturaYetkilerResponseDto>> listDtoByEnabled()
        {
            BLLActions.EArsivFaturaYetkiler bllEArsivFaturaYetkiler = new BLLActions.EArsivFaturaYetkiler(_configuration, _env, _mapper);
            List<EArsivFaturaYetkilerResponseDto> liste = bllEArsivFaturaYetkiler.listDtoByEnabled(true);
            return Ok(liste);
        }
        #endregion

        #region deletebyuserid 
        [HttpPost("deletebyuserid")]
        // Hedef kullanıcının tüm e-Arşiv yetkilerini kaldırır.
        // Flutter: earsiv_fatura_yetkiler_list sil butonu → ROLE_85_DELETE
        [RequirePermission(AppModule.EARSIV, Permission.DELETE)]
        public async Task<ActionResult<int>> deletebyuserid([FromForm] int userId)
        {
            BLLActions.EArsivFaturaYetkiler bllEArsivFaturaYetkiler = new BLLActions.EArsivFaturaYetkiler(_configuration, _env, _mapper);
            int deger =await bllEArsivFaturaYetkiler.deletebyuserid(userId);
            return Ok(deger);
        }
        #endregion

        #region getByUserId 
        [HttpPost("getByUserId")]
        // Flutter: earsiv_fatura_yetkiler_edit → ROLE_85_EDIT
        [RequirePermission(AppModule.EARSIV, Permission.EDIT)]
        public ActionResult<EArsivFaturaYetkilerResponseDto> getByUserId([FromForm] int userId)
        {
            BLLActions.EArsivFaturaYetkiler bllEArsivFaturaYetkiler = new BLLActions.EArsivFaturaYetkiler(_configuration, _env, _mapper);
            EArsivFaturaYetkilerResponseDto dto = bllEArsivFaturaYetkiler.getByUserId(userId);
            return Ok(dto);
        }
        #endregion

    }
}
