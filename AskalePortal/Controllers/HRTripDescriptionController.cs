using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HRTripDescriptionController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public HRTripDescriptionController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }

        #region getAll
        [HttpPost("getAll")]
        public ActionResult<object> getAll()
        {
            BLLActions.HRTripDescription bllHRTripDescription = new BLLActions.HRTripDescription(_configuration, _env);

            List<HRTripDescription>? listHRTripDescription = bllHRTripDescription.GetAll().OrderByDescending(u => u.Id).ToList();
            return Ok(listHRTripDescription);

        }
        #endregion

        #region getById
        [HttpPost("getById")]
        // Flutter: Only caller: hrdesription_repository_impl.dart:31 via GetByIdRequested<HRTripDescription> at trip_description_edit.dart:79, dispatched inside build gu
        [RequirePermission(AppModule.HR_EXPENSE_CONTROL, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.HRTripDescription bllHRTripDescription = new BLLActions.HRTripDescription(_configuration, _env);

            HRTripDescription? hrTripDescription = bllHRTripDescription.GetByID(id);
            if (hrTripDescription == null)
            {
                return NotFound();
            }
            return Ok(hrTripDescription);


        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller: hrdesription_repository_impl.dart:40 via DeleteRequested<HRTripDescription> at trip_description_list.dart:451; _showDelete only from butt
        [RequirePermission(AppModule.HR_EXPENSE_CONTROL, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.HRTripDescription bllHRTripDescription = new BLLActions.HRTripDescription(_configuration, _env);
                bllHRTripDescription.Delete(id);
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
        // Flutter: Only caller: hrdesription_repository_impl.dart:48 via HrTripDescriptionSaveRequested (hr_trip_description_bloc.dart:113). Dispatched from trip_descrip
        [RequireAnyPermission(AppModule.HR_EXPENSE_CONTROL, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<object>> save([FromForm] HRTripDescriptionSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.HRTripDescription bllHRTripDescription = new BLLActions.HRTripDescription(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllHRTripDescription.Update(_mapper.Map<HRTripDescription>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId == 0 ? null : userId; ;
                    entity.enabled = true;
                    await bllHRTripDescription.Add(_mapper.Map<HRTripDescription>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion


    }
}
