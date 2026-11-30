using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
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
    public class IsgGunTableController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public IsgGunTableController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested<ISGGunTable> only at isg_gun_table_add.dart:157 (ROLE_82_ADD at :55) and isg_gun_table_edit.dart:176 (ROLE_82_EDIT at :58).
        [RequireAnyPermission(AppModule.ISGGUNSAYISI, Permission.ADD, Permission.EDIT)]

        public async Task<ActionResult<object>> save([FromForm] ISGGunTableSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLL.BLLActions.ISGGunTable bllISGGunTable = new BLL.BLLActions.ISGGunTable(_configuration, _env,_mapper);

                return await bllISGGunTable.save(entity, userId);
               
            }
            return Ok(null);
        }
        #endregion



        #region delete
        [HttpPost("delete")]
        // Flutter: DeleteRequested<ISGGunTable> only at isg_gun_table_list.dart:493 (_showDelete), invoked only from button visible with ROLE_82_DELETE (:375).
        [RequirePermission(AppModule.ISGGUNSAYISI, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLL.BLLActions.ISGGunTable bllISGGunTable = new BLL.BLLActions.ISGGunTable(_configuration, _env, _mapper);
                bllISGGunTable.Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }

        }
        #endregion

        #region getById
        [HttpPost("getById")]
        // Flutter: GetByIdRequested<ISGGunTable> only at isg_gun_table_edit.dart:62 inside ROLE_82_EDIT branch (:58).
        [RequirePermission(AppModule.ISGGUNSAYISI, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLL.BLLActions.ISGGunTable bllISGGunTable = new BLL.BLLActions.ISGGunTable(_configuration, _env, _mapper);

            ISGGunTable? isgGunTable = bllISGGunTable.GetByID(id);
            if (isgGunTable == null)
            {
                return NotFound();
            }
            return Ok(isgGunTable);


        }
        #endregion


        #region getAll
        [HttpPost("getAll")]

        public ActionResult<object> getAll()
        {
            BLL.BLLActions.ISGGunTable bllISGGunTable = new BLL.BLLActions.ISGGunTable(_configuration, _env, _mapper);

            List<ISGGunTable>? listISGGunTable = bllISGGunTable.GetAll();
            return Ok(listISGGunTable);

        }
        #endregion

        #region getAllFilter
        [HttpPost("getAllFilter")]
        // Flutter: ListFilterRequested<ISGGunTable> only in isg_gun_table_list.dart (:67 initState, :114, :228, :276, :432); list body requires ROLE_82_SEE (:95). Page r
        [RequirePermission(AppModule.ISGGUNSAYISI, Permission.SEE)]
        public ActionResult<List<ISGGunTableSaveDto>> getAllByPage([FromForm] FilterParam<IsgGunTableListParameterDto> filterParam)
        {
            BLL.BLLActions.ISGGunTable bllISGGunTable = new BLL.BLLActions.ISGGunTable(_configuration, _env, _mapper);
            List<ISGGunTableSaveDto> liste = bllISGGunTable.getAllFilter(filterParam);
            return Ok(liste);

        }
        #endregion


        #region getAll
        [HttpPost("numberOfAccidentFreeDays")]
        public ActionResult<List<ISGGunTableGraphDto>> numberOfAccidentFreeDays()
        {
            BLL.BLLActions.ISGGunTable bllISGGunTable = new BLL.BLLActions.ISGGunTable(_configuration, _env, _mapper);

            List<ISGGunTableGraphDto>? listISGGunTable = bllISGGunTable.NumberOfAccidentFreeDays();
            return Ok(listISGGunTable);
        }
        #endregion
    }
}
