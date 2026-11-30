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
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System.Collections.Generic;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HRExpenseTripTableController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public HRExpenseTripTableController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }

        #region getById
        [HttpPost("getById")]
        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);

            HRExpenseTripTable? hrExpenseTripTable = bllHRExpenseTripTable.GetByIDAll(id);
            if (hrExpenseTripTable == null)
            {
                return NotFound();
            }
            return Ok(hrExpenseTripTable);

        }
        #endregion

        #region delete
        [HttpPost("delete")]
        public ActionResult<int> delete([FromForm] int id)
        {
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable =
                new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);

            if (bllHRExpenseTripTable.GetByID(id) == null)
            {
                return Ok(0);
            }

            bllHRExpenseTripTable.Delete(id);
            return Ok(1);
        }
        #endregion

        #region approvalCount
        [HttpPost("approvalCount")]
        public ActionResult<int> myApprovalCount()
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);

            int deger = bllHRExpenseTripTable.approvalCount(userId);

            return Ok(deger);
        }
        #endregion

        #region save
        [HttpPost("save")]
        public async Task<ActionResult<object>> save([FromForm] HRExpenseTripTableSaveDto entity)
        {

            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            HRExpenseTripTable triptable = await bllHRExpenseTripTable.save(entity, userId);

            return Ok(triptable);
        }
        #endregion
        #region active
        [HttpPost("active")]
        public ActionResult<PageReturn<HRExpenseTripTableSaveDto>> active([FromForm] FilterPageParam<HRExpenseTripTableActiveListDtoParameter> filterPageParam)
        {
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            PageReturn<HRExpenseTripTableSaveDto> page = bllHRExpenseTripTable.listByUserIdActive(filterPageParam, userId);
            return Ok(page);
        }
        #endregion
        #region mylist
        [HttpPost("mylist")]
        public ActionResult<PageReturn<HRExpenseTripTableSaveDto>> mylist([FromForm] FilterPageParam<HRExpenseTripTableMyListDtoParameter> filterPageParam)
        {
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            PageReturn<HRExpenseTripTableSaveDto> page = bllHRExpenseTripTable.listByUserIdMyList(filterPageParam,userId);

            return Ok(page);
        }
        #endregion


        #region approve
        [HttpPost("approve")]
        public async Task<ActionResult<int>> approve([FromForm] int tripId, [FromForm] bool approved)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);
            int deger = await bllHRExpenseTripTable.approve(userId, tripId, approved);

            return Ok(deger);

        }
        #endregion
       
        #region completed
        [HttpPost("completed")]
        public ActionResult<PageReturn<HRExpenseTripTableSaveDto>> listCompleted([FromForm] FilterPageParam<HRExpenseTripTableCompletedListDtoParameter> filterPageParam)
        {
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);
            PageReturn<HRExpenseTripTableSaveDto> page = bllHRExpenseTripTable.listCompleted(filterPageParam);
            return Ok(page);
        }
        #endregion

        #region finishedforexpense
        [HttpPost("finishedforexpense")]
        public ActionResult<object> finishedforexpense()
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);
            List<HRExpenseTripTable> list = bllHRExpenseTripTable.getFinishedForExpense(userId);
            return Ok(list);
        }
        #endregion

        #region completedExpense
        [HttpPost("completedExpense")]
        public ActionResult<PageReturn<HRExpenseTripTableSaveDto>> listCompletedExpense([FromForm] FilterPageParam<HRExpenseTripTableCompletedListDtoParameter> filterPageParam)
        {
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);
            PageReturn<HRExpenseTripTableSaveDto> page = bllHRExpenseTripTable.listCompletedExpense(filterPageParam);

            return Ok(page);
        }
        #endregion
        #region getAll
        [HttpPost("getAll")]
        public ActionResult<List<HRExpenseTripTableSaveDto>> listByEnabled()
        {
            BLLActions.HRExpenseTripTable bllHRExpenseTripTable = new BLLActions.HRExpenseTripTable(_configuration, _env, _mapper);
            List<HRExpenseTripTableSaveDto> liste = bllHRExpenseTripTable.listAllByEnabled(true);
            return Ok(liste);
        }
        #endregion

        #region showPdf
        [HttpPost("showPdf")]
        public ActionResult<ResponseByteArray> showPdf([FromForm] int tripId)
        {
            if (tripId <= 0)
            {
                return BadRequest("tripId sıfırdan büyük olmalıdır.");
            }

            try
            {
                BLLActions.HRExpenseTripReport report =
                    new BLLActions.HRExpenseTripReport(_configuration, _env);
                byte[] pdf = report.CreatePdf(tripId);

                return Ok(new ResponseByteArray
                {
                    file = pdf,
                    fileName = $"SeyahatBilgiRaporu_{tripId}.pdf",
                    name = "application/pdf"
                });
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(exception.Message);
            }
            catch (FileNotFoundException exception)
            {
                return Problem(
                    detail: exception.Message,
                    title: "Seyahat rapor dosyası bulunamadı.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }
        #endregion

    }
}
