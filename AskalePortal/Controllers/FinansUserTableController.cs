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
    public class FinansUserTableController : ControllerBase
    {
        private readonly IConfiguration _configuration; private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;


        public FinansUserTableController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }

        #region listFinansUser
        [HttpPost("listFinansUser")]
        // Flutter: Only caller: finans_user_table_repository_impl.dart:85 used in finans_user_table_bloc.dart:167 (FinansUserListRequested from finans_user_list.dart:58,
        [RequireAnyPermission(AppModule.HR_EXPENSE_CONTROL, Permission.SEE, Permission.ADD, Permission.EDIT)]
        public ActionResult<List<FinansUserDto>> listFinansUserTable()
        {
            BLLActions.FinansUserTable bllFinansUserTable = new BLLActions.FinansUserTable(_configuration, _env);

            List<FinansUserDto> list = bllFinansUserTable.listFinansUser();
            return Ok(list);

        }
        #endregion

        #region getById
        [HttpPost("getById")]
        // Flutter: Only caller: finans_user_table_repository_impl.dart:66 via FinansUserEditEvent (finans_user_table_bloc.dart:223) dispatched in finans_user_edit.dart:5
        [RequireAnyPermission(AppModule.HR_EXPENSE_CONTROL, Permission.SEE, Permission.EDIT)]
        public ActionResult<object> getById([FromForm] int id)
        {

            BLLActions.FinansUserTable bllFinansUserTable = new BLLActions.FinansUserTable(_configuration, _env);
            FinansUserTable? finansUserTable = bllFinansUserTable.GetByID(id);

            return Ok(finansUserTable);
        }
        #endregion


        #region delete
        [HttpPost("delete")]
        // Flutter: Only caller: finans_user_table_repository_impl.dart:42 via DeleteRequested<FinansUserTable> at finans_user_list.dart:402; _showDelete only from button
        [RequirePermission(AppModule.HR_EXPENSE_CONTROL, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLL.BLLActions.FinansUserTable bllFinansUserTable = new BLL.BLLActions.FinansUserTable(_configuration, _env);
                bllFinansUserTable.Delete(id);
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
        // Flutter: Only caller: admin/data/repositories/finans_user_table_repository_impl.dart:50 via FinansUserSaveRequested (finans_user_table_bloc.dart:255). Dispatch
        [RequireAnyPermission(AppModule.HR_EXPENSE_CONTROL, Permission.SEE, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<object>> save([FromForm] FinansUserTableSaveDto entity)
        {

            if (entity != null)
            {
                int userId = 0;
                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

                }
                BLL.BLLActions.FinansUserTable bllFinansUserTable = new BLL.BLLActions.FinansUserTable(_configuration, _env);

                if (entity?.id != null)
                {

                    entity!.updateDate = DateTime.Now.ToString();
                    entity.updatedUserId = userId == 0 ? null : userId;
                    await bllFinansUserTable.Update(_mapper.Map<FinansUserTable>(entity));
                    return Ok(entity);
                }
                else
                {

                    entity!.createdDate = DateTime.Now.ToString();
                    entity.createdUserId = userId == 0 ? null : userId; ;
                    entity.enabled = true;
                    await bllFinansUserTable.Add(_mapper.Map<FinansUserTable>(entity));
                    return Ok(entity);
                }
            }
            return Ok(null);
        }
        #endregion
    }
}
