using AskalePortal.Data.Models;
using AskalePortal.Data.ResponseModels;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class ApprovalProcessDetails : BaseBLL<AskalePortal.Data.Models.ApprovalProcessDetail>
        {
            private readonly IMapper _mapper;
            public ApprovalProcessDetails(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper) : base(configuration, env)
            {
                _mapper = mapper;
            }
            #region GetAll

            public async Task<List<AskalePortal.Data.Models.ApprovalProcessDetail>> GetAll(int processId)
            {
                List<AskalePortal.Data.Models.ApprovalProcessDetail> list = dal.Get(k => k.processId == processId && k.enabled == true).OrderBy(k => k.dataOrder).ToList();
                for (int i = 0; i < list.Count; i++)
                {

                    ApprovalProcessDetail approvalProcessDetail = list[i];
                    approvalProcessDetail.dataOrder = (i + 1);
                    await Update(approvalProcessDetail);
                }
                return list;
            }

            public int? GetFirstUser(int processId)
            {
                var q = dal.Get(k => k.processId == processId && k.enabled == true).OrderBy(k => k.dataOrder).FirstOrDefault();
                if (q == null)
                    return null;
                else
                    return q.userId;
            }

            public int? GetNextUserId(int currentUserId, int processId)
            {
                var q = dal.Get(k => k.processId == processId && k.enabled == true).OrderBy(k => k.dataOrder).ToList();
                var currentUsersOrder = q.Where(c => c.userId == currentUserId).FirstOrDefault();
                var nextUser = q.Where(c => c.dataOrder > currentUsersOrder?.dataOrder).OrderBy(k => k.dataOrder).FirstOrDefault();

                if (nextUser == null)
                    return null;
                else
                    return nextUser.userId;
            }
            public int? GetLastUser(int dataOrder, int processId)
            {
                var nextUser = dal.Get(k => k.processId == processId && k.enabled == true && k.dataOrder == dataOrder).OrderBy(k => k.dataOrder).FirstOrDefault();
                return nextUser?.userId;
            }
            public List<AskalePortal.Data.Models.ApprovalProcessDetail> GetAll(int processId, int userId)
            {
                var q = dal.Get(k => k.processId == processId && k.userId == userId && k.enabled == true).OrderBy(k => k.dataOrder);

                return q.ToList();
            }

            public int GetUser(int companyId, int typeId)
            {

                return dal.Get(u => u.process.companyId == companyId && u.process.typeId == typeId && u.enabled == true).FirstOrDefault()!.userId;
            }

            public List<ApprovalProcessDetail> GetByUserId(int vekaletverenId)
            {
                return dal.Get(u => u.userId == vekaletverenId && u.enabled == true).ToList();
            }

            public int? GetNextUserId(int currentUserId, int processId, decimal newvalue)
            {
                var q = dal.Get(k => k.processId == processId && k.deger <= newvalue && k.enabled == true).OrderBy(k => k.dataOrder).ToList();
                var currentUsersOrder = q.Where(c => c.userId == currentUserId).FirstOrDefault();
                var nextUser = q.Where(c => c.dataOrder > currentUsersOrder?.dataOrder).OrderBy(k => k.dataOrder).FirstOrDefault();

                if (nextUser == null)
                    return null;
                else
                    return nextUser.userId;
            }

            public List<ApprovalProcessDetail> findByProcessIdAndEnabled(int processId, bool enabled)
            {
                var list = dal.Get(u => u.processId == processId && u.enabled == enabled)
                    .OrderBy(u => u.dataOrder).ToList();
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].dataOrder = i + 1;
                    Update(list[i]).GetAwaiter().GetResult();
                }
                return dal.Get(u => u.processId == processId && u.enabled == enabled)
                    .OrderBy(u => u.dataOrder).ToList();
            }

            public List<ApprovalProcessDetail> findByProcessIdAndEnabledOrderByDataOrderAsc(int processId)
            {
                return dal.Get(u => u.enabled && u.processId == processId).OrderBy(k => k.dataOrder).ToList() ?? [];
            }

            public AdminUser? GetNextUser(int? currentUserId, int? processId, bool enabled)
            {
                ApprovalProcessDetail approvalProcessDetail = dal.Get(u => u.userId == currentUserId && u.processId == processId && u.enabled == enabled).Single();
                int newDataOrder = approvalProcessDetail.dataOrder + 1;

                AdminUser? nextUser = dal.Get(b =>
        b.processId == processId &&
        b.dataOrder == newDataOrder &&
        b.enabled == enabled &&
        b.user.enabled == enabled
    )
    .Select(b => b.user)
    .SingleOrDefault();

                return nextUser;
            }

            public ApprovalProcessDetail? findByUserIdAndProcessIdAndEnabled(int currentUserId, int processId, bool enabled)
            {
                return dal.Get(u => u.userId == currentUserId && u.processId == processId && u.enabled == enabled).SingleOrDefault();
            }

            public ApprovalProcessDetail? findByProcessIdAndDataOrderAndEnabled(int processId, int dataOrder, bool enabled)
            {
                return dal.Get(u => u.processId == processId && u.dataOrder == dataOrder && u.enabled == enabled).SingleOrDefault();
            }

            internal ApprovalProcessDetail? findByProcessIdAndUserIdAndEnabled(int approvalProcessId, int userId, bool enabled)
            {
                return dal.Get(u => u.processId == approvalProcessId && u.userId == userId && u.enabled == enabled).SingleOrDefault();
            }

            public async Task<bool> changeOrder(int processId, int oldIndex, int newIndex)
            {
                try
                {
                    ApprovalProcessDetail? approvalProcessDetailFirst = dal.Get(u => u.processId == processId && u.dataOrder == oldIndex && u.enabled == true).FirstOrDefault();
                    if (approvalProcessDetailFirst != null)
                    {
                        ApprovalProcessDetail? approvalProcessDetailSecond = dal.Get(u => u.processId == processId && u.dataOrder == newIndex && u.enabled == true).FirstOrDefault();
                        if (approvalProcessDetailSecond != null)
                        {
                            approvalProcessDetailFirst.dataOrder = newIndex;
                            await Update(approvalProcessDetailFirst);
                            approvalProcessDetailSecond.dataOrder = oldIndex;
                            await Update(approvalProcessDetailSecond);
                            return true;
                        }
                        else
                        {
                            return false;
                        }


                    }
                    else
                    {
                        return false;
                    }


                }
                catch (Exception)
                {
                    return false;
                }
            }

            public async Task<ApprovalProcessDetailSaveDto> save(ApprovalProcessDetailSaveDto entity, int userId)
            {
                if (entity.id == null)
                {
                    entity.createdUserId = userId;
                    entity.createdDate = DateTime.Now.ToString();

                    ApprovalProcessDetail? approvalProcessDetail = dal.Get(u => u.processId == entity.processId && u.enabled == true).OrderByDescending(u => u.dataOrder).FirstOrDefault();

                    if (approvalProcessDetail == null)
                    {
                        entity.dataOrder = 1;
                    }
                    else
                    {
                        int dataOrder = approvalProcessDetail.dataOrder;
                        entity.dataOrder = dataOrder + 1;
                    }
                    ApprovalProcessDetail? savedData = await Add(_mapper.Map<ApprovalProcessDetail>(entity));
                    return _mapper.Map<ApprovalProcessDetailSaveDto>(savedData);
                }
                else
                {
                    entity.updatedUserId = userId;
                    entity.updateDate = DateTime.Now.ToString();
                    await Update(_mapper.Map<ApprovalProcessDetail>(entity));
                    return entity;
                }

            }

            public async Task<BulkApprovalProcessTemplateDto> GetBulkTemplate(int typeId)
            {
                var processIds = await dal.dB.ApprovalProcess
                    .AsNoTracking()
                    .Where(process => process.enabled && process.typeId == typeId)
                    .OrderBy(process => process.companyId)
                    .ThenBy(process => process.dagitimKanali)
                    .ThenBy(process => process.Id)
                    .Select(process => process.Id)
                    .ToListAsync();

                if (processIds.Count == 0)
                {
                    return new BulkApprovalProcessTemplateDto
                    {
                        typeId = typeId,
                        allProcessesMatch = true
                    };
                }

                var details = await dal.dB.ApprovalProcessDetail
                    .AsNoTracking()
                    .Where(detail => detail.enabled && processIds.Contains(detail.processId))
                    .OrderBy(detail => detail.dataOrder)
                    .ThenBy(detail => detail.Id)
                    .Select(detail => new { detail.processId, detail.userId })
                    .ToListAsync();

                var sequences = processIds
                    .Select(processId => new
                    {
                        processId,
                        userIds = details
                            .Where(detail => detail.processId == processId)
                            .Select(detail => detail.userId)
                            .Distinct()
                            .ToList()
                    })
                    .ToList();

                var representative = sequences
                    .GroupBy(sequence => string.Join(",", sequence.userIds))
                    .OrderByDescending(group => group.Count())
                    .ThenBy(group => group.Min(sequence => sequence.processId))
                    .Select(group => group.First())
                    .First();

                return new BulkApprovalProcessTemplateDto
                {
                    typeId = typeId,
                    processCount = processIds.Count,
                    referenceProcessId = representative.processId,
                    userIds = representative.userIds,
                    allProcessesMatch = sequences
                        .Select(sequence => string.Join(",", sequence.userIds))
                        .Distinct()
                        .Count() == 1
                };
            }

            public async Task<int> ApplyBulkApprovers(
                int typeId,
                IReadOnlyCollection<int> requestedUserIds,
                int updatedUserId)
            {
                if (typeId <= 0)
                {
                    throw new ArgumentException("Geçerli bir süreç türü seçilmelidir.", nameof(typeId));
                }

                if (requestedUserIds.Any(id => id <= 0))
                {
                    throw new ArgumentException("Geçersiz onaylayıcı seçimi.", nameof(requestedUserIds));
                }

                var userIds = requestedUserIds.Distinct().ToList();

                if (userIds.Count == 0)
                {
                    throw new ArgumentException("En az bir onaylayıcı seçilmelidir.", nameof(requestedUserIds));
                }

                if (userIds.Count != requestedUserIds.Count)
                {
                    throw new ArgumentException("Aynı kullanıcı onay sırasına birden fazla kez eklenemez.", nameof(requestedUserIds));
                }

                if (userIds.Count > 100)
                {
                    throw new ArgumentException("Bir süreçte en fazla 100 onaylayıcı bulunabilir.", nameof(requestedUserIds));
                }

                var processTypeExists = await dal.dB.ApprovalProcessType
                    .AsNoTracking()
                    .AnyAsync(type => type.Id == typeId && type.enabled);
                if (!processTypeExists)
                {
                    throw new ArgumentException("Seçilen süreç türü bulunamadı veya pasif.", nameof(typeId));
                }

                var enabledUserIds = await dal.dB.AdminUser
                    .AsNoTracking()
                    .Where(user => user.enabled && userIds.Contains(user.Id))
                    .Select(user => user.Id)
                    .ToListAsync();
                if (enabledUserIds.Count != userIds.Count)
                {
                    throw new ArgumentException("Seçilen onaylayıcılardan biri bulunamadı veya pasif.", nameof(requestedUserIds));
                }

                var processes = await dal.dB.ApprovalProcess
                    .Where(process => process.enabled && process.typeId == typeId)
                    .OrderBy(process => process.Id)
                    .ToListAsync();
                if (processes.Count == 0)
                {
                    throw new InvalidOperationException("Seçilen tür için güncellenecek aktif süreç bulunamadı.");
                }

                await using var transaction = await dal.dB.Database.BeginTransactionAsync();
                try
                {
                    var processIds = processes.Select(process => process.Id).ToList();
                    var existingDetails = await dal.dB.ApprovalProcessDetail
                        .Where(detail => processIds.Contains(detail.processId) && detail.enabled)
                        .OrderBy(detail => detail.processId)
                        .ThenBy(detail => detail.dataOrder)
                        .ThenBy(detail => detail.Id)
                        .ToListAsync();
                    var now = DateTime.Now;

                    foreach (var process in processes)
                    {
                        var processDetails = existingDetails
                            .Where(detail => detail.processId == process.Id)
                            .ToList();

                        for (var index = 0; index < userIds.Count; index++)
                        {
                            if (index < processDetails.Count)
                            {
                                var detail = processDetails[index];
                                var userChanged = detail.userId != userIds[index];
                                detail.userId = userIds[index];
                                detail.dataOrder = index + 1;
                                detail.updatedDate = now;
                                detail.updatedUserId = updatedUserId;
                                if (userChanged)
                                {
                                    detail.vekaletId = null;
                                }
                            }
                            else
                            {
                                dal.dB.ApprovalProcessDetail.Add(new ApprovalProcessDetail
                                {
                                    processId = process.Id,
                                    userId = userIds[index],
                                    deger = 0,
                                    dataOrder = index + 1,
                                    enabled = true,
                                    createdDate = now,
                                    createdUserId = updatedUserId
                                });
                            }
                        }

                        foreach (var obsoleteDetail in processDetails.Skip(userIds.Count))
                        {
                            obsoleteDetail.enabled = false;
                            obsoleteDetail.updatedDate = now;
                            obsoleteDetail.updatedUserId = updatedUserId;
                        }
                    }

                    await dal.dB.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return processes.Count;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }


            #endregion GetAll
        }
    }
}
