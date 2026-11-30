#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AskalePortal.Data.SAP.Models;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static AskalePortal.BLL.BLLActions;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnualCalenderTableController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public AnnualCalenderTableController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        [HttpPost("filterPageable")]
        // Flutter: AnnualCalenderTableEvent / AnnualCalenderDeleteAndRefreshEvent (listPageable) are dispatched only from the calendar list pages, which are gated by ANN
        [RequirePermission(AppModule.ANNUALCALENDAR, Permission.SEE)]
        public ActionResult<object> filterPageable([FromForm] FilterPageParam<AnnualCalenderDtoRequest> filterPageParam)
        {

            BLLActions.AnnualCalendarTable bllAnnualCalendarTable = new BLLActions.AnnualCalendarTable(_configuration, _env);
            PageReturn<AnnualCalenderTable> pageReturn = bllAnnualCalendarTable.filterPageable(filterPageParam);
            return pageReturn;
        }

        [HttpPost("save")]
        // Flutter: SaveRequested<AnnualCalenderTable> is dispatched only from annual_leave_calender_create.dart:127 and annual_leave_calender_edit.dart:175. Both pages r
        [RequirePermission(AppModule.ANNUALCALENDAR, Permission.ADD)]
        public async Task<ActionResult<AnnualCalenderTableSaveDto>> save([FromForm] AnnualCalenderTableSaveDto entity)
        {
            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity identity)
                {
                    userId = int.Parse(identity?.FindFirst("userId")?.Value ?? "0");
                }
                BLLActions.AnnualCalendarTable bllAnnualCalendarTable = new BLLActions.AnnualCalendarTable(_configuration, _env);
                if (entity?.id == null)
                {

                    entity.createdDate = DateTime.Now.ToString();
                    
                   entity.createdUserId =userId;
                    Data.Models.AnnualCalenderTable? annualCalenderTable = await bllAnnualCalendarTable.Add(_mapper.Map< Data.Models.AnnualCalenderTable > (entity));
                    return Ok(_mapper.Map< AnnualCalenderTableSaveDto > (annualCalenderTable));
                }
                else
                {
                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId;
                    await bllAnnualCalendarTable.Update(_mapper.Map<Data.Models.AnnualCalenderTable>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);

        }
        #region delete
        [HttpPost("delete")]
        // Flutter: The delete icon in the calendar grid has no extra permission check, so Flutter's only gate is the ANNUALCALENDAR_SEE list gate (annual_leave_calender/
        [RequirePermission(AppModule.ANNUALCALENDAR, Permission.SEE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.AnnualCalendarTable bllAnnualCalendarTable = new BLLActions.AnnualCalendarTable(_configuration, _env);
                bllAnnualCalendarTable.Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }

        }
        #endregion

        [HttpPost("getById")]
        // Flutter: GetByIdRequested<AnnualCalenderTable> is dispatched only by annual_leave_calender_edit.dart:57-58, after the ANNUALCALENDAR_ADD gate (:46). The leave-
        [RequirePermission(AppModule.ANNUALCALENDAR, Permission.ADD)]
        public ActionResult<object> getById([FromForm] int id)
        {

            BLLActions.AnnualCalendarTable bllAnnualCalendarTable = new BLLActions.AnnualCalendarTable(_configuration, _env);
            AnnualCalenderTable? annualLeaveCalender = bllAnnualCalendarTable.GetByID(id);
            return annualLeaveCalender;
        }
        [HttpPost("getAll")]
        public ActionResult<object> getAll()
        {

            BLLActions.AnnualCalendarTable bllAnnualCalendarTable = new BLLActions.AnnualCalendarTable(_configuration, _env);
            List<AnnualCalenderTable> listAnnualLeave = bllAnnualCalendarTable.GetAll();
            return listAnnualLeave;
        }
    }
}
