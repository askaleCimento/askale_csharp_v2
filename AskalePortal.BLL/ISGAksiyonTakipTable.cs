#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.SAP.InputParams;
using AskalePortal.Data.SAP.OutputParams;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using SapNwRfc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class ISGAksiyonTakipTable : BaseBLL<AskalePortal.Data.Models.ISGAksiyonTakipTable>
        {
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;
            private readonly IMapper _mapper;

            public ISGAksiyonTakipTable(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper) : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
                _mapper=mapper;
            }
            public List<AskalePortal.Data.Models.ISGAksiyonTakipTable> GetByUserID(int userID, int? id)
            {
                string userToken = $"[{userID}]";

                return dal.Get(u =>
                    (u.aksiyon.bidirimdeBulunan == userID ||
                     (u.aksiyonSorumlulari != null && u.aksiyonSorumlulari.Contains(userToken))) &&
                    (id.HasValue ? u.aksiyonId == id.Value : true) &&
                    u.enabled == true).ToList();
            }

            public string SetSAP(string kisaAciklama, int priority, string username, string alinmasiGerekenOnlemler, string sirket)
            {
                string time = DateTime.Now.ToString("HH:mm:ss");
                BLLActions.SAPConnectionData bllSapConnection = new BLLActions.SAPConnectionData(_configuration, _env);
                using SapConnection? sapConn = bllSapConnection.sapConnection(_configuration, _env);
                string result = string.Empty;
                if (sapConn != null)
                {
                    sapConn.Connect();
                    try
                    {
                        ISapFunction sapFunction = sapConn.CreateFunction("ZWEBIISGAKSIYON");
                        result = sapFunction.Invoke<string>(input: new ISGAksiyonTakipTableInputParams
                        {
                            SHORT_TEXT = Constants.CommonConstants.HTMLDonusum(kisaAciklama),
                            PRIORITY = priority.ToString(),
                            NOTIFTIME = time,
                            NOTIF_DATE = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
                            PLANPLANT = sirket,
                            REPORTEDBY = username,
                            TEXT_LINE = Constants.CommonConstants.HTMLDonusum(alinmasiGerekenOnlemler)
                        });
                        return result;
                    }
                    finally
                    {
                        sapConn.Disconnect();
                    }
                }
                else
                {
                    return "";
                }







            }

            public List<AskalePortal.Data.Models.ISGAksiyonTakipTable> GetByUser(int userId, int? Id)
            {
                return dal.Get(u => (Id.HasValue ? u.aksiyonId == Id.Value : true) && u.aksiyon.bidirimdeBulunan == userId && u.enabled == true).ToList();
            }

            public List<AskalePortal.Data.Models.ISGAksiyonTakipTable> GetAllWithCompanies(int[] companyIds, int? id)
            {
                return dal.Get(u => companyIds.Contains(u.aksiyon.companyId) && (id.HasValue ? u.aksiyonId == id.Value : true) && u.enabled == true).ToList();
            }

            public List<ISGAksiyonTakipTableSaveDto> listAllByAksiyonIdAndEnabled(int aksiyonId, bool enabled)
            {
                List<Data.Models.ISGAksiyonTakipTable> records =
                    dal.Get(u => u.enabled == enabled && u.aksiyonId == aksiyonId).ToList();

                List<int> responsibleUserIds = records
                    .SelectMany(record => ParseResponsibleUserIds(record.aksiyonSorumlulari))
                    .Distinct()
                    .ToList();

                Dictionary<int, string> userNames = dal.dB.AdminUser
                    .Where(user => responsibleUserIds.Contains(user.Id))
                    .ToDictionary(user => user.Id, user => user.name);

                return records.Select(record =>
                {
                    ISGAksiyonTakipTableSaveDto dto =
                        _mapper.Map<ISGAksiyonTakipTableSaveDto>(record);
                    dto.aksiyonSorumlulari = string.Join(",",
                        ParseResponsibleUserIds(record.aksiyonSorumlulari)
                            .Where(userNames.ContainsKey)
                            .Select(userId => userNames[userId]));
                    return dto;
                }).ToList();
            }

            /// <summary>
            /// Takip kaydı düzenleme (Java: BaseController.save - Java'da içi boştu).
            /// Sadece düzenlenebilir alanları günceller; oluşturma bilgileri, aksiyonId ve
            /// enabled korunur. saveTakip'ten farklı olarak e-posta ve SAP bildirimi göndermez.
            /// </summary>
            public async Task<Data.ResponseModels.ISGAksiyonTakipTableSaveDto?> updateTakip(ISGAksiyonTakipTableSaveDto? entity, int userId)
            {
                if (entity?.id == null)
                {
                    return null;
                }

                Data.Models.ISGAksiyonTakipTable? existing = GetByID(entity.id.Value);
                if (existing == null)
                {
                    return null;
                }

                // Tarih/sayı dönüşümleri saveTakip ile aynı olsun diye MapperProfile kullanılıyor.
                Data.Models.ISGAksiyonTakipTable incoming = _mapper.Map<Data.Models.ISGAksiyonTakipTable>(entity);

                existing.oncekiOlasilik = incoming.oncekiOlasilik;
                existing.oncekiSiklik = incoming.oncekiSiklik;
                existing.oncekiSiddet = incoming.oncekiSiddet;
                existing.oncekiRisk = incoming.oncekiRisk;
                existing.aksiyonSorumlulari = incoming.aksiyonSorumlulari;
                existing.planlananTarih = incoming.planlananTarih;
                existing.gerceklesenTarih = incoming.gerceklesenTarih;
                existing.kisaAciklama = incoming.kisaAciklama;
                existing.alinmasiGerekenOnlemler = incoming.alinmasiGerekenOnlemler;
                existing.oncelik = incoming.oncelik;
                existing.updatedUserId = userId;
                existing.updatedDate = DateTime.Now;

                Data.Models.ISGAksiyonTakipTable saved = await Update(existing);
                return _mapper.Map<Data.ResponseModels.ISGAksiyonTakipTableSaveDto>(saved);
            }

            public async Task<Data.ResponseModels.ISGAksiyonTakipTableSaveDto> saveTakip(ISGAksiyonTakipTableSaveDto? entity, int? sapBildirim, int userId)
            {
                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration,_env, _mapper);
                AdminUser user = bllAdminUsers.GetByID(userId)
                    ?? throw new KeyNotFoundException($"{userId} id'li kullanıcı bulunamadı.");
                Data.Models.ISGAksiyonTakipTable entitysave;
                if (entity.id == null)
                {
                    entitysave = _mapper.Map<Data.Models.ISGAksiyonTakipTable>(entity);
                    entitysave.createdUserId = user.Id;
                    entitysave.createdDate = DateTime.Now;
                    entitysave.enabled = true;
                    entitysave = await Add(entitysave);
                }
                else
                {
                    Data.Models.ISGAksiyonTakipTable existing = GetByIDAll(entity.id.Value)
                        ?? throw new KeyNotFoundException($"{entity.id.Value} id'li İSG takip kaydı bulunamadı.");
                    _mapper.Map(entity, existing);
                    existing.updatedUserId = user.Id;
                    existing.updatedDate = DateTime.Now;
                    entitysave = await Update(existing);
                }
                
                foreach (int responsibleUserId in ParseResponsibleUserIds(entitysave.aksiyonSorumlulari))
                {
                        AdminUser userISG = bllAdminUsers.GetByID(responsibleUserId)
                            ?? throw new KeyNotFoundException($"{responsibleUserId} id'li aksiyon sorumlusu bulunamadı.");

                        EmailMessage msg1 = new EmailMessage();
                        msg1.subject=(entitysave.aksiyonId.ToString() + " nolu İSG talebine açılmış İSG İş Bildirimi");
                        msg1.toAddress=userISG.email;
                        msg1.plannedDate=DateTime.Now;

                        BLLActions.EmailReaderFile
                                   bllEmailReaderFile =
                                       new BLLActions.EmailReaderFile();

                        msg1.emailText =
                            bllEmailReaderFile
                                .BuildEmailTemplate(_configuration, _env,userISG.name,
                                entitysave.aksiyonId.ToString() + " No'lu isg talebine aksiyon girilmiştir.<br /><br /> Açıklama:"
                                + entitysave.kisaAciklama + "<br /><br />Alınması Gereken Önlemler:" + entitysave.alinmasiGerekenOnlemler +
                                " <br /><br />Saygılarımızla.");

                
                        msg1.isSent=false;

                        BLLActions.EmailMessages bllEmailMessages = new BLLActions.EmailMessages(_configuration, _env);
                        await bllEmailMessages.Add(msg1, userId);
                }
                if (sapBildirim == 1)
                {
                    try
                    {
                        BLLActions.Companies bllCompanies = new BLLActions.Companies(_configuration, _env, _mapper);
                        Company company = bllCompanies.getById(user.companyId);
                        BLLActions.SAPConnectionData bllSapConnection = new BLLActions.SAPConnectionData(_configuration, _env);
                        using SapConnection? sapConn = bllSapConnection.sapConnection(_configuration, _env);
                        if (sapConn != null)
                           {
                            sapConn.Connect();
                            try
                            {
                                ISapFunction sapFunction = sapConn.CreateFunction("ZWEBIISGAKSIYON");
                                sapFunction.Invoke(
                                    input: new ISGAksiyonTakipTableInputParams
                                    {
                                        SHORT_TEXT = HtmlToText(entitysave.kisaAciklama ?? string.Empty),
                                        PRIORITY = entitysave.oncelik.ToString(),
                                        NOTIF_DATE = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
                                        NOTIFTIME = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
                                        REPORTEDBY = user.username,
                                        PLANPLANT = company.vkorg,
                                        TEXT_LINE = HtmlToText(entitysave.alinmasiGerekenOnlemler)
                                    });
                            }
                            finally
                            {
                                sapConn.Disconnect();
                            }
                        }
                    }
                    catch (Exception exception)
                    {
                        // Java akışındaki gibi SAP hatası kaydedilmiş İSG takibini başarısız göstermemelidir.
                        Console.WriteLine($"İSG SAP bildirimi oluşturulamadı: {exception.Message}");
                    }
                }
                return _mapper.Map<ISGAksiyonTakipTableSaveDto>(entitysave);


            }


            private static List<int> ParseResponsibleUserIds(string? responsibleUsers)
            {
                if (string.IsNullOrWhiteSpace(responsibleUsers))
                {
                    return new List<int>();
                }

                return responsibleUsers
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(value => value.Replace("[", string.Empty).Replace("]", string.Empty))
                    .Select(value => int.TryParse(value, out int userId) ? (int?)userId : null)
                    .Where(userId => userId.HasValue)
                    .Select(userId => userId!.Value)
                    .Distinct()
                    .ToList();
            }

            private static string HtmlToText(string? html)
            {
                if (string.IsNullOrWhiteSpace(html))
                {
                    return string.Empty;
                }

                string text = Regex.Replace(
                    html,
                    @"<(script|style)\b[^>]*>.*?</\1>",
                    string.Empty,
                    RegexOptions.IgnoreCase | RegexOptions.Singleline);

                text = Regex.Replace(
                    text,
                    @"<br\s*/?>",
                    Environment.NewLine,
                    RegexOptions.IgnoreCase);

                text = Regex.Replace(
                    text,
                    @"</p\s*>",
                    Environment.NewLine,
                    RegexOptions.IgnoreCase);

                text = Regex.Replace(
                    text,
                    @"<[^>]+>",
                    string.Empty);

                text = WebUtility.HtmlDecode(text);

                return text.Trim();
            }
        }
    }
}
