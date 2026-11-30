#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComingDocumentTypeController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        public ComingDocumentTypeController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region getAll
        [HttpPost("getAll")]
        public ActionResult<object> getAll()
        {
            BLLActions.IncomingDocumentTypes bllIncomingDocumentTypes = new BLLActions.IncomingDocumentTypes(_configuration, _env);

            List<IncomingDocumentType>? list = (bllIncomingDocumentTypes.GetAll());

            return Ok(list);
        }
        #endregion



        #region filterByPageable
        [HttpPost("filterByPageable")]
        // Flutter: lib/features/coming_documents/presentation/pages/ComingDocumentType/coming_document_type_list.dart:240 builder returns NoAuthoritiesWidget unless ROLE
        [RequirePermission(AppModule.INCOMING_DOCUMENT_TYPES, Permission.SEE)]
        public ActionResult<PageReturn<ComingDocumentTypeDto>> filterPageable([FromForm] FilterPageParam<PressAnnouncementDtoParameter> filterPageParam)
        {
            BLLActions.IncomingDocumentTypes bllIncomingDocumentTypes = new BLLActions.IncomingDocumentTypes(_configuration, _env);
            PageReturn<ComingDocumentTypeDto> dto = bllIncomingDocumentTypes.listByPageable(filterPageParam);
            return Ok(dto);
        }
        #endregion

        #region getById
        [HttpPost("getById")]
        // Flutter: lib/features/coming_documents/presentation/pages/ComingDocumentType/coming_document_type_edit.dart:148 returns NoAuthoritiesWidget unless ROLE_31_EDIT
        [RequirePermission(AppModule.INCOMING_DOCUMENT_TYPES, Permission.EDIT)]
        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.IncomingDocumentTypes bllIncomingDocumentTypes = new BLLActions.IncomingDocumentTypes(_configuration, _env);

            IncomingDocumentType? incomingDocument = (bllIncomingDocumentTypes.GetByID(id));

            return Ok(incomingDocument);
        }
        #endregion

        #region delete 
        [HttpPost("delete")]
        // Flutter: lib/features/coming_documents/presentation/pages/ComingDocumentType/coming_document_type_list.dart:598 delete button visible only with ROLE_31_DELETE
        [RequirePermission(AppModule.INCOMING_DOCUMENT_TYPES, Permission.DELETE)]
        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.IncomingDocumentTypes bllIncomingDocumentTypes = new BLLActions.IncomingDocumentTypes(_configuration, _env);
                bllIncomingDocumentTypes.Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }

        }
        #endregion

        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested<IncomingDocumentType> only in coming_document_type_create.dart:76 (page guarded by ROLE_31_ADD at :91) and coming_document_type_edit.dar
        [RequireAnyPermission(AppModule.INCOMING_DOCUMENT_TYPES, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<IncomingDocumentTypeSaveDto?>> save([FromForm] IncomingDocumentTypeSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.IncomingDocumentTypes bllIncomingDocumentTypes = new BLLActions.IncomingDocumentTypes(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllIncomingDocumentTypes.Update(_mapper.Map<Data.Models.IncomingDocumentType>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId;
                    entity.enabled = true;
                    await bllIncomingDocumentTypes.Add(_mapper.Map<Data.Models.IncomingDocumentType>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion

    }

}
