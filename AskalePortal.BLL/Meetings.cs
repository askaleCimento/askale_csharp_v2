#nullable disable warnings // Legacy code: nullable annotations are incomplete.
using AskalePortal.Data.ResponseModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class Meetings : BaseBLL<AskalePortal.Data.Models.Meeting>
        {
            public Meetings(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
            {
            }
            #region GetAll

            public override List<AskalePortal.Data.Models.Meeting> GetAll()
            {
                var q = dal.Get(k =>  k.enabled == true)
                                     .OrderByDescending(k=>k.meetingDate);
                return q.ToList();
            }

            #endregion GetAll

            public List<MeetingSaveDto> gelAllDto()
            {
                var q = dal.Get(u => u.enabled == true).OrderByDescending(u => u.Id).Select(u => new MeetingSaveDto
                {
                    createdDate = u.createdDate.HasValue
    ? u.createdDate.Value.ToString("dd.MM.yyyy HH:ss")
    : "",
                    enabled = u.enabled,
                    createdUserId = u.createdUserId,
                    id = u.Id,
                    meetingDate = u.meetingDate.HasValue
    ? u.meetingDate.Value.ToString("dd.MM.yyyy HH:ss")
    : "",
                    meetingPlace = u.meetingPlace,
                    updateDate = u.updatedDate.ToString(),
                    updatedUserId = u.updatedUserId,
                    users = u.users,

                });
                return q.ToList();
            }

            #region GetByDate

            public List<AskalePortal.Data.Models.Meeting> GetByDate(DateTime dt)
            {
                var q = dal.Get(k => k.meetingDate.Value.Date == dt.Date && k.enabled == true)
                                     .OrderByDescending(k => k.meetingDate);
                return q.ToList();
            }

            #endregion GetByDate
        }

    
    }
}