using AskalePortal.BLL;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ISGAksiyonTakipTableController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public ISGAksiyonTakipTableController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        private int GetLoggedUserId()
        {
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity &&
                int.TryParse(claimsIdentity.FindFirst("userId")?.Value, out int userId) &&
                userId > 0)
            {
                return userId;
            }

            throw new UnauthorizedAccessException("Oturum kullanıcı bilgisi bulunamadı.");
        }

        #region listbyaksiyonid
        [HttpPost("listbyaksiyonid")]
        public ActionResult<List<ISGAksiyonTakipTableSaveDto>> listbyaksiyonid([FromForm] int aksiyonId)
        {
            BLLActions.ISGAksiyonTakipTable bllISGAksiyonTakipTable = new BLLActions.ISGAksiyonTakipTable(_configuration, _env,_mapper);
            List<ISGAksiyonTakipTableSaveDto> liste = bllISGAksiyonTakipTable.listAllByAksiyonIdAndEnabled(aksiyonId, true);
            return Ok(liste);

        }
        #endregion

        #region save
        // Düzenleme ekranı (ohs_action_takip_edit) bu adresi kullanır.
        // Yeni kayıt saveTakip ile açılır; burası sadece mevcut kaydı günceller.
        [HttpPost("save")]
        public async Task<ActionResult<ISGAksiyonTakipTableSaveDto>> save([FromForm] ISGAksiyonTakipTableSaveDto entity)
        {
            if (entity?.id == null)
            {
                return BadRequest();
            }

            BLLActions.ISGAksiyonTakipTable bllISGAksiyonTakipTable = new BLLActions.ISGAksiyonTakipTable(_configuration, _env, _mapper);
            int userId = GetLoggedUserId();
            ISGAksiyonTakipTableSaveDto? saved = await bllISGAksiyonTakipTable.updateTakip(entity, userId);
            if (saved == null)
            {
                return NotFound();
            }
            return Ok(saved);
        }
        #endregion

        #region saveTakip
        [HttpPost("saveTakip")]
        // Flutter: ISGAksiyonTakipSaveRequested only at ohs_action_takip_create.dart:331; that page has no in-page check but is navigated to only from ohs_action_list_se
        [RequirePermission(AppModule.ISGAKSIYONTAKIP, Permission.ADD)]
        public async Task<ActionResult<ISGAksiyonTakipTableSaveDto>> saveTakip([FromForm] ISGAksiyonTakipTableDto isgAksiyonDto)
        {
            BLLActions.ISGAksiyonTakipTable bllISGAksiyonTakipTable = new BLLActions.ISGAksiyonTakipTable(_configuration, _env, _mapper);
            int userId = GetLoggedUserId();
            ISGAksiyonTakipTableSaveDto saved = await bllISGAksiyonTakipTable.saveTakip(isgAksiyonDto.isgAksiyonTakipTable, isgAksiyonDto.sapBildirim, userId);
            return Ok(saved);

        }
        #endregion

        [HttpPost("delete")]
        // Flutter: DeleteRequested<ISGAksiyonTakipTable> only at ohs_action_list_sections_1.dart:390 (_showTalepDelete), invoked only from :607 inside Visibility(ROLE_70
        [RequirePermission(AppModule.ISGAKSIYONTAKIP, Permission.DELETE)]
        public ActionResult<int> delete([FromForm] int id)
        {
            BLLActions.ISGAksiyonTakipTable bllISGAksiyonTakipTable = new BLLActions.ISGAksiyonTakipTable(_configuration, _env, _mapper);
            if (bllISGAksiyonTakipTable.GetByIDAll(id) == null)
            {
                return Ok(0);
            }

            bllISGAksiyonTakipTable.Delete(id);
            return Ok(1);
        }

        [HttpPost("getById")]
        // Flutter: GetByIdRequested<ISGAksiyonTakipTable> only at ohs_action_takip_edit.dart:120; page has no in-page check but is navigated to only from ohs_action_list
        [RequirePermission(AppModule.ISGAKSIYONTAKIP, Permission.EDIT)]
        public ActionResult<ISGAksiyonTakipTableSaveDto?> getById([FromForm] int id)
        {
            BLLActions.ISGAksiyonTakipTable bllISGAksiyonTakipTable = new BLLActions.ISGAksiyonTakipTable(_configuration, _env, _mapper);
            AskalePortal.Data.Models.ISGAksiyonTakipTable? entity = bllISGAksiyonTakipTable.GetByIDAll(id);
            return Ok(_mapper.Map<ISGAksiyonTakipTableSaveDto?>(entity));
        }

        [HttpPost("getAll")]
        public ActionResult<List<ISGAksiyonTakipTableSaveDto>> getAll()
        {
            BLLActions.ISGAksiyonTakipTable bllISGAksiyonTakipTable = new BLLActions.ISGAksiyonTakipTable(_configuration, _env, _mapper);
            List<ISGAksiyonTakipTableSaveDto> list = _mapper.Map<List<ISGAksiyonTakipTableSaveDto>>(bllISGAksiyonTakipTable.GetAll());
            return Ok(list);
        }

    }
}
