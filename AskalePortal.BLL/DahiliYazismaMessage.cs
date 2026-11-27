using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class DahiliYazismaMessage : BaseBLL<AskalePortal.Data.Models.DahiliYazismaMessage>
        {
            public DahiliYazismaMessage(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
            {
            }

            public async Task<AskalePortal.Data.Models.DahiliYazismaMessage?> Add(
                AskalePortal.Data.Models.DahiliYazismaMessage entity,
                int userId)
            {
                if (entity.Id == 0)
                {
                    entity.createdDate = DateTime.Now;
                    entity.createdUserId = userId;
                }
                else
                {
                    entity.updatedDate = DateTime.Now;
                    entity.updatedUserId = userId;
                }

                return await base.Add(entity);
            }
            public bool GetByDahiliIdAndUserId(int dahiliYazismaId, int userId)
            {
               return dal.Get(u => u.enabled == true && u.userId == userId && u.dahiliYazismaId == dahiliYazismaId).Any();
            }
            public List<AskalePortal.Data.Models.DahiliYazismaMessage> GetAllById(int dahiliYazismaId,bool showAll)
            {
                return dal.Get(u => u.enabled == true  && u.dahiliYazismaId == dahiliYazismaId && u.showAll==showAll).OrderBy(u => u.createdDate).ToList();
            }
            public List<AskalePortal.Data.Models.DahiliYazismaMessage> GetAllById(int dahiliYazismaId)
            {
                return dal.Get(u => u.enabled == true && u.dahiliYazismaId == dahiliYazismaId).OrderBy(u=>u.createdDate).ToList();
            }

          
        }
    }
}
