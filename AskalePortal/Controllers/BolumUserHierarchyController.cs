using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BolumUserHierarchyController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public BolumUserHierarchyController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region getbyuserId
        [HttpPost("getbyuserId")]
        public ActionResult<object> getbyuserId()
        {
            BLLActions.CeoTable bllCeoTable = new BLLActions.CeoTable(_configuration, _env);
            Data.Models.CeoTable? ceoTable = bllCeoTable.GetByID(1);
            BLLActions.BolumUserHierarchyTable bllBolumUserHierarchyTable = new BLLActions.BolumUserHierarchyTable(_configuration, _env);
            List<BolumUserHierarchyTable> list = [];
            if (ceoTable != null)
            {
                list = bllBolumUserHierarchyTable.GetByUserId(ceoTable!.userId);
            }

            return Ok(list);
        }
        #endregion
       
        #region getbymanagerid
        [HttpPost("getbymanagerid")]
        public ActionResult<object> getbymanagerid([FromForm] int managerId)
        {
            BLLActions.BolumUserHierarchyTable bllBolumUserHierarchyTable = new BLLActions.BolumUserHierarchyTable(_configuration, _env);
            List<BolumUserHierarchyTable> liste = bllBolumUserHierarchyTable.getbymanagerid(true, managerId);
            return Ok(liste);
        }
        #endregion

        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested<BolumUserHierarchyTable> is dispatched only from internal_correspondence/hierarchy_admin_create.dart:165 and hierarchy_admin_edit.dart:2
        [RequirePermission(AppModule.DAHILIYAZISMA, Permission.SEE_LOGS)]
        public async Task<ActionResult<object>> save([FromForm] BolumUserHierarchyTableSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.BolumUserHierarchyTable bllBolumUserHierarchyTable = new BLLActions.BolumUserHierarchyTable(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllBolumUserHierarchyTable.Update(_mapper.Map<BolumUserHierarchyTable>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId == 0 ? null : userId; ;
                    entity.enabled = true;
                    await bllBolumUserHierarchyTable.Add(_mapper.Map<BolumUserHierarchyTable>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion

        #region getAll
        [HttpPost("getAll")]
        // Flutter: ListRequested<BolumUserHierarchyTable> is dispatched only from hierarchy_admin_list.dart (:54, :89), which is gated by DAHILIYAZISMA_SEE_LOGS (:69). T
        [RequirePermission(AppModule.DAHILIYAZISMA, Permission.SEE_LOGS)]
        public ActionResult<object> getAll()
        {
            BLLActions.BolumUserHierarchyTable bllBolumUserHierarchyTable = new BLLActions.BolumUserHierarchyTable(_configuration, _env);

            List<BolumUserHierarchyTable>? listBolumUserHierarchyTable = bllBolumUserHierarchyTable.GetAll().OrderByDescending(u => u.Id).ToList();
            return Ok(listBolumUserHierarchyTable);

        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: DeleteRequested<BolumUserHierarchyTable> is dispatched only from hierarchy_admin_list.dart:389, which is gated by DAHILIYAZISMA_SEE_LOGS (:69).
        [RequirePermission(AppModule.DAHILIYAZISMA, Permission.SEE_LOGS)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.BolumUserHierarchyTable bllBolumUserHierarchyTable = new BLLActions.BolumUserHierarchyTable(_configuration, _env);
                bllBolumUserHierarchyTable.Delete(id);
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
        // Flutter: GetByIdRequested on BolumUserHierarchyBloc is dispatched only from hierarchy_admin_edit.dart:43. That page is reached only from the edit icon in the S
        [RequirePermission(AppModule.DAHILIYAZISMA, Permission.SEE_LOGS)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.BolumUserHierarchyTable bllBolumUserHierarchyTable = new BLLActions.BolumUserHierarchyTable(_configuration, _env);

            BolumUserHierarchyTable? bolumUserHierarchyTable = bllBolumUserHierarchyTable.GetByID(id);
            if (bolumUserHierarchyTable == null)
            {
                return NotFound();
            }
            return Ok(bolumUserHierarchyTable);


        }
        #endregion



    }
}
