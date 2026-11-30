using AskalePortal.BLL;
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using Microsoft.AspNetCore.Mvc;
using AskalePortal.API.Security.Authorization;

namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalProcessTypeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        public ApprovalProcessTypeController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }
        [HttpPost("getAll")]
        // Flutter: Only caller: approval_process_type_repository_impl.dart:40. ApprovalProcessTypeBloc ListRequested only in approval_admin_add.dart:43, approval_admin_e
        [RequirePermission(AppModule.APPROVAL_PROCESSES, Permission.EDIT)]
        public ActionResult<object> listByEnabled()
        {
            BLLActions.ApprovalProcessTypes bllApprovalProcessTypes = new BLLActions.ApprovalProcessTypes(_configuration, _env);
            List<ApprovalProcessType> liste = bllApprovalProcessTypes.GetAll();
            return Ok(liste);
        }
    }
}
