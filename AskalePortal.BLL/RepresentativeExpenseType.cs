using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class RepresentativeExpenseType : BaseBLL<AskalePortal.Data.Models.RepresentativeExpenseType>
        {
            public RepresentativeExpenseType(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
            {
            }

            public async Task<Data.Models.RepresentativeExpenseType> Save(
                Data.Models.RepresentativeExpenseType entity,
                int userId)
            {
                if (string.IsNullOrWhiteSpace(entity.typeName))
                    throw new InvalidOperationException("Temsili harcama türü adı zorunludur.");

                if (entity.Id == 0)
                {
                    entity.enabled = true;
                    entity.createdDate = DateTime.Now;
                    entity.createdUserId = userId;
                    return await Add(entity)
                        ?? throw new InvalidOperationException("Temsili harcama türü kaydedilemedi.");
                }

                Data.Models.RepresentativeExpenseType existing = GetByID(entity.Id)
                    ?? throw new InvalidOperationException("Temsili harcama türü bulunamadı.");
                existing.typeName = entity.typeName.Trim();
                existing.enabled = true;
                existing.updatedDate = DateTime.Now;
                existing.updatedUserId = userId;
                return await Update(existing);
            }

            public async Task<int> DeleteTemporaryAsync(int id, int userId)
            {
                Data.Models.RepresentativeExpenseType existing = GetByID(id)
                    ?? throw new InvalidOperationException("Temsili harcama türü bulunamadı.");
                existing.enabled = false;
                existing.updatedDate = DateTime.Now;
                existing.updatedUserId = userId;
                await Update(existing);
                return 1;
            }
        }
    }
}
