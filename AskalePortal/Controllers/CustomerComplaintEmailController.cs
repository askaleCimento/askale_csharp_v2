using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerComplaintEmailController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public CustomerComplaintEmailController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region filterByPageable
        [HttpPost("filterByPageable")]
        public ActionResult<PageReturn<CustomerComplaintEmailDto>> filterPageable(
            [FromForm] FilterPageParam<CustomerComplaintEmailListDtoParameter> filterPageParam)
        {

            BLLActions.MusteriSikayetEmail bllMusteriSikayetEmail = new BLLActions.MusteriSikayetEmail(_configuration, _env, _mapper);
            PageReturn<CustomerComplaintEmailDto> page = bllMusteriSikayetEmail.listByPageable(filterPageParam);
            return Ok(page);
        }
        #endregion

        #region Save
        [HttpPost("save")]
        public async Task<ActionResult<MusteriSikayetEmailSaveDto?>> save([FromForm] MusteriSikayetEmailSaveDto entity)
        {


            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.MusteriSikayetEmail bllMusteriSikayetEmail = new BLLActions.MusteriSikayetEmail(_configuration, _env, _mapper);

                if (entity?.id != null)
                {

                    entity.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllMusteriSikayetEmail.Update(_mapper.Map<MusteriSikayetEmail>(entity));

                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId == 0 ? null : userId; ;
                    entity.enabled = true;
                    var saveData = await bllMusteriSikayetEmail.Add(_mapper.Map<MusteriSikayetEmail>(entity));
                    return Ok(_mapper.Map<MusteriSikayetEmailSaveDto>(saveData));
                }
            }
            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.MusteriSikayetEmail bllMusteriSikayetEmail = new BLLActions.MusteriSikayetEmail(_configuration, _env, _mapper);
                bllMusteriSikayetEmail.Delete(id);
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

        public ActionResult<MusteriSikayetEmailSaveDto?> getById([FromForm] int id)
        {
            BLLActions.MusteriSikayetEmail bllMusteriSikayetEmail = new BLLActions.MusteriSikayetEmail(_configuration, _env, _mapper);

            MusteriSikayetEmail? email = bllMusteriSikayetEmail.GetByID(id);
            if (email == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<MusteriSikayetEmailSaveDto?>(email));


        }
        #endregion


        #region getAll
        [HttpPost("getAll")]

        public ActionResult<List<MusteriSikayetEmailSaveDto>> getAll()
        {
            BLLActions.MusteriSikayetEmail bllMusteriSikayetEmail = new BLLActions.MusteriSikayetEmail(_configuration, _env, _mapper);

            List<MusteriSikayetEmail>? listCustomerComplaintEmail = bllMusteriSikayetEmail.GetAll();
            return Ok(_mapper.Map<List<MusteriSikayetEmailSaveDto>>(listCustomerComplaintEmail));

        }
        #endregion

    }
}
