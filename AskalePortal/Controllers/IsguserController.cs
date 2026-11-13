using AskalePortal.BLL;
using AskalePortal.Data.Contracts.Detached;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IsgUserController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        public IsgUserController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }
        #region getFilterList
        [HttpPost("getFilterList")]
        public ActionResult<List<IsgUserListDto>> getFilterList([FromForm] FilterParam<ISGUserListDtoParameter> filterParam)
        {
            BLLActions.ISGUser bllISGUser = new BLLActions.ISGUser(_configuration, _env);
            List<IsgUserListDto> liste = bllISGUser.getFilterList(filterParam);
            return Ok(liste);

        }

        #endregion

        #region Save
        [HttpPost("save")]

        public async Task<ActionResult<object>> save([FromForm] ISGUserSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLLActions.ISGUser bllISGUser = new BLLActions.ISGUser(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllISGUser.Update(_mapper.Map<Data.Models.ISGUser>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId;
                    entity.enabled = true;

                    ISGUser? savedData= await bllISGUser.Add(_mapper.Map<Data.Models.ISGUser>(entity));
                    return Ok(_mapper.Map<ISGUserSaveDto>(savedData));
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
                BLLActions.ISGUser bllISGUser = new BLLActions.ISGUser(_configuration, _env);
                bllISGUser.Delete(id);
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

        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.ISGUser bllISGUser = new BLLActions.ISGUser(_configuration, _env);

            ISGUserSaveDto? isgUser = _mapper.Map<ISGUserSaveDto>(bllISGUser.GetByID(id));
            if (isgUser == null)
            {
                return NotFound();
            }
            return Ok(isgUser);


        }
        #endregion

    }
}
