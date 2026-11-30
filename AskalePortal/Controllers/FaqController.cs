using AskalePortal.Constants;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseParams;
using AskalePortal.Data.Functions;
using AskalePortal.Data.ResponseModels;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using NuGet.Protocol;
using System.Security.Claims;
using AskalePortal.BLL;
using AutoMapper;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class FaqController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public FaqController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }



        #region Save
        [HttpPost("save")]
        // Flutter: faq/save (faq_repository_impl.dart:44) only via FaqBloc SaveUploadEvent<Faq> (faq_bloc.dart:37), dispatched only in faq_add.dart:131 (build gated :59
        [RequireAnyPermission(AppModule.FAQS, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<FaqSaveDto?>> save([FromForm] FaqSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.Faqs bllFaq = new BLLActions.Faqs(_configuration, _env);

                if (entity?.id != null)
                {

                    entity.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllFaq.Update(_mapper.Map<Faq>(entity));

                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId == 0 ? null : userId; ;
                    entity.enabled = true;
                    var saveData = await bllFaq.Add(_mapper.Map<Faq>(entity));
                    return Ok(saveData);
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: DeleteRequested<Faq> only in faq_list.dart:365 (_showDelete), called only from delete button visible faq_list.dart:311 FAQS_DELETE; route faq_reposito
        [RequirePermission(AppModule.FAQS, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.Faqs bllFaq = new BLLActions.Faqs(_configuration, _env);
                bllFaq.Delete(id);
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
        // Flutter: faq/getById (faq_repository_impl.dart:31) only via FaqBloc ClassByIDEvent<Faq> handler (faq_bloc.dart:91); ClassByIDEvent<Faq> dispatched only at faq_
        [RequirePermission(AppModule.FAQS, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.Faqs bllFaq = new BLLActions.Faqs(_configuration, _env);

            Faq? faq = bllFaq.GetByID(id);
            if (faq == null)
            {
                return NotFound();
            }
            return Ok(faq);


        }
        #endregion


        #region getAll
        [HttpPost("getAll")]

        public ActionResult<object> getAll()
        {
            BLLActions.Faqs bllFaq = new BLLActions.Faqs(_configuration, _env);

            List<Faq>? listFaq = bllFaq.GetAll();
            return Ok(listFaq);

        }
        #endregion

        #region getAllFilter
        [HttpPost("getAllFilter")]
        // Flutter: faq/getAllFilter (faq_repository_impl.dart:81) only via ListFilterRequested<Faq> in faq_list.dart:62,97,190,234. faq list page reached from faq_page.d
        [RequireAnyPermission(AppModule.FAQS, Permission.SEE, Permission.ADD, Permission.EDIT)]

        public ActionResult<object> getAllFilter([FromForm] FilterParam<HelpDeskStatusListDtoParameter> filterParam)
        {
            BLLActions.Faqs bllFaq = new BLLActions.Faqs(_configuration, _env);

            List<Faq>? listFaq = bllFaq.GetAllFilter(filterParam);
            return Ok(listFaq);

        }
        #endregion

        #region upload
        [HttpPost]
        [Route("upload")]
        // Flutter: NOTE: action uses [HttpPost] (line 139) + [Route("upload")] (line 140); place attribute above line 139. faq/upload only in faq_bloc.dart:73 (SaveUploa
        [RequireAnyPermission(AppModule.FAQS, Permission.ADD, Permission.EDIT)]
        [RequestFormLimits(ValueLengthLimit = int.MaxValue, MultipartBodyLengthLimit = int.MaxValue)]
        public async Task<ActionResult> upload()
        {
            IFormFileCollection files = Request.Form.Files;
            int targetId = int.Parse(Request.Form["targetId"].ToString());
            long size = files.Sum(f => f.Length);

            foreach (var formFile in files)
            {
                if (formFile.Length > 0)
                {

                    string? filePath = Path.Combine(_env.IsDevelopment() ? _configuration["FilePath:local"]! : _env.IsProduction() ? _configuration["FilePath:server"]! :
                        _configuration["FilePath:test"]!, "documents\\");
                    if (filePath == null)
                    {

                    }
                    else
                    {
                        string fileName = Path.GetFileNameWithoutExtension(formFile.FileName) + "-" + DateTimeOffset.Now.ToUnixTimeSeconds() + Path.GetExtension(formFile.FileName);

                        string fileFull = Path.Combine(filePath, fileName);
                        using (var stream = System.IO.File.Create(fileFull))
                        {
                            await formFile.CopyToAsync(stream);
                        }
                        int userId = 0;
                        if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                        {
                            userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                        }
                        BLLActions.AttachedFiles bllAttachedFiles = new BLLActions.AttachedFiles(_configuration, _env);

                        AttachedFile f = new AttachedFile();
                        f.moduleId = (int)CommonConstants.MODULES.FAQS;
                        f.enabled = true;
                        f.targetId = targetId;
                        f.filePath = filePath;
                        f.createdUserId = userId;
                        f.createdDate = DateTime.Now;
                        f.title = fileName;
                        await bllAttachedFiles.Add(f);

                    }

                }

            }

            return Ok(new { count = 1, size });

        }
        #endregion

        #region downloadPictureAll

        [HttpPost("downloadPictureAll")]
        public ActionResult<List<IntegerAndResponseByteArrayDto>> downloadPictureAll(
            [FromForm] int targetId,
            [FromForm] int moduleId)
        {
            List<IntegerAndResponseByteArrayDto> usersPictureDtos = new();

            BLLActions.AttachedFiles bllAttachedFiles =
                new BLLActions.AttachedFiles(_configuration, _env);

            List<AttachedFile> attachedFiles =
                bllAttachedFiles.getByModuleIdAndTargetId(moduleId, targetId);

            string baseFilePath =
                _env.IsDevelopment()
                    ? _configuration["FilePath:local"]!
                    : _env.IsProduction()
                        ? _configuration["FilePath:server"]!
                        : _configuration["FilePath:test"]!;

            string directoryName =
                Path.Combine(baseFilePath, "documents") +
                Path.DirectorySeparatorChar;

            foreach (AttachedFile attachedFile in attachedFiles)
            {
                string? filename = attachedFile.title;

                if (string.IsNullOrWhiteSpace(filename))
                {
                    return Ok(null);
                }

                IntegerAndResponseByteArrayDto dto = new()
                {
                    userId = attachedFile.Id
                };

                ResponseByteArray response =
                    FileConverter.convertByte(
                        directoryName,
                        filename,
                        filename);

                dto.responseByteArray = response;

                usersPictureDtos.Add(dto);
            }

            return Ok(usersPictureDtos);
        }

        #endregion

        #region downloadPictureAllModuleId
        [HttpPost("downloadPictureAllModuleId")]
        public ActionResult<List<IntegerAndResponseByteArrayDto>> downloadPictureAllModuleId([FromForm] int moduleId)
        {
            List<IntegerAndResponseByteArrayDto> usersPictureDtos = [];
            BLLActions.AttachedFiles bllAttachedFiles = new BLLActions.AttachedFiles(_configuration, _env);
            List<AttachedFile> attachedFiles = bllAttachedFiles.GetByModuleID(moduleId);

            foreach (AttachedFile attachedFile in attachedFiles)
            {
                IntegerAndResponseByteArrayDto dto = new IntegerAndResponseByteArrayDto();
                dto.userId = (attachedFile.targetId);

                string filename = attachedFile.filePath;
                if (filename.Equals(null))
                {
                    return Ok(null);
                }
                string? filePath = Path.Combine(_env.IsDevelopment() ? _configuration["FilePath:local"]! : _env.IsProduction() ?
                 _configuration["FilePath:server"]! : _configuration["FilePath:test"]!, "documents\\");

                ResponseByteArray responseByteArray = FileConverter.convertByte(filePath, attachedFile.title, attachedFile.title);
                dto.responseByteArray = responseByteArray;


                usersPictureDtos.Add(dto);
            }

            return Ok(usersPictureDtos);
        }
        #endregion

        #region download
        [HttpPost("download")]
        // Flutter: faq/download (faq_repository_impl.dart:165, downloadFile) only called at faq_bloc.dart:136, inside the ClassByIDEvent<Faq> handler's attached-file ope
        [RequirePermission(AppModule.FAQS, Permission.EDIT)]
        public ActionResult<ResponseByteArray> download([FromForm] string file)
        {

            string? filePath = Path.Combine(_env.IsDevelopment() ? _configuration["FilePath:local"]! : _env.IsProduction() ?
                   _configuration["FilePath:server"]! : _configuration["FilePath:test"]!, "documents\\");

            ResponseByteArray responseByteArray = FileConverter.convertByte(filePath, file, file);

            return Ok(responseByteArray);

        }
        #endregion

        #region filterPageable
        [HttpPost("filterPageable")]

        public ActionResult<object> filterPageableDto([FromForm] FilterPageParam<UserFilterDtoRequest> filterPageParam)
        {

            BLLActions.Faqs bllFaqs = new BLLActions.Faqs(_configuration, _env);
            PageReturn<Faq>? liste = bllFaqs.FilterPageableDto(filterPageParam);
            return Ok(liste);
        }
        #endregion
    }
}
