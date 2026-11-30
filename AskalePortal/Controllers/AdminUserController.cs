using AskalePortal.API.Security.Auth;
using AskalePortal.API.Security.Authorization;
using AskalePortal.API.Infrastructure.Errors;
using AskalePortal.BLL;
using AskalePortal.Data.Functions;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AskalePortal.Data.SAP.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System.Security.Claims;


namespace AskalePortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminUserController : ControllerBase
    {
        private readonly IConfiguration _configuration; 
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminUserController> _logger;
        private readonly IAuthService _authService;


        public AdminUserController(
            IConfiguration configuration,
            IWebHostEnvironment env,
            IMapper mapper,
            ILogger<AdminUserController> logger,
            IAuthService authService)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
            _logger = logger;
            _authService = authService;
        }


        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<string>> login([FromForm] string? username, [FromForm] string? password, [FromForm] string? ip)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning(
                    "Login request was rejected because username or password was empty. IP: {Ip}, TraceId: {TraceId}",
                    HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    HttpContext.TraceIdentifier);

                return BadRequest(ApiErrorWriter.Create(
                    HttpContext,
                    StatusCodes.Status400BadRequest,
                    "AUTH_CREDENTIALS_REQUIRED",
                    "Kullanıcı adı ve parola zorunludur."));
            }

            var clientIp = string.IsNullOrWhiteSpace(ip)
                ? HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"
                : ip;

            try
            {
                // Eski endpoint'in cevap biçimini korurken tokenı ortak auth
                // servisinden üret. Böylece JWT; sid, jti ve sunucu tarafındaki
                // refresh oturumu ile yeni doğrulama zincirine uyumlu olur.
                var token = await _authService.LoginAsync(
                    new LoginRequest
                    {
                        Username = username,
                        Password = password,
                        Ip = clientIp,
                        UseRefreshCookie = false
                    },
                    clientIp,
                    Request.Headers.UserAgent.ToString(),
                    HttpContext.RequestAborted);

                if (token is null)
                {
                    _logger.LogWarning(
                        "Login failed because the credentials were invalid. Username: {Username}, IP: {Ip}, TraceId: {TraceId}",
                        username,
                        clientIp,
                        HttpContext.TraceIdentifier);

                    return Unauthorized(ApiErrorWriter.Create(
                        HttpContext,
                        StatusCodes.Status401Unauthorized,
                        "AUTH_INVALID_CREDENTIALS",
                        "Kullanıcı adı veya parola hatalı."));
                }

                return Ok(token.AccessToken);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Login failed because the authentication service raised an exception. Username: {Username}, IP: {Ip}, TraceId: {TraceId}",
                    username,
                    clientIp,
                    HttpContext.TraceIdentifier);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiErrorWriter.Create(
                        HttpContext,
                        StatusCodes.Status500InternalServerError,
                        "AUTH_LOGIN_FAILED",
                        "Giriş işlemi tamamlanamadı. Lütfen tekrar deneyin. Sorun devam ederse hata kodunu sistem yöneticisine iletin."));
            }
        }

        [HttpPost("getById")]
        public ActionResult<AdminUserSaveDto> getById([FromForm] int id)
        {

            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            AdminUserSaveDto adminUser = _mapper.Map<AdminUserSaveDto>(bllAdminUsers.GetByID(id));

            return Ok(adminUser);
        }

        [HttpPost("changepassword")]
        public async Task<ActionResult<int>> changepassword([FromForm] string newPassword)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            // The self-service endpoint must not accept another account's ID.
            if (!int.TryParse(User.FindFirstValue("userId"), out var authenticatedUserId) || authenticatedUserId != userId)
                return Forbid();

            BLLActions.AdminUsers bllAdminUser = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            AdminUser? adminUser = bllAdminUser.GetByID(userId);
            if (adminUser != null)
            {
                string bcryptpassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
                adminUser.password = bcryptpassword;
                try
                {
                    await bllAdminUser.Update(adminUser);
                    return 1;
                }
                catch (Exception) { return 0; }
            }

            return 0;

        }


        [HttpPost("filterPageableDto")]
        public ActionResult<PageReturn<UsersFilterDto>?> filterPageableDto([FromForm] FilterPageParam<UserFilterDtoRequest> filterPageParam)
        {

            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            PageReturn<UsersFilterDto>? liste = bllAdminUsers.FilterPageableDto(filterPageParam);
            return Ok(liste);
        }


        [HttpGet("downloadPicture/{userId}")]
        public ActionResult<ResponseByteArray> downloadPicture(int userId)
        {
            BLLActions.AdminUsers bllAdminUser = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            ResponseByteArray responseByteArray = new();
            string? filePath = Path.Combine(_env.IsDevelopment() ? _configuration["FilePath:local"]! : _env.IsProduction() ? _configuration["FilePath:server"]! : _configuration["FilePath:test"]!, "adminusers\\images\\");


            Data.Models.AdminUser? user = bllAdminUser.GetByID(userId);
            if (user != null)
            {

                IntegerAndResponseByteArrayDto dto = new();
                dto.userId = userId;
                responseByteArray = FileConverter.convertByte(filePath, user.imageUrl, user.name);
                responseByteArray.name = user.name;
            }

            return Ok(responseByteArray);

        }
        [HttpPost("filterPassivePageableDto")]
        // Flutter: adminuser/filterPassivePageableDto (users/data/repositories/user_repository_impl.dart:177) only via UsersFilterPassiveListRequested (users_bloc.dart:8
        [RequirePermission(AppModule.KULLANICILAR, Permission.SEE)]
        public ActionResult<PageReturn<AdminUserDto>> listPassivePageableDto([FromForm] FilterPageParam<UserFilterDtoRequest> filterPageParam)
        {
            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);

            PageReturn<AdminUserDto> page = bllAdminUsers.listPassivePageableDto(filterPageParam);
            return Ok(page);
        }

        [HttpPost("save")]
        // Flutter: users_add/users_edit → AppAccess.has('ROLE_${MODULES.KULLANICILAR.value}_ADD'),
        // users_list düzenle butonu → _EDIT
        [RequireAnyPermission(AppModule.KULLANICILAR, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<AdminUserSaveDto>> save([FromForm] AdminUserSaveDto entity)
        {
            if (entity.id == null)
            {
                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                AdminUser adminUser = _mapper.Map<AdminUser>(entity);

                adminUser.password = BCrypt.Net.BCrypt.EnhancedHashPassword(entity.password);

                if (!string.IsNullOrEmpty(entity.merni))
                {
                    BLLActions.Personel bllPersonel = new BLLActions.Personel(_configuration, _env);
                    List<EmployeeSap>? list = bllPersonel.GetAllFromSAP(null);
                    EmployeeSap? employee = list?.FirstOrDefault(u => u.MERNI == entity.merni);

                    if (employee != null)
                    {
                        // SAP personel alanlarini AdminUser entity alanlarina aktar.
                        adminUser.merni = employee.MERNI ?? entity.merni;
                        adminUser.mandt = employee.MANDT;
                        adminUser.pernr = employee.PERNR;
                        adminUser.perNo = employee.PERNR;
                        adminUser.ename = employee.ENAME;
                        adminUser.werks = employee.WERKS;
                        adminUser.name1 = employee.NAME1;
                        adminUser.btrtl = employee.BTRTL;
                        adminUser.btext = employee.BTEXT;
                        adminUser.persg = employee.PERSG;
                        adminUser.pgtxt = employee.PGTXT;
                        adminUser.persk = employee.PERSK;
                        adminUser.pktxt = employee.PKTXT;
                        adminUser.orgeh = employee.ORGEH;
                        adminUser.orgtx = employee.ORGTX;
                        adminUser.plans = employee.PLANS;
                        adminUser.plstx = employee.PLSTX;
                        adminUser.stell = employee.STELL;
                        adminUser.stltx = employee.STLTX;
                        adminUser.kostl = employee.KOSTL;
                        adminUser.cinsy = employee.CINSY;
                        adminUser.sstxt = employee.SSTXT;
                        adminUser.waers = employee.WAERS;
                        adminUser.schem = employee.SCHEM;
                        adminUser.bankl = employee.BANKL;
                        adminUser.bankn = employee.BANKN;
                        adminUser.iban = employee.IBAN;
                        adminUser.slstext = employee.SL_STEXT;
                        adminUser.kidem = employee.KIDEM;
                        adminUser.eindt = employee.EINDT;
                        adminUser.bldgr = employee.BLDGR;
                        adminUser.mrsta = employee.MRSTA;
                        adminUser.numch = employee.NUMCH;
                        adminUser.brpcl = employee.BRPLC;
                        adminUser.adrfr = employee.ADRFR;
                        adminUser.stat2 = employee.STAT2;
                        adminUser.statx = employee.STATX;

                        adminUser.bdate = DateTime.TryParse(employee.BDATE, out DateTime birthDate)
                            ? birthDate
                            : null;

                        adminUser.fredk = DateTime.TryParse(employee.FREDT, out DateTime fredDate)
                            ? fredDate
                            : null;

                        if (!string.IsNullOrWhiteSpace(employee.SYSUNAME))
                        {
                            adminUser.sapUser = employee.SYSUNAME;
                        }
                    }
                }

                AdminUser? returnAdminUser = await bllAdminUsers.Add(adminUser);
                AdminUserSaveDto adminUserDto1 = _mapper.Map<AdminUserSaveDto>(returnAdminUser);
                return Ok(adminUserDto1);
            }
            else
            {
                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                AdminUser adminUser = _mapper.Map<AdminUser>(entity);

                if (!adminUser.password.StartsWith("$2"))
                {
                    adminUser.password = BCrypt.Net.BCrypt.EnhancedHashPassword(entity.password);
                }

                AdminUser returnAdminUser = await bllAdminUsers.Update(adminUser);
                AdminUserSaveDto adminUserDto1 = _mapper.Map<AdminUserSaveDto>(returnAdminUser);
                return Ok(adminUserDto1);
            }
        }

        #region delete
        [HttpPost("delete")]
        // Flutter: users_list → AppAccess.has('ROLE_${MODULES.KULLANICILAR.value}_DELETE')
        [RequirePermission(AppModule.KULLANICILAR, Permission.DELETE)]
        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                bllAdminUsers.Delete(id);
                return Ok(1);
            }
            catch
            {
                return Ok(0);
            }
        }
        #endregion

        #region upload
        [HttpPost]
        [Route("upload")]
        [RequestFormLimits(ValueLengthLimit = int.MaxValue, MultipartBodyLengthLimit = int.MaxValue)]
        public async Task<ActionResult> upload()
        {
            IFormFileCollection files = Request.Form.Files;

            if (!int.TryParse(Request.Form["targetId"].ToString(), out int targetId))
            {
                return BadRequest("targetId geçersiz veya boş.");
            }

            if (files.Count == 0)
            {
                return BadRequest("Yüklenecek dosya bulunamadı.");
            }

            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            AdminUser? adminUser = bllAdminUsers.GetByID(targetId);

            if (adminUser == null)
            {
                return NotFound($"AdminUser bulunamadı. Id: {targetId}");
            }

            string filePath = Path.Combine(
                _env.IsDevelopment()
                    ? _configuration["FilePath:local"]!
                    : _env.IsProduction()
                        ? _configuration["FilePath:server"]!
                        : _configuration["FilePath:test"]!,
                "adminusers\\images\\");

            Directory.CreateDirectory(filePath);

            long size = files.Sum(f => f.Length);
            string? lastUploadedFileName = null;

            foreach (var formFile in files)
            {
                if (formFile.Length <= 0)
                {
                    continue;
                }

                string originalFileName = Path.GetFileName(formFile.FileName);
                string fileName =
                    Path.GetFileNameWithoutExtension(originalFileName) +
                    "-" +
                    DateTimeOffset.Now.ToUnixTimeMilliseconds() +
                    Path.GetExtension(originalFileName);

                string fileFull = Path.Combine(filePath, fileName);

                using (var stream = System.IO.File.Create(fileFull))
                {
                    await formFile.CopyToAsync(stream);
                }

                lastUploadedFileName = fileName;
            }

            // Profil resmi AdminUser.imageUrl alanından okunuyor.
            // Bu nedenle yüklenen dosyanın adını doğrudan kullanıcı kaydına yazıyoruz.
            if (!string.IsNullOrEmpty(lastUploadedFileName))
            {
                adminUser.imageUrl = lastUploadedFileName;
                await bllAdminUsers.Update(adminUser);
            }

            return Ok(new { count = files.Count, size });
        }
        #endregion

        [HttpPost("getAll")]
        public ActionResult<List<AdminUserSaveDto>> getAll()
        {
            BLLActions.AdminUsers bllAdminUser = new BLLActions.AdminUsers(_configuration, _env, _mapper);

            List<AdminUserSaveDto> list = _mapper.Map<List<AdminUser>, List<AdminUserSaveDto>>(bllAdminUser.GetAll());
            return Ok(list);

        }
        [HttpPost("getAllNameAndId")]
        public ActionResult<List<IdandText>> getAllNameAndId()
        {
            BLLActions.AdminUsers bllAdminUser = new BLLActions.AdminUsers(_configuration, _env, _mapper);

            List<IdandText> list = bllAdminUser.GetIdandText();
            return Ok(list);

        }

        [HttpPost("getUserByNameEMailDto")]
        public ActionResult<UserByNameEMailDto> getUserByNameEMailDto([FromForm] int id)
        {
            BLLActions.AdminUsers bllAdminUser = new BLLActions.AdminUsers(_configuration, _env, _mapper);

            UserByNameEMailDto dto = bllAdminUser.getUserByNameEMailDto(id);
            return Ok(dto);
        }

        [HttpPost("getUserByNameEMailDtoAll")]
        public ActionResult<List<UserByNameEMailDto>> getUserByNameEMailDtoAll()
        {
            BLLActions.AdminUsers bllAdminUser = new BLLActions.AdminUsers(_configuration, _env, _mapper);

            List<UserByNameEMailDto> dto = bllAdminUser.getUserByNameEMailDtoAll();
            return Ok(dto);
        }

        [HttpPost("downloadPictureAll")]
        public ActionResult<List<IntegerAndResponseByteArrayDto>> downloadPictureAll([FromForm] List<int> listId)
        {
            List<IntegerAndResponseByteArrayDto> usersPictureDtos = new List<IntegerAndResponseByteArrayDto>();
            foreach (int userId in listId)
            {
                IntegerAndResponseByteArrayDto dto = new IntegerAndResponseByteArrayDto();
                dto.userId = userId;
                BLLActions.AdminUsers bllAdminUser = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                AdminUser? user = bllAdminUser.GetByID(userId);
                string? filename = user?.imageUrl;
                if (filename == null)
                {
                    return Ok(null);
                }
                string directoryName = Path.Combine(_env.IsDevelopment() ? _configuration["FilePath:local"]! : _env.IsProduction() ? _configuration["FilePath:server"]! : _configuration["FilePath:test"]!, "adminusers\\images\\");

                ResponseByteArray response = FileConverter.convertByte(directoryName, filename, user?.name ?? "");
                dto.responseByteArray = response;
                usersPictureDtos.Add(dto);
            }

            return Ok(usersPictureDtos);
        }


        [HttpPost("listAllUser")]
        public ActionResult<List<AdminUserSaveDto>> listUser()
        {
            BLLActions.AdminUsers bllAdminUser = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            List<AdminUserSaveDto> list = _mapper.Map<List<AdminUser>, List<AdminUserSaveDto>>(bllAdminUser.listAllUser());


            return Ok(list);

        }

        [HttpPost("hrUserList")]
        public ActionResult<PageReturn<HrUserDto>> hrUserList([FromForm] FilterPageParam<HRUserListDtoParameter> filterPageParam)
        {
            int userId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
            {
                userId = int.Parse(claimsIdentity?.FindFirst("userId")?.Value ?? "0");

            }
            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            PageReturn<HrUserDto> page = bllAdminUsers.hrUserList(filterPageParam, userId);
            return Ok(page);
        }
        [HttpPost("saveHRUsers")]
        // Flutter: admin_users_edit_expences → AppAccess.has('ROLE_${MODULES.HR_EXPENSE_CONTROL.value}_EDIT')
        [RequirePermission(AppModule.HR_EXPENSE_CONTROL, Permission.EDIT)]
        public async Task<ActionResult<object>> saveHRUsers([FromForm] AdminUserSaveDto user)
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            AdminUser? saveUser = await bllAdminUsers.saveHRUser(user, userId);
            return Ok(saveUser);

        }
        [HttpPost("changeHRApprovedUser")]
        // Flutter: admin_users_page_expences → "Onaycı değiştir" kartı
        // AppAccess.has('ROLE_${MODULES.HR_EXPENSE_CONTROL.value}_SEE') ile görünür.
        // Onaycıları toplu değiştiren bir yazma işlemi olduğu için EDIT de kabul edilir;
        // ileride yalnızca EDIT'e daraltılması önerilir.
        [RequireAnyPermission(AppModule.HR_EXPENSE_CONTROL, Permission.SEE, Permission.EDIT)]
        public async Task<ActionResult<int>> changeHRApprovedUser([FromForm] ChangeApproverDto request)
        {
            int changedByUserId = 0;
            if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                changedByUserId = int.Parse(claimsIdentity.FindFirst("userId")?.Value ?? "0");

            BLLActions.AdminUsers bllAdminUsers =
                new BLLActions.AdminUsers(_configuration, _env, _mapper);
            int result = await bllAdminUsers.ChangeHRApprovedUser(
                request.userOld,
                request.userNew,
                request.listCompanyIds,
                changedByUserId);
            return Ok(result);
        }
        [HttpPost("listRoleId")]
        public ActionResult<List<AdminUserSaveDto>> listByRoleId()
        {
            int userId = User.GetUserId(); // istemciden değil, token'dan
            BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
            List<AdminUserSaveDto> list = bllAdminUsers.listByRoleId(userId);
            return Ok(list);
        }

    }
}
