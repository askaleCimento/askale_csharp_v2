using AskalePortal.Data.Models;
using AskalePortal.Data.SAP.OutputParams;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class ActiveProcessInvoices : BaseBLL<AskalePortal.Data.Models.ActiveProcessInvoice>
        {
            private IConfiguration _configuration;
            private IWebHostEnvironment _env;
            private IMapper _mapper;
            public ActiveProcessInvoices(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper) : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
                _mapper = mapper;
            }

            public List<ActiveProcessInvoice> getByActiveProcessId(int activeProcessId)
            {
                List<ActiveProcessInvoice> liste = dal.Get(u => u.enabled == true && u.activeProcessId == activeProcessId).ToList();
                return liste;
            }

            public async Task<bool> saveActiveProcessInvoice(List<CustomerDocumentDto> listCustomerDocumentSap, int activeProcessId, int userId)
            {
                await using var transaction = await dal.dB.Database.BeginTransactionAsync();
                try
                {
                    foreach (CustomerDocumentDto customerDocumentDto in listCustomerDocumentSap)
                    {
                        ActiveProcessInvoice activeProcessInvoice = new ActiveProcessInvoice();
                        activeProcessInvoice.activeProcessId = activeProcessId;
                        activeProcessInvoice.belnr = customerDocumentDto.BELNR;
                        activeProcessInvoice.bldat = customerDocumentDto.BLDAT;
                        activeProcessInvoice.bukrs = customerDocumentDto.BUKRS;
                        activeProcessInvoice.createdDate = DateTime.Now;
                        activeProcessInvoice.createdUserId = userId;
                        activeProcessInvoice.dagitimkanali = "";
                        activeProcessInvoice.dmshb = ParseNullableSapDouble(customerDocumentDto.DMSHB);
                        activeProcessInvoice.enabled = true;
                        activeProcessInvoice.faedt = customerDocumentDto.FAEDT;
                        activeProcessInvoice.gjahr = int.TryParse(
                            customerDocumentDto.GJAHR,
                            NumberStyles.Integer,
                            CultureInfo.InvariantCulture,
                            out int fiscalYear)
                            ? fiscalYear
                            : null;
                        activeProcessInvoice.zterm = customerDocumentDto.ZTERM;
                        await Add(activeProcessInvoice);

                    }
                    await transaction.CommitAsync();
                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    return false;
                }

            }

            private static double? ParseNullableSapDouble(string? value)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return null;
                }

                if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out double invariantValue))
                {
                    return invariantValue;
                }

                if (double.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out double currentValue))
                {
                    return currentValue;
                }

                throw new FormatException($"SAP fatura tutarı sayısal değil: '{value}'.");
            }

        }
    }
}
