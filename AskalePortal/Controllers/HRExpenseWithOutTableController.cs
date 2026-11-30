using AskalePortal.BLL;
using AskalePortal.Data.Functions;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System.Collections.Generic;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HRExpenseWithOutTableController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public HRExpenseWithOutTableController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region getById
        [HttpPost("getById")]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);

            HRExpenseWithOutTable? hrExpenseWithOutTable = bllHRExpenseWithOutTable.GetByID(id);
            if (hrExpenseWithOutTable == null)
            {
                return NotFound();
            }
            return Ok(hrExpenseWithOutTable);


        }
        #endregion

        [HttpPost("delete")]
        public async Task<ActionResult<int>> delete([FromForm] int id)
        {
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable =
                new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            return Ok(await bllHRExpenseWithOutTable.deleteByTemprory(id));
        }

        private int GetLoggedUserId()
        {
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity &&
                int.TryParse(claimsIdentity.FindFirst("userId")?.Value, out int userId))
            {
                return userId;
            }
            return 0;
        }

        #region myList
        [HttpGet("myList/{userId}")]
        public ActionResult<List<HRExpenseWithOutTableSaveDto>> getAllMyList(int userId)
        {
            // Kullanıcı yalnızca kendi listesini görebilir.
            if (userId != GetLoggedUserId())
            {
                return Forbid();
            }
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            return Ok(bllHRExpenseWithOutTable.getAllMyList(userId));
        }
        #endregion

        #region approvalStatusList
        [HttpGet("approvalStatusList/{userId}")]
        public ActionResult<List<HRExpenseWithOutTableSaveDto>> approvalStatusList(int userId)
        {
            // Kullanıcı yalnızca kendi listesini görebilir.
            if (userId != GetLoggedUserId())
            {
                return Forbid();
            }
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            return Ok(bllHRExpenseWithOutTable.approvalStatusList(userId));
        }
        #endregion


        #region approvalCount
        [HttpPost("approvalCount")]
        public ActionResult<int> myApprovalCount()
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);

            int deger = bllHRExpenseWithOutTable.approvalCount(userId);

            return Ok(deger);
        }
        #endregion

        #region save
        [HttpPost("save")]
        public async Task<ActionResult<object>> save([FromForm] HRExpenseWithOutTableSaveDto entity)
        {
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            HRExpenseWithOutTable hrExpenseWithOutTable = await bllHRExpenseWithOutTable.save(entity, userId);

            return Ok(hrExpenseWithOutTable);
        }
        #endregion

        #region getByTripId
        [HttpPost("getByTripId")]
        public ActionResult<object> getByTripId([FromForm] int tripId)
        {
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            List<HRExpenseWithOutTable> liste = bllHRExpenseWithOutTable.listByTripId(tripId);
            return Ok(liste);
        }
        #endregion

        #region myListExpense
        [HttpPost("myListExpense")]

        public ActionResult<List<HRExpenseDto>> myListExpense([FromForm] int tripId)
        {
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            List<HRExpenseDto> dto = bllHRExpenseWithOutTable.mylistExpense(tripId);
            return Ok(dto);
        }
        #endregion

        #region upload
        [HttpPost]
        [Route("upload")]
        [RequestFormLimits(ValueLengthLimit = int.MaxValue, MultipartBodyLengthLimit = int.MaxValue)]
        public async Task<ActionResult> upload()
        {
            IFormFileCollection files = Request.Form.Files;
            string gelenId = Request.Form["id"].ToString();
            if (!int.TryParse(gelenId, out int expenseId))
                return BadRequest("Geçerli bir harcama id değeri gönderilmelidir.");

            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable =
                new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            HRExpenseWithOutTable? hrExpenseWithOutTable =
                bllHRExpenseWithOutTable.GetByID(expenseId);
            if (hrExpenseWithOutTable == null)
                return NotFound();

            long size = files.Sum(f => f.Length);
            string filePath = Path.Combine(
                _env.IsDevelopment()
                    ? _configuration["FilePath:local"]!
                    : _env.IsProduction()
                        ? _configuration["FilePath:server"]!
                        : _configuration["FilePath:test"]!,
                "HrExpenseFiles");
            Directory.CreateDirectory(filePath);

            List<string> uploadedFileNames = new();

            foreach (var formFile in files)
            {
                if (formFile.Length > 0)
                {
                    string fileName =
                        Path.GetFileNameWithoutExtension(formFile.FileName) + "-" +
                        DateTimeOffset.Now.ToUnixTimeMilliseconds() + "-" +
                        Guid.NewGuid().ToString("N") +
                        Path.GetExtension(formFile.FileName);

                    string fileFull = Path.Combine(filePath, fileName);
                    await using (var stream = System.IO.File.Create(fileFull))
                    {
                        await formFile.CopyToAsync(stream);
                    }
                    uploadedFileNames.Add(fileName);
                }
            }

            if (uploadedFileNames.Count > 0)
            {
                // Edit sırasında yeni seçim yapıldıysa eski liste yeni seçimle değiştirilir.
                // Aynı seçimdeki birden fazla dosya virgülle saklanır.
                hrExpenseWithOutTable.fileNames = string.Join(",", uploadedFileNames);
                await bllHRExpenseWithOutTable.Update(hrExpenseWithOutTable);
            }

            return Ok(new { count = uploadedFileNames.Count, size });

        }
        #endregion


        #region download
        [HttpPost("download")]
        public ActionResult<ResponseByteArray> download([FromForm] string file)
        {

            string? filePath = Path.Combine(_env.IsDevelopment() ? _configuration["FilePath:local"]! : _env.IsProduction() ?
                   _configuration["FilePath:server"]! : _configuration["FilePath:test"]!, "HrExpenseFiles\\");

            ResponseByteArray responseByteArray = FileConverter.convertByte(filePath, file, file);

            return Ok(responseByteArray);

        }
        #endregion

        #region showPdf
        [HttpPost("showPdf")]
        public ActionResult<ResponseByteArray> Pdf([FromForm] int tripId)
        {
            if (tripId <= 0)
            {
                return BadRequest("tripId sıfırdan büyük olmalıdır.");
            }

            try
            {
                BLLActions.HRExpenseWithOutReport report =
                    new BLLActions.HRExpenseWithOutReport(_configuration, _env);

                byte[] pdf = report.CreatePdf(tripId);

                return Ok(new ResponseByteArray
                {
                    file = pdf,
                    fileName = $"HarcamaRaporu_{tripId}.pdf",
                    name = "application/pdf"
                });
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(exception.Message);
            }
        }
        #endregion

        #region confirmAll
        [HttpPost("confirmAll")]
        public async Task<ActionResult<int>> confirmAll([FromForm] int tripId)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);

            int donenDeger = await bllHRExpenseWithOutTable.confirmAll(tripId, userId);
            return Ok(donenDeger);
        }
        #endregion

        [HttpPost("rejectAll")]
        public async Task<ActionResult<int>> rejectAll([FromForm] int tripId)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable =
                new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            return Ok(await bllHRExpenseWithOutTable.rejectAll(tripId, userId));
        }

        #region changeLimit
        [HttpPost("changeLimit")]
        public async Task<ActionResult<HRExpenseWithOutTableSaveDto>> changeLimit([FromForm] HRExpenseWithOutTableSaveDto entity)
        {
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            HRExpenseWithOutTableSaveDto save = await bllHRExpenseWithOutTable.changeLimit(entity);
            return Ok(save);
        }
        #endregion

        #region ceoOnayLimitTutari
        [HttpPost("ceoOnayLimitTutari")]
        public async Task<ActionResult<int>> ceoOnayLimitTutari([FromForm] int tripId)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            if (!bllHRExpenseWithOutTable.IsCeoCurrentApprover(tripId, userId))
                return Forbid(); // yalnızca CEO, kendi onayındaki seyahat için
            int deger = await bllHRExpenseWithOutTable.ceoOnayLimitTutari(tripId, userId);
            return Ok(deger);
        }
        #endregion

        #region ceoOnayFaturaTutari
        [HttpPost("ceoOnayFaturaTutari")]
        public async Task<ActionResult<int>> ceoOnayFaturaTutari([FromForm] int tripId)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            if (!bllHRExpenseWithOutTable.IsCeoCurrentApprover(tripId, userId))
                return Forbid(); // yalnızca CEO, kendi onayındaki seyahat için
            int deger = await bllHRExpenseWithOutTable.ceoOnayFaturaTutari(tripId, userId);
            return Ok(deger);
        }
        #endregion

        #region ceoOnayAmirOnayi
        [HttpPost("ceoOnayAmirOnayi")]
        public async Task<ActionResult<int>> ceoOnayAmirOnayi([FromForm] int tripId)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            if (!bllHRExpenseWithOutTable.IsCeoCurrentApprover(tripId, userId))
                return Forbid(); // yalnızca CEO, kendi onayındaki seyahat için
            int deger = await bllHRExpenseWithOutTable.ceoOnayAmirOnayi(tripId, userId);
            return Ok(deger);
        }

        #endregion

        #region geriGonder
        [HttpPost("geriGonder")]
        public async Task<ActionResult<int>> geriGonder([FromForm] int tripId)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseWithOutTable bllHRExpenseWithOutTable = new BLLActions.HRExpenseWithOutTable(_configuration, _env, _mapper);
            int deger = await bllHRExpenseWithOutTable.geriGonder(tripId, userId);
            return Ok(deger);
        }
        #endregion

    }
}
