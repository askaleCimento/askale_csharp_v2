using AskalePortal.BLL;
using AskalePortal.Data.Contracts.Detached;
using AskalePortal.Data.Functions;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using Newtonsoft.Json.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using static AskalePortal.BLL.BLLActions;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ISGAksiyonTableController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;

        public ISGAksiyonTableController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }

        private int GetLoggedUserId()
        {
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity &&
                int.TryParse(claimsIdentity.FindFirst("userId")?.Value, out int userId))
            {
                return userId;
            }

            throw new UnauthorizedAccessException("Giriş yapan kullanıcı bilgisi bulunamadı.");
        }
        #region approvalCount
        [HttpPost("approvalCount")]
        public ActionResult<int> approvalCount()
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan

            BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLLActions.ISGAksiyonTable(_configuration, _env,_mapper);
            int count = bllISGAksiyonTable.approvalCount(userId);
            return Ok(count);
        }
        #endregion


        #region Save
        [HttpPost("save")]

        public async Task<ActionResult<ISGAksiyonTableSaveDto>> save([FromForm] ISGAksiyonTableSaveDto entity)
        {

            if (entity != null)
            {
                int userId = GetLoggedUserId();
                BLL.BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLL.BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);
                ISGAksiyonTableSaveDto saveDto = await bllISGAksiyonTable.save(entity, userId);
                return Ok(saveDto);
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: DeleteRequested<ISGAksiyonTable> only at ohs_action_list_sections_1.dart:198 (_showDelete), called only from ohs_action_list_sections_2.dart:399 insid
        [RequirePermission(AppModule.ISGAKSIYON, Permission.EDIT)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLL.BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLL.BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);
                if (bllISGAksiyonTable.GetByIDAll(id) == null)
                {
                    return Ok(0);
                }

                bllISGAksiyonTable.Delete(id);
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
        // Flutter: ClassByIDEvent<ISGAksiyonTable> (isg_aksiyon_table_bloc.dart:53 -> repository.getById) dispatched only from ohs_action_edit.dart:96 inside ROLE_69_EDI
        [RequirePermission(AppModule.ISGAKSIYON, Permission.EDIT)]

        public ActionResult<ISGAksiyonTableSaveDto> getById([FromForm] int id)
        {
            BLL.BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLL.BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);

            ISGAksiyonTableSaveDto? isgAksiyonTable = _mapper.Map<ISGAksiyonTableSaveDto>(bllISGAksiyonTable.GetByIDAll(id));
            if (isgAksiyonTable == null)
            {
                return NotFound();
            }
            return Ok(isgAksiyonTable);


        }
        #endregion


        #region getAll
        [HttpPost("getAll")]

        public ActionResult<List<ISGAksiyonTableSaveDto>> getAll()
        {
            BLL.BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLL.BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);

            List<Data.Models.ISGAksiyonTable> listISGAksiyonTable = bllISGAksiyonTable.GetAll();
            return Ok(_mapper.Map<List<ISGAksiyonTableSaveDto>>(listISGAksiyonTable));

        }
        #endregion

        #region listByFilter
        [HttpPost("listByFilter")]
        public ActionResult<PageReturn<ISGAksiyonTableDto>> listByFilter([FromForm] FilterPageParam<IsgAksiyonTablePageableListParameter> filterPageParam)
        {
            BLL.BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLL.BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);
            PageReturn<ISGAksiyonTableDto> page = bllISGAksiyonTable.listByPageable(filterPageParam, GetLoggedUserId());
            return Ok(page);
        }
        #endregion

        #region listFilter
        [HttpPost("listFilter")]
        public ActionResult<List<ISGAksiyonTableDto>> listFilter([FromForm] FilterParam<IsgAksiyonTablePageableListParameter> filterParam)
        {
            BLL.BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLL.BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);

            List<ISGAksiyonTableDto> dto = bllISGAksiyonTable.listFilter(filterParam, GetLoggedUserId());
            return Ok(dto);
        }
        #endregion

        #region deleteFile
        [HttpPost("deleteFile")]
        // Flutter: DeleteFileEvent only dispatched from the existing-file onPress closure built in the ClassByIDEvent handler (isg_aksiyon_table_bloc.dart:146), i.e. onl
        [RequirePermission(AppModule.ISGAKSIYON, Permission.EDIT)]
        public async Task<ActionResult<string>> deleteFile([FromForm] int id, [FromForm] string fileName)
        {
            BLL.BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLL.BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);
            string deger = await bllISGAksiyonTable.deleteFile(id, fileName);
            return Ok(deger);
        }
        #endregion

        #region completed
        [HttpPost("completed")]
        // Flutter: repository.completed called by CompletedUploadEvent (bloc.dart:261) dispatched only at ohs_action_list_sections_1.dart:245 (_showComplete), invoked on
        [RequirePermission(AppModule.ISGAKSIYON, Permission.EDIT)]
        public async Task<ActionResult<string>> completed([FromForm] int id)
        {
            BLL.BLLActions.ISGAksiyonTable bllISGAksiyonTable = new BLL.BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);
            string deger = await bllISGAksiyonTable.completed(id);
            return Ok(deger);
        }
        #endregion

        #region download
        [HttpPost("download")]
        public ActionResult<ResponseByteArray> download([FromForm] string file)
        {

            if (file.Equals(""))
            {
                return Ok(null);
            }
            string? filePath = Path.Combine(_env.IsDevelopment() ? _configuration["FilePath:local"]! : _env.IsProduction() ?
                   _configuration["FilePath:server"]! : _configuration["FilePath:test"]!, "documents\\ISG\\");

            ResponseByteArray responseByteArray = FileConverter.convertByte(filePath, file, file);

            return Ok(responseByteArray);

        }
        #endregion

        #region showPdf
        [HttpPost("showPdf")]
        // Flutter: repository.showPdf only via customDownloadPdf (ohs_action_report.dart:503), called from the 'report2' button in _ustmenu (:491), which is rendered onl
        [RequirePermission(AppModule.ISGAKSIYONTAKIP, Permission.SEE_LOGS)]
        public ActionResult<ResponseByteArray> showPdf(
            [FromForm] int? idParam,
            [FromForm] int? companyParam,
            [FromForm] int? uygunsuzlukKaynagiParam,
            [FromForm] int? birimParam,
            [FromForm] bool? bittimiParam,
            [FromForm] string? baslangicTarihiParam,
            [FromForm] string? bitisTarihiParam)
        {
            try
            {
                BLLActions.ISGAksiyonReport report =
                    new BLLActions.ISGAksiyonReport(_configuration, _env);

                return Ok(report.CreatePdf(
                    idParam,
                    companyParam,
                    uygunsuzlukKaynagiParam,
                    birimParam,
                    bittimiParam,
                    baslangicTarihiParam,
                    bitisTarihiParam));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
            catch (FileNotFoundException exception)
            {
                return Problem(
                    detail: exception.Message,
                    title: "İSG aksiyon takip raporu bulunamadı.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }
        #endregion

        #region upload

        [HttpPost]
        [Route("upload")]
        [Consumes("multipart/form-data")]
        [Produces("application/json")]
        [RequestFormLimits(
            ValueLengthLimit = int.MaxValue,
            MultipartBodyLengthLimit = int.MaxValue)]
        public async Task<ActionResult> Upload(
            [FromForm] IFormFile[] file,
            [FromForm] int targetId)
        {
            if (targetId <= 0)
            {
                return BadRequest("targetId geçersiz veya boş.");
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest("Yüklenecek dosya bulunamadı.");
            }

            // Projenizdeki ISG aksiyon BLL sınıfının ismine göre düzenleyin.
            BLLActions.ISGAksiyonTable bllISGAksiyon =
                new BLLActions.ISGAksiyonTable(_configuration, _env, _mapper);

            Data.Models.ISGAksiyonTable? isgAksiyonTable =
                bllISGAksiyon.GetByID(targetId);

            if (isgAksiyonTable == null)
            {
                return NotFound($"İSG aksiyon kaydı bulunamadı. Id: {targetId}");
            }

            string? basePath = _env.IsDevelopment()
                ? _configuration["FilePath:local"]
                : _env.IsProduction()
                    ? _configuration["FilePath:server"]
                    : _configuration["FilePath:test"];

            if (string.IsNullOrWhiteSpace(basePath))
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Dosya kayıt yolu tanımlanmamış.");
            }

            string directoryPath = Path.Combine(
                basePath,
                "documents",
                "ISG");

            Directory.CreateDirectory(directoryPath);

            List<string> uploadedFileNames = new();

            foreach (IFormFile formFile in file)
            {
                if (formFile == null || formFile.Length <= 0)
                {
                    continue;
                }

                // Kullanıcı tarafından gönderilen klasör bilgisini temizler.
                string originalFileName =
                    Path.GetFileName(formFile.FileName);

                string nameWithoutExtension =
                    Path.GetFileNameWithoutExtension(originalFileName);

                string extension =
                    Path.GetExtension(originalFileName);

                if (string.IsNullOrWhiteSpace(nameWithoutExtension))
                {
                    nameWithoutExtension = "file";
                }

                // Java kodundaki 25 karakter sınırı.
                if (nameWithoutExtension.Length > 25)
                {
                    nameWithoutExtension =
                        nameWithoutExtension.Substring(0, 25);
                }

                // Milisaniye eklenmesi aynı saniyede yüklenen dosyaların
                // birbirinin üzerine yazılma ihtimalini azaltır.
                string datePart =
                    DateTime.Now.ToString("yyyyMMddHHmmssfff");

                string newFileName =
                    $"{nameWithoutExtension}-{datePart}{extension}";

                string fileFullPath =
                    Path.Combine(directoryPath, newFileName);

                await using FileStream stream =
                    new FileStream(
                        fileFullPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None);

                await formFile.CopyToAsync(stream);

                uploadedFileNames.Add(newFileName);
            }

            if (uploadedFileNames.Count == 0)
            {
                return BadRequest("Geçerli bir dosya yüklenemedi.");
            }

            // Java kodundaki dosya1$dosya2$dosya3 yapısı.
            string fileNames =
                string.Join("$", uploadedFileNames);

            isgAksiyonTable.fileOnceki = fileNames;
            isgAksiyonTable.updatedDate = DateTime.Now;
            isgAksiyonTable.updatedUserId = GetLoggedUserId();

            // Projenizdeki metoda göre Save/Update çağrısını uyarlayın.
            await bllISGAksiyon.Update(isgAksiyonTable);

            return Ok(new
            {
                count = uploadedFileNames.Count,
                fileNames
            });
        }

        #endregion

        #region uploadcomplete

        [HttpPost]
        [Route("uploadcomplete")]
        // Flutter: Route is [HttpPost] at line 367 + [Route("uploadcomplete")] at line 368. 'isgaksiyontable/uploadcomplete' only in isg_aksiyon_table_bloc.dart:298 (Com
        [RequirePermission(AppModule.ISGAKSIYON, Permission.EDIT)]
        [Consumes("multipart/form-data")]
        [Produces("application/json")]
        [RequestFormLimits(
            ValueLengthLimit = int.MaxValue,
            MultipartBodyLengthLimit = int.MaxValue)]
        public async Task<ActionResult> UploadComplete(
            [FromForm] IFormFile[] file,
            [FromForm] int targetId)
        {
            if (targetId <= 0)
            {
                return BadRequest("targetId geçersiz veya boş.");
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest("Yüklenecek dosya bulunamadı.");
            }

            BLLActions.ISGAksiyonTable bllISGAksiyon =
                new BLLActions.ISGAksiyonTable(
                    _configuration,
                    _env, _mapper
                    );

            Data.Models.ISGAksiyonTable? isgAksiyonTable =
                bllISGAksiyon.GetByID(targetId);

            if (isgAksiyonTable == null)
            {
                return NotFound(
                    $"İSG aksiyon kaydı bulunamadı. Id: {targetId}");
            }

            string? basePath = _env.IsDevelopment()
                ? _configuration["FilePath:local"]
                : _env.IsProduction()
                    ? _configuration["FilePath:server"]
                    : _configuration["FilePath:test"];

            if (string.IsNullOrWhiteSpace(basePath))
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Dosya kayıt yolu tanımlanmamış.");
            }

            string directoryPath = Path.Combine(
                basePath,
                "documents",
                "ISG");

            Directory.CreateDirectory(directoryPath);

            List<string> uploadedFileNames = new();

            foreach (IFormFile formFile in file)
            {
                if (formFile == null || formFile.Length <= 0)
                {
                    continue;
                }

                string originalFileName =
                    Path.GetFileName(formFile.FileName);

                string nameWithoutExtension =
                    Path.GetFileNameWithoutExtension(originalFileName);

                string extension =
                    Path.GetExtension(originalFileName);

                if (string.IsNullOrWhiteSpace(nameWithoutExtension))
                {
                    nameWithoutExtension = "file";
                }

                // Java kodundaki 25 karakter sınırı.
                if (nameWithoutExtension.Length > 25)
                {
                    nameWithoutExtension =
                        nameWithoutExtension.Substring(0, 25);
                }

                string datePart =
                    DateTime.Now.ToString("yyyyMMddHHmmssfff");

                string newFileName =
                    $"{nameWithoutExtension}-{datePart}{extension}";

                string fileFullPath =
                    Path.Combine(directoryPath, newFileName);

                await using FileStream stream =
                    new FileStream(
                        fileFullPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None);

                await formFile.CopyToAsync(stream);

                uploadedFileNames.Add(newFileName);
            }

            if (uploadedFileNames.Count == 0)
            {
                return BadRequest("Geçerli bir dosya yüklenemedi.");
            }

            // dosya1$dosya2$dosya3 formatında kaydeder.
            string fileNames =
                string.Join("$", uploadedFileNames);

            isgAksiyonTable.fileSonraki = fileNames;
            isgAksiyonTable.updatedDate = DateTime.Now;
            isgAksiyonTable.updatedUserId = GetLoggedUserId();

            await bllISGAksiyon.Update(isgAksiyonTable);

            return Ok(new
            {
                count = uploadedFileNames.Count,
                fileNames
            });
        }

        #endregion




    }
}
