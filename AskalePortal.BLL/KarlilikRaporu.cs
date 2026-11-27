using AskalePortal.Constants;
using AskalePortal.Data.Models;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.SAP.InputParams;
using AskalePortal.Data.SAP.Models;
using AskalePortal.Data.SAP.OutputParams;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using SapNwRfc;
using System.Diagnostics;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class KarlilikRaporu
        {
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;
            private readonly IMapper _mapper;

            public KarlilikRaporu(
                IConfiguration configuration,
                IWebHostEnvironment env,
                IMapper mapper)
            {
                _configuration = configuration;
                _env = env;
                _mapper = mapper;
            }

            public List<KarlilikRaporuListDto> GetKarlilikRaporuList(
                KarlilikRaporuRequestDto request,
                int loggedUserId)
            {
                List<KarlilikRaporuListDto> result = new();

                try
                {
                    AdminUsers bllAdminUsers = new(_configuration, _env, _mapper);
                    AdminUser? user = bllAdminUsers.GetByID(loggedUserId);
                    if (user == null)
                    {
                        return result;
                    }

                    RoleDetails bllRoleDetails = new(_configuration, _env, _mapper);
                    RoleDetail? roleDetail = bllRoleDetails.GetByRoleIDAndModuleID(
                        user.roleId,
                        (int)CommonConstants.MODULES.SATISHARITASI);

                    bool canSeeAllCompanies =
                        user.roleId == 1 || roleDetail?.canSeeLogs == true;

                    SelectOption[]? companyOptions;
                    if (canSeeAllCompanies)
                    {
                        companyOptions = MapOptions(request.lv_company);
                    }
                    else
                    {
                        Roles bllRoles = new(_configuration, _env, _mapper);
                        Role? role = bllRoles.GetByID(user.roleId);
                        companyOptions = BuildRoleCompanyOptions(role?.companies);

                        // Şirket yetkisi olmayan kullanıcıya filtresiz SAP sorgusu yaptırma.
                        if (companyOptions == null || companyOptions.Length == 0)
                        {
                            return result;
                        }
                    }

                    KarlilikRaporuInputParams input = new()
                    {
                        LvDate = MapOptions(request.lv_date),
                        LvCompany = companyOptions,
                        LvMatnr = MapOptions(request.lv_matnr),
                        LvKunnr = MapOptions(request.lv_kunnr),
                        LvVtweg = MapOptions(request.lv_vtweg),
                        LvProdh = MapOptions(request.lv_prodh)
                    };

                    SAPConnectionData connectionFactory = new(_configuration, _env);
                    using SapConnection? connection =
                        connectionFactory.sapConnection(_configuration, _env);
                    if (connection == null)
                    {
                        return result;
                    }

                    using ISapFunction function = connection.CreateFunction("ZWEBI069");
                    KarlilikRaporuSapOutput? output =
                        function.Invoke<KarlilikRaporuSapOutput>(input: input);

                    return _mapper.Map<List<KarlilikRaporuListDto>>(
                        output?.Rows ?? Array.Empty<KarlilikRaporuSapRow>());
                }
                catch (Exception ex)
                {
                    Trace.TraceError(ex.ToString());
                    return result;
                }
            }

            private SelectOption[]? MapOptions(
                List<KarlilikRaporuSelectOptionDto>? options)
            {
                if (options == null || options.Count == 0)
                {
                    return null;
                }

                return _mapper.Map<SelectOption[]>(options);
            }

            private static SelectOption[]? BuildRoleCompanyOptions(string? companies)
            {
                if (string.IsNullOrWhiteSpace(companies))
                {
                    return null;
                }

                SelectOption[] options = companies
                    .Replace("[", string.Empty)
                    .Replace("]", string.Empty)
                    .Split(
                        ',',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries)
                    .Where(vkorg => !string.IsNullOrWhiteSpace(vkorg))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Select(vkorg => new SelectOption
                    {
                        SIGN = "I",
                        OPTION = "EQ",
                        LOW = vkorg,
                        HIGH = null
                    })
                    .ToArray();

                return options.Length == 0 ? null : options;
            }
        }
    }
}
