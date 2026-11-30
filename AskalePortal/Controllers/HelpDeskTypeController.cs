using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class HelpDeskTypeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public HelpDeskTypeController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }


        #region getById
        [HttpPost("getById")]
        // Flutter: GetByIdRequested<HelpDeskType> only at help_desk_type_edit.dart:45 (inside build gate :44 HELPDESK_TYPE_EDIT); HelpDeskTypeUseCases not used elsewhere
        [RequirePermission(AppModule.HELPDESK_TYPE, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLL.BLLActions.HelpDeskTypes bllHelpDeskTypes = new BLL.BLLActions.HelpDeskTypes(_configuration, _env);

            HelpDeskType? helpDeskType = bllHelpDeskTypes.GetByID(id);
            if (helpDeskType == null)
            {
                return NotFound();
            }
            return Ok(helpDeskType);

        }
        #endregion
        
        #region getAll
        [HttpPost("getAll")]
        public ActionResult<object> getAll()
        {
            BLL.BLLActions.HelpDeskTypes bllHelpDeskType = new BLL.BLLActions.HelpDeskTypes(_configuration, _env);

            List<HelpDeskType>? listHelpDeskType = bllHelpDeskType.GetAll();
            return Ok(listHelpDeskType);

        }
        #endregion

        #region getAllFilter
        [HttpPost("getAllFilter")]
        // Flutter: helpdesktype/getAllFilter (help_desk_type_repository_impl.dart:92) only via ListFilterRequested<HelpDeskType> in help_desk_type_list.dart:65,99,192,23
        [RequireAnyPermission(AppModule.HELPDESK_TYPE, Permission.SEE, Permission.ADD, Permission.EDIT)]
        public ActionResult<object> getAllFilter([FromForm] FilterParam<HelpDeskStatusListDtoParameter> filterParam)
        {
            BLL.BLLActions.HelpDeskTypes bllHelpDeskType = new BLL.BLLActions.HelpDeskTypes(_configuration, _env);

            List<HelpDeskType> listHelpDeskType = bllHelpDeskType.getAllFilter(filterParam);
            return Ok(listHelpDeskType);

        }
        #endregion



        #region Save
        [HttpPost("save")]
        // Flutter: helpdesktype/save (help_desk_type_repository_impl.dart:43) only via SaveRequested<HelpDeskType> at help_desk_type_add.dart:98 (gate :49 HELPDESK_TYPE_
        [RequireAnyPermission(AppModule.HELPDESK_TYPE, Permission.ADD, Permission.EDIT)]

        public async Task<ActionResult<HelpDeskTypeSaveDto?>> save([FromForm] HelpDeskTypeSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.HelpDeskTypes bllHelpDeskTypes= new BLLActions.HelpDeskTypes(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllHelpDeskTypes.Update(_mapper.Map<Data.Models.HelpDeskType>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId;
                    entity.enabled = true;
                    HelpDeskType? type = await bllHelpDeskTypes.Add(_mapper.Map<Data.Models.HelpDeskType>(entity));
                    return Ok(_mapper.Map<HelpDeskType>(type));
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: DeleteRequested<HelpDeskType> only in help_desk_type_list.dart:369 (_showDelete), called only from button :319 visible :315 HELPDESK_TYPE_DELETE
        [RequirePermission(AppModule.HELPDESK_TYPE, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.HelpDeskTypes bllHelpDeskTypes = new BLLActions.HelpDeskTypes(_configuration, _env);
                bllHelpDeskTypes.Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }

        }
        #endregion
    }
}
