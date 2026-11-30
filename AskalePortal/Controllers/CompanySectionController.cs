#nullable disable warnings // Legacy code: nullable annotations are incomplete.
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
    public class CompanySectionController : ControllerBase
    {
        private readonly IConfiguration _configuration; private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;

        public CompanySectionController(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper)
        {
            _configuration = configuration;
            _env = env;
            _mapper = mapper;
        }


        #region Save
        [HttpPost("save")]
        // Flutter: SaveRequested<CompanySection> only in company_section_add.dart:110 (build gated :40 SIRKETLER_ADD, else NoAuthorities) and company_section_edit.dart:1
        [RequireAnyPermission(AppModule.SIRKETLER, Permission.ADD, Permission.EDIT)]
        public async Task<ActionResult<CompanySectionSaveDto>> save(
            [FromForm] CompanySectionSaveDto? entity)
        {

            if (entity != null)
            {
                int userId = 0;

                if (HttpContext.User.Identity is ClaimsIdentity claimsIdentity)
                {
                    userId = int.Parse(
                        claimsIdentity?.FindFirst("userId")?.Value ?? "0"
                    );
                }
                BLL.BLLActions.CompanySection bllCompanySection = new BLL.BLLActions.CompanySection(_configuration, _env);

             
                if (entity.id != null)
                {
                    entity.updateDate = DateTime.Now;
                    entity.updatedUserId = userId == 0 ? null : userId;

                    await bllCompanySection.Update(
                        _mapper.Map<CompanySection>(entity)
                    );

                    return Ok(entity);
                }
                else
                {
                    entity.createdDate = DateTime.Now;
                    entity.createdUserId = userId == 0 ? null : userId;
                    entity.enabled = true;

                    CompanySection? addedCompanySection =
                        await bllCompanySection.Add(
                            _mapper.Map<CompanySection>(entity)
                        );

                    CompanySectionSaveDto returnDto =
                        _mapper.Map<CompanySectionSaveDto>(addedCompanySection);

                    return Ok(returnDto);
                }
            }

            return Ok(null);
        }
        #endregion

        #region delete
        [HttpPost("delete")]
        // Flutter: DeleteAndRefreshRequested<CompanySection> only in company_section_list.dart:292 (_showDelete), called only from delete button :263 visible :259 SIRKET
        [RequirePermission(AppModule.SIRKETLER, Permission.DELETE)]

        public ActionResult<int> delete([FromForm] int id)
        {
            try
            {
                BLLActions.CompanySection bllCompanySection = new BLLActions.CompanySection(_configuration, _env);
                bllCompanySection.Delete(id);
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
        // Flutter: GetByIdRequested<CompanySection> only in company_section_edit.dart:39 (initState of edit page; page build gated :52 SIRKETLER_EDIT); /companysection/e
        [RequirePermission(AppModule.SIRKETLER, Permission.EDIT)]

        public ActionResult<object> getById([FromForm] int id)
        {
            BLLActions.CompanySection bllCompanySection = new BLLActions.CompanySection(_configuration, _env);

            CompanySection companySection = bllCompanySection.GetByID(id);
            if (companySection == null)
            {
                return NotFound();
            }
            return Ok(companySection);


        }
        #endregion


        #region getAll
        [HttpPost("getAll")]

        public ActionResult<object> getAll()
        {
            BLLActions.CompanySection bllCompanySection = new BLLActions.CompanySection(_configuration, _env);

            List<CompanySection>? listCompanySection = bllCompanySection.GetAll();
            return Ok(listCompanySection);

        }
        #endregion


        #region listGraph
        [HttpPost("listGraph")]
        public ActionResult<object> listGraph()
        {
            BLLActions.CompanySection bllCompanySection = new BLLActions.CompanySection(_configuration, _env);
            List<CompanySection>? listCompanySection = bllCompanySection.listGraph();
            return Ok(listCompanySection);
        }
        #endregion
    }
}
