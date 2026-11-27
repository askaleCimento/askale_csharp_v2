using AskalePortal.Constants;
using AskalePortal.Data.Models;
using AutoMapper;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Reporting.Map.WebForms.BingMaps;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class EmailReaderFile
        {
            private static string ReadTemplate(
                IConfiguration configuration,
                IWebHostEnvironment env,
                string templateName)
            {
                string? configuredBasePath = configuration["EmailTemplates:BasePath"];
                string basePath = string.IsNullOrWhiteSpace(configuredBasePath)
                    ? Path.Combine(AppContext.BaseDirectory, "templates", "Email")
                    : Path.IsPathRooted(configuredBasePath)
                        ? Path.GetFullPath(configuredBasePath)
                        : Path.GetFullPath(Path.Combine(env.ContentRootPath, configuredBasePath));

                string safeTemplateName = Path.GetFileName(templateName);
                return File.ReadAllText(Path.Combine(basePath, safeTemplateName), Encoding.UTF8);
            }

            public string BuildEmailTemplate(IConfiguration _configuration, IWebHostEnvironment env, string title, string description)
            {
                string content = ReadTemplate(_configuration, env, "email.html");
                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");
                content = content.Replace("{description}", description);
                content = content.Replace("{title}", title);

                return content;

            }

            public string CreditEmailTemplate(IConfiguration _configuration, IWebHostEnvironment env, string title, string firstUser, string kunnr, string name1,
                string klimk, string amount, string description, string ok_link, string no_link)
            {

                string content = ReadTemplate(_configuration, env, "emailCredit.html");

                content = ReplaceThymeleafText(content, "title", title);
                content = ReplaceThymeleafText(content, "firstUser", firstUser);
                content = ReplaceThymeleafText(content, "kunnr", kunnr);
                content = ReplaceThymeleafText(content, "name1", name1);
                content = ReplaceThymeleafText(content, "klimk", klimk);
                content = ReplaceThymeleafText(content, "amount", amount);
                content = ReplaceThymeleafText(content, "description", description);
                content = ReplaceThymeleafLink(content, "okLink", ok_link);
                content = ReplaceThymeleafLink(content, "noLink", no_link);


                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");

                return content;

            }


            public string VadeEmailTemplate(IConfiguration _configuration, IWebHostEnvironment env,
               string title, string firstUser, string kunnr, string name1, string belnr, string zfbdt,
            string newValue, string description, string ok_link, string no_link)
            {

                string content = ReadTemplate(_configuration, env, "emailVade.html");

                content = ReplaceThymeleafText(content, "title", title);
                content = ReplaceThymeleafText(content, "firstUser", firstUser);
                content = ReplaceThymeleafText(content, "kunnr", kunnr);
                content = ReplaceThymeleafText(content, "name1", name1);
                content = ReplaceThymeleafText(content, "belnr", belnr);
                content = ReplaceThymeleafText(content, "zfbdt", zfbdt);
                content = ReplaceThymeleafText(content, "newValue", newValue);
                content = ReplaceThymeleafText(content, "description", description);
                content = ReplaceThymeleafLink(content, "okLink", ok_link);
                content = ReplaceThymeleafLink(content, "noLink", no_link);


                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");

                return content;

            }

            public string CreateSozlesmeMailString(IConfiguration _configuration, IWebHostEnvironment env, string title, int Id, string VTEXT, string SozlesmeCinsi, string FirmaAdi, string SozlesmeKonusu, string Aciklama, string SozlesmeTutari, string BitisTarihi)
            {
                string content = ReadTemplate(_configuration, env, "emailSozlesme.html");
                content = content.Replace("{title}", title);
                content = content.Replace("{Id}", Id.ToString());
                content = content.Replace("{VTEXT}", VTEXT);
                content = content.Replace("{SozlesmeCinsi}", SozlesmeCinsi);
                content = content.Replace("{FirmaAdi}", FirmaAdi);
                content = content.Replace("{SozlesmeKonusu}", SozlesmeKonusu);
                content = content.Replace("{Aciklama}", Aciklama);
                content = content.Replace("{SozlesmeTutari}", SozlesmeTutari);
                content = content.Replace("{BitisTarihi}", BitisTarihi);
                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");
                return content;
            }


            public string CreateIsTakipMailString(IConfiguration _configuration, IWebHostEnvironment env, IMapper mapper, string title, Data.Models.SureliIsTakipTable entity)
            {
                string content = ReadTemplate(_configuration, env, "emailIsTakip.html");
                content = content.Replace("{title}", title);
                content = content.Replace("{Id}", entity.Id.ToString());
                content = content.Replace("{IsinTanimi}", entity.isinTanimi.ToString());
                content = content.Replace("{BaslamaTarihi}", entity.baslamaTarihi.ToShortDateString());
                string[] idlers = entity.takipSorumlusu.Split(',');
                string InternalAuditor = "";
                BLLActions.AdminUsers bllAdminusers = new BLLActions.AdminUsers(_configuration, env, mapper);
                foreach (var item in idlers)
                {

                    int id = Convert.ToInt32(item);
                    InternalAuditor += bllAdminusers.GetByID(id)?.name + ",";
                }
                InternalAuditor = InternalAuditor.Remove(InternalAuditor.Length - 1);

                content = content.Replace("{TakipSorumlusu}", InternalAuditor);
                content = content.Replace("{SurekliMi}", entity.terminTarihi.ToShortDateString());
                string[] idler = entity.muhattaplar.Split(',');
                string Muhattablar = "";

                foreach (var item in idler)
                {

                    int id = Convert.ToInt32(item);
                    Muhattablar += bllAdminusers.GetByID(id)?.name + ",";
                }
                Muhattablar = Muhattablar.Remove(Muhattablar.Length - 1);
                content = content.Replace("{Muhattaplar}", Muhattablar);
                content = content.Replace("{Tamamlandı}", entity.tamamlandi == true ? "Tamamlandı" : "Tamamlanmadı");
                content = content.Replace("{Aciklama}", entity.aciklama);
                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");
                return content;
            }

            public string getMusteriEmailText(IConfiguration _configuration, IWebHostEnvironment env, Data.Models.MusteriSikayetForm entity, string companyName, string sikayetTipi,
        string categoryName, string createdUserName, List<AttachedFile> attachedFiles)
            {
                string content = ReadTemplate(_configuration, env, "emailMusteriSikayet.html");
                string attachedFilesHtml = attachedFiles != null && attachedFiles.Count > 0
                    ? "<ul>" + string.Join(
                        string.Empty,
                        attachedFiles.Select(file =>
                            $"<li>{WebUtility.HtmlEncode(file.title ?? file.filePath)}</li>")) + "</ul>"
                    : "-";

                content = content.Replace("{title}", "Müşteri Şikayet Talebi");
                content = content.Replace("{Id}", entity.Id.ToString());
                content = content.Replace("{FabrikaAdi}", companyName.ToString());
                content = content.Replace("{CategoryName}", categoryName);
                content = content.Replace("{MusteriKodu}", entity.musteriKodu);
                content = content.Replace("{MusteriAdi}", entity.musteriAdi);
                content = content.Replace("{SikayetTipi}", sikayetTipi);
                content = content.Replace("{MalzemeTuru}", entity.malzemeTuru);
                content = content.Replace("{MalzemeMiktari}", entity.malzemeMiktari.ToString());
                content = content.Replace("{MusteriTemsilcisi}", entity.musteriTemsilcisi.ToString());
                content = content.Replace("{MusteriTel}", entity.musteriTel.ToString());
                content = content.Replace("{MusteriEmail}", entity.musteriEmail.ToString());
                content = content.Replace("{name}", createdUserName);
                content = content.Replace("{createdDate}", entity.createdDate.ToString("dd.MM.yyyy"));
                content = content.Replace("{description}", entity.description.ToString());
                content = content.Replace("{attachedFiles}", attachedFilesHtml);
                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");
                content = content.Replace("{okLink}", CommonConstants.OkNoLinks.OK_LINK);
                content = content.Replace("{noLink}", CommonConstants.OkNoLinks.NO_LINK);
                return content;

            }
            public string IsgAksiyonEmailTemplate(IConfiguration _configuration, IWebHostEnvironment env, string title, string description)
            {
                string content = ReadTemplate(_configuration, env, "emailIsg.html");

                content = ReplaceThymeleafText(content, "title", title);
                content = ReplaceThymeleafText(content, "description", description);
                content = ReplaceThymeleafText(content, "footer", "Copyright © 2016 Aşkale Çimento");
                return content;
            }

            public string buildVade(IConfiguration configuration, IWebHostEnvironment env, string title, string firstUser, string kunnr, string name1, string belnr, string zfbdt,
                   string newValue, string description, string ok_link, string no_link)
            {
                string content = ReadTemplate(configuration, env, "emailVade.html");

                content = ReplaceThymeleafText(content, "title", title);
                content = ReplaceThymeleafText(content, "firstUser", firstUser);
                content = ReplaceThymeleafText(content, "kunnr", kunnr);
                content = ReplaceThymeleafText(content, "name1", name1);
                content = ReplaceThymeleafText(content, "belnr", belnr);
                content = ReplaceThymeleafText(content, "zfbdt", zfbdt);
                content = ReplaceThymeleafText(content, "newValue", newValue);
                content = ReplaceThymeleafText(content, "description", description);
                content = ReplaceThymeleafLink(content, "okLink", ok_link);
                content = ReplaceThymeleafLink(content, "noLink", no_link);


                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");

                return content;
            }
            public string buildCredit(IConfiguration _configuration, IWebHostEnvironment _env, string title, string firstUser, string kunnr, string name1, string klimk, string amount,
                 string description, string ok_link, string no_link)
            {

                string content = ReadTemplate(_configuration, _env, "emailCredit.html");

                content = ReplaceThymeleafText(content, "title", title);
                content = ReplaceThymeleafText(content, "firstUser", firstUser);
                content = ReplaceThymeleafText(content, "kunnr", kunnr);
                content = ReplaceThymeleafText(content, "name1", name1);
                content = ReplaceThymeleafText(content, "klimk", klimk);
                content = ReplaceThymeleafText(content, "amount", amount);
                content = ReplaceThymeleafText(content, "description", description);
                content = ReplaceThymeleafLink(content, "okLink", ok_link);
                content = ReplaceThymeleafLink(content, "noLink", no_link);


                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");

                return content;


            }

            public static string ReplaceThymeleafText(string content, string key, string value)
            {
                string pattern = $@"(?<open><(?<tag>[A-Za-z0-9]+)\b[^>]*?)\s+th:(?<unescaped>u)?text=""\$\{{{Regex.Escape(key)}\}}""(?<openEnd>[^>]*>).*?(?<close></\k<tag>>)";
                return Regex.Replace(content, pattern, match =>
                    match.Groups["open"].Value
                    + match.Groups["openEnd"].Value
                    + (match.Groups["unescaped"].Success
                        ? value ?? string.Empty
                        : WebUtility.HtmlEncode(value ?? string.Empty))
                    + match.Groups["close"].Value,
                    RegexOptions.Singleline);
            }

            public static string ReplaceThymeleafLink(string content, string key, string value)
            {
                string encodedValue = WebUtility.HtmlEncode(value ?? string.Empty);
                return content.Replace($"th:href=\"${{{key}}}\"", $"href=\"{encodedValue}\"");
            }

            public string CreateMailString(IConfiguration configuration, IWebHostEnvironment env, string title, string description)
            {
                string content = ReadTemplate(configuration, env, "email.html");
                content = content.Replace("{title}", title);
                content = content.Replace("{description}", description);
                content = content.Replace("{footer}", "Copyright &copy; 2016 Aşkale Çimento");
                return content;
            }

        }
    }
}
