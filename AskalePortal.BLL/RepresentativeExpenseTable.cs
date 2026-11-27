using AskalePortal.Constants;
using AskalePortal.Data.Models;
using AskalePortal.Data.ReportDataset;
using AskalePortal.Data.RequestModel;
using AskalePortal.Data.RequestParams;
using AskalePortal.Data.ResponseModels;
using AskalePortal.Data.ResponseParams;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.Text.RegularExpressions;
using System.Net;
using System.Data;
using Microsoft.Reporting.NETCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;


namespace AskalePortal.BLL
{
    public partial class BLLActions
    {
        public class RepresentativeExpenseTable : BaseBLL<AskalePortal.Data.Models.RepresentativeExpenseTable>
        {
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _env;
            private readonly IMapper _mapper;
            public RepresentativeExpenseTable(IConfiguration configuration, IWebHostEnvironment env, IMapper mapper) : base(configuration, env)
            {
                _configuration = configuration;
                _env = env;
                _mapper = mapper;
            }

            private TBll ShareContext<TBll>(TBll bll) where TBll : ISharedDbContextBLL
            {
                bll.UseDbContext(dal.dB);
                return bll;
            }

            private async Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action)
            {
                await using var transaction = await dal.dB.Database.BeginTransactionAsync();
                try
                {
                    TResult result = await action();
                    await transaction.CommitAsync();
                    return result;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }

            private async Task<int> ExecuteActionInTransactionAsync(Func<Task<int>> action)
            {
                await using var transaction = await dal.dB.Database.BeginTransactionAsync();
                try
                {
                    int result = await action();
                    if (result is 1 or 3)
                        await transaction.CommitAsync();
                    else
                        await transaction.RollbackAsync();

                    return result;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            public List<AskalePortal.Data.Models.RepresentativeExpenseTable> GetAllByUnApproved(int userId)
            {
                return dal.Get(u => u.enabled == true && u.currentStateId == 1 && u.currentUserId == userId).ToList();
            }
            public List<AskalePortal.Data.Models.RepresentativeExpenseTable> GetAllByUserId(int userId)
            {
                return dal.Get(u => u.enabled == true && u.currentStateId == 1 && u.userId == userId).ToList();
            }

            public List<AskalePortal.Data.Models.RepresentativeExpenseTable> GetAllByFinished(int userId)
            {
                return dal.Get(u => u.enabled == true && u.currentStateId != 1 && u.userId == userId).ToList();
            }

            public List<AskalePortal.Data.Models.RepresentativeExpenseTable> GetAllActive()
            {
                return dal.Get(u => u.enabled == true && u.currentStateId == 1).ToList();
            }

            public List<AskalePortal.Data.Models.RepresentativeExpenseTable> GetAllFinished()
            {
                return dal.Get(u => u.enabled == true && u.currentStateId != 1).ToList();
            }

            public int myApprovalCount(int userId)
            {
                int deger = dal.Get(k => k.enabled == true && k.currentUserId == userId && k.currentStateId == 1).Count();
                return deger;
            }

            public List<Data.Models.RepresentativeExpenseTable> findAllByCurrentUserIdAndCurrentStateIdAndEnabledAndUserId(int? userOld, int currentStateId, bool enabled, int userId)
            {
                List<Data.Models.RepresentativeExpenseTable> liste = dal.Get(u => u.currentUserId == userOld && u.currentStateId == currentStateId && u.enabled == enabled && u.userId == userId).ToList();
                return liste;
            }

            public async Task<Data.Models.RepresentativeExpenseTable> Save(RepresentativeExpenseTableSaveDto entity, int userId)
            {
                ArgumentNullException.ThrowIfNull(entity);
                return await ExecuteInTransactionAsync(() => SaveCore(entity, userId));
            }

            private async Task<Data.Models.RepresentativeExpenseTable> SaveCore(
                RepresentativeExpenseTableSaveDto entity,
                int userId)
            {
                BLLActions.AdminUsers bllAdminUsers =
                    ShareContext(new BLLActions.AdminUsers(_configuration, _env, _mapper));
                BLLActions.RepresentativeExpenseType bllType =
                    ShareContext(new BLLActions.RepresentativeExpenseType(_configuration, _env));

                if (entity.id.HasValue)
                {
                    Data.Models.RepresentativeExpenseTable existing = GetByID(entity.id.Value)
                        ?? throw new InvalidOperationException("Temsili harcama kaydı bulunamadı.");

                    int ownerId = entity.userId ?? existing.userId;
                    int typeId = entity.typeId ?? existing.typeId;
                    _ = bllAdminUsers.GetByID(ownerId)
                        ?? throw new InvalidOperationException("Harcama sahibi kullanıcı bulunamadı.");
                    _ = bllType.GetByID(typeId)
                        ?? throw new InvalidOperationException("Temsili harcama türü bulunamadı.");

                    existing.userId = ownerId;
                    existing.typeId = typeId;
                    existing.spendingTime = ParseRepresentativeDate(entity.spendingTime, existing.spendingTime);
                    existing.description = entity.description ?? existing.description;
                    existing.amount = entity.amount ?? existing.amount;
                    existing.approvedAmount = entity.approvedAmount ?? existing.approvedAmount;
                    existing.disaproveCondition = entity.disaproveCondition ?? existing.disaproveCondition;
                    if (!string.IsNullOrWhiteSpace(entity.fileNames))
                        existing.fileNames = entity.fileNames;

                    existing.enabled = true;
                    existing.updatedDate = DateTime.Now;
                    existing.updatedUserId = userId;
                    return await Update(existing);
                }

                int newOwnerId = entity.userId
                    ?? throw new InvalidOperationException("Harcama sahibi zorunludur.");
                int newTypeId = entity.typeId
                    ?? throw new InvalidOperationException("Temsili harcama türü zorunludur.");
                decimal amount = entity.amount
                    ?? throw new InvalidOperationException("Harcama tutarı zorunludur.");

                AdminUser owner = bllAdminUsers.GetByID(newOwnerId)
                    ?? throw new InvalidOperationException("Harcama sahibi kullanıcı bulunamadı.");
                AdminUser manager1 = bllAdminUsers.GetByID(owner.manager1 ?? 0)
                    ?? throw new InvalidOperationException("Harcama sahibinin birinci yöneticisi tanımlı değil.");
                _ = bllType.GetByID(newTypeId)
                    ?? throw new InvalidOperationException("Temsili harcama türü bulunamadı.");

                BLLActions.CeoTable bllCeo = ShareContext(new BLLActions.CeoTable(_configuration, _env));
                Data.Models.CeoTable ceo = bllCeo.GetCeo()
                    ?? throw new InvalidOperationException("CEO tanımı bulunamadı.");
                AdminUser ceoUser = bllAdminUsers.GetByID(ceo.userId)
                    ?? throw new InvalidOperationException("CEO kullanıcısı bulunamadı.");

                Data.Models.RepresentativeExpenseTable record = new()
                {
                    userId = newOwnerId,
                    currentUserId = manager1.Id,
                    currentStateId = 1,
                    spendingTime = ParseRepresentativeDate(entity.spendingTime, null),
                    typeId = newTypeId,
                    description = entity.description ?? string.Empty,
                    amount = amount,
                    approvedAmount = entity.approvedAmount ?? amount,
                    approval = false,
                    onaySirasi = 0,
                    fileNames = entity.fileNames ?? string.Empty,
                    disaproveCondition = entity.disaproveCondition ?? string.Empty,
                    enabled = true,
                    createdDate = DateTime.Now,
                    createdUserId = userId
                };

                Data.Models.RepresentativeExpenseTable saved = await Add(record)
                    ?? throw new InvalidOperationException("Temsili harcama kaydedilemedi.");

                BLLActions.RepresentativeExpenseDetail bllDetail =
                    ShareContext(new BLLActions.RepresentativeExpenseDetail(_configuration, _env));
                await bllDetail.Add(new Data.Models.RepresentativeExpenseDetail
                {
                    enabled = true,
                    approved = null,
                    isReplied = false,
                    repId = saved.Id,
                    userId = manager1.Id,
                    guid = Guid.NewGuid(),
                    createdDate = DateTime.Now,
                    createdUserId = userId
                });

                await NotifyNextApproverAsync(manager1, ceoUser, saved.Id, userId);
                return saved;
            }

            public PageReturn<RepresentativeExpenseTableSaveDto> listByUserIdActive(FilterPageParam<RepresentativeExpenseTableDtoParameter> filterPageParam)
            {
                PageReturn<RepresentativeExpenseTableSaveDto>? result = new PageReturn<RepresentativeExpenseTableSaveDto>();
                int pageSize = Math.Max(filterPageParam.size ?? 20, 1);
                int pageNumber = Math.Max(filterPageParam.page ?? 0, 0);


                int? filterUser = filterPageParam.liste?.filterUser;

                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                AdminUser? user = bllAdminUsers.GetByID(filterUser ?? 0);
                BLLActions.RoleDetails bllRoleDetails = new BLLActions.RoleDetails(_configuration, _env, _mapper);
                RoleDetail? roleDetail = bllRoleDetails.GetByRoleIDAndModuleID(user!.roleId, (int)CommonConstants.MODULES.HR_EXPENSE_CONTROL);

                IQueryable<Data.Models.RepresentativeExpenseTable> query;
                if (user.roleId == 1 || (roleDetail != null && roleDetail.canSeeLogs))
                {
                    query = dal.Get(u => u.enabled && u.currentStateId == 1).OrderByDescending(u => u.Id);
                }
                else
                {
                    query = dal.Get(u => u.enabled && u.currentStateId == 1 && (u.createdUserId == filterUser || u.userId == filterUser)).OrderByDescending(u => u.Id);
                }

                result.content = query
                  .Skip(pageSize * pageNumber).Take(pageSize)
                    .AsEnumerable()
                    .Select(u => new RepresentativeExpenseTableSaveDto()
                    {
                        userId = u.userId,
                        createdUserId = u.createdUserId,
                        createdDate = FormatRepresentativeDate(u.createdDate),
                        amount = u.amount,
                        approval = u.approval,
                        approvedAmount = u.approvedAmount,
                        currentStateId = u.currentStateId,
                        currentUserId = u.currentUserId,
                        description = u.description,
                        disaproveCondition = u.disaproveCondition,
                        enabled = u.enabled,
                        fileNames = u.fileNames,
                        id = u.Id,
                        onaySirasi = u.onaySirasi,
                        spendingTime = FormatRepresentativeDate(u.spendingTime),
                        typeId = u.typeId,
                        updateDate = FormatRepresentativeDate(u.updatedDate),
                        updatedUserId = u.updatedUserId,



                    }).ToList();
                result.totalElements = query.Count();
                result.NormalizePagination(pageNumber, pageSize);

                return result;
            }

            public PageReturn<RepresentativeExpenseTableSaveDto> activeMyApprovalList(FilterPageParam<RepresentativeExpenseTableDtoParameter> filterPageParam)
            {
                PageReturn<RepresentativeExpenseTableSaveDto>? result = new PageReturn<RepresentativeExpenseTableSaveDto>();
                int pageSize = Math.Max(filterPageParam.size ?? 20, 1);
                int pageNumber = Math.Max(filterPageParam.page ?? 0, 0);


                int? filterUser = filterPageParam.liste?.filterUser;


                IQueryable<Data.Models.RepresentativeExpenseTable> query = dal.Get(u => u.enabled && u.currentStateId == 1 && u.currentUserId == filterUser).OrderByDescending(u => u.Id);


                result.content = query
                  .Skip(pageSize * pageNumber).Take(pageSize)
                    .AsEnumerable()
                    .Select(u => new RepresentativeExpenseTableSaveDto()
                    {
                        userId = u.userId,
                        createdUserId = u.createdUserId,
                        createdDate = FormatRepresentativeDate(u.createdDate),
                        amount = u.amount,
                        approval = u.approval,
                        approvedAmount = u.approvedAmount,
                        currentStateId = u.currentStateId,
                        currentUserId = u.currentUserId,
                        description = u.description,
                        disaproveCondition = u.disaproveCondition,
                        enabled = u.enabled,
                        fileNames = u.fileNames,
                        id = u.Id,
                        onaySirasi = u.onaySirasi,
                        spendingTime = FormatRepresentativeDate(u.spendingTime),
                        typeId = u.typeId,
                        updateDate = FormatRepresentativeDate(u.updatedDate),
                        updatedUserId = u.updatedUserId,



                    }).ToList();
                result.totalElements = query.Count();
                result.NormalizePagination(pageNumber, pageSize);

                return result;
            }

            public PageReturn<RepresentativeExpenseTableSaveDto> listCompleted(FilterPageParam<RepresentativeExpenseTableDtoParameter> filterPageParam)
            {
                PageReturn<RepresentativeExpenseTableSaveDto>? result = new PageReturn<RepresentativeExpenseTableSaveDto>();
                int pageSize = Math.Max(filterPageParam.size ?? 20, 1);
                int pageNumber = Math.Max(filterPageParam.page ?? 0, 0);


                int? filterUser = filterPageParam.liste?.filterUser;

                BLLActions.AdminUsers bllAdminUsers = new BLLActions.AdminUsers(_configuration, _env, _mapper);
                AdminUser? user = bllAdminUsers.GetByID(filterUser ?? 0);
                BLLActions.RoleDetails bllRoleDetails = new BLLActions.RoleDetails(_configuration, _env, _mapper);
                RoleDetail? roleDetail = bllRoleDetails.GetByRoleIDAndModuleID(user!.roleId, (int)CommonConstants.MODULES.HR_EXPENSE_CONTROL);

                IQueryable<Data.Models.RepresentativeExpenseTable> query;
                if (user.roleId == 1)
                {
                    query = dal.Get(u => u.enabled && u.currentStateId != 1).OrderByDescending(u => u.Id);
                }
                else if (roleDetail != null && roleDetail.canSeeLogs)
                {
                    BLLActions.Roles bllRoles = new BLLActions.Roles(_configuration, _env, _mapper);
                    Role? role = bllRoles.GetByID(user.roleId);
                    string[] listCompanyIds = role?.companies.Replace("[", "").Replace("]", "").Split(",") ?? [];
                    List<int> listCompanyIdsint = new List<int>();
                    foreach (string str in listCompanyIds)
                    {
                        BLLActions.Companies bllCompanies = new BLLActions.Companies(_configuration, _env, _mapper);
                        Company company = bllCompanies.getByVkorgCompany(str);
                        listCompanyIdsint.Add(company.Id);
                    }
                    query = dal.Get(c => c.enabled && c.currentStateId != 1 && listCompanyIdsint.Contains(c.user.companyId)).OrderByDescending(u => u.Id);
                }
                else
                {
                    query = dal.Get(u => u.enabled && u.currentStateId != 1 && u.userId == filterUser).OrderByDescending(u => u.Id);
                }

                result.content = query
                  .Skip(pageSize * pageNumber).Take(pageSize)
                    .AsEnumerable()
                    .Select(u => new RepresentativeExpenseTableSaveDto()
                    {
                        userId = u.userId,
                        createdUserId = u.createdUserId,
                        createdDate = FormatRepresentativeDate(u.createdDate),
                        amount = u.amount,
                        approval = u.approval,
                        approvedAmount = u.approvedAmount,
                        currentStateId = u.currentStateId,
                        currentUserId = u.currentUserId,
                        description = u.description,
                        disaproveCondition = u.disaproveCondition,
                        enabled = u.enabled,
                        fileNames = u.fileNames,
                        id = u.Id,
                        onaySirasi = u.onaySirasi,
                        spendingTime = FormatRepresentativeDate(u.spendingTime),
                        typeId = u.typeId,
                        updateDate = FormatRepresentativeDate(u.updatedDate),
                        updatedUserId = u.updatedUserId,

                    }).ToList();
                result.totalElements = query.Count();
                result.NormalizePagination(pageNumber, pageSize);

                return result;
            }

            public async Task<int> reject(int repId, int userId)
            {
                try
                {
                    return await ExecuteActionInTransactionAsync(() => RejectCore(repId, userId));
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Temsili harcama reddedilemedi. Hata: {ex.Message}");
                    return 2;
                }
            }

            private async Task<int> RejectCore(int repId, int userId)
            {
                Data.Models.RepresentativeExpenseTable record = GetByID(repId)
                    ?? throw new InvalidOperationException("Temsili harcama kaydı bulunamadı.");
                if (record.currentStateId != 1 || record.currentUserId != userId)
                    return 2;

                BLLActions.AdminUsers bllAdminUsers =
                    ShareContext(new BLLActions.AdminUsers(_configuration, _env, _mapper));
                AdminUser owner = bllAdminUsers.GetByID(record.userId)
                    ?? throw new InvalidOperationException("Harcama sahibi kullanıcı bulunamadı.");

                record.approval = false;
                record.currentStateId = 2;
                record.updatedDate = DateTime.Now;
                record.updatedUserId = userId;
                await Update(record);

                BLLActions.RepresentativeExpenseDetail bllDetail =
                    ShareContext(new BLLActions.RepresentativeExpenseDetail(_configuration, _env));
                await ResolveCurrentDetailAsync(bllDetail, repId, userId, false, userId);
                await NotifyOwnerAsync(owner, repId, false, userId);
                return 1;
            }

            // 1 -> bir sonraki onaycıya geçti, 2 -> hiyerarşi/onaycı geçersiz,
            // 3 -> süreç tamamlandı, 4 -> işlem hatası
            public async Task<int> confirm(int repId, int userId)
            {
                try
                {
                    return await ExecuteActionInTransactionAsync(() => ConfirmCore(repId, userId));
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Temsili harcama onaylanamadı. Hata: {ex.Message}");
                    return 4;
                }
            }

            private async Task<int> ConfirmCore(int repId, int userId)
            {
                Data.Models.RepresentativeExpenseTable record = GetByID(repId)
                    ?? throw new InvalidOperationException("Temsili harcama kaydı bulunamadı.");
                if (record.currentStateId != 1 || record.currentUserId != userId)
                    return 2;

                BLLActions.CeoTable bllCeo = ShareContext(new BLLActions.CeoTable(_configuration, _env));
                Data.Models.CeoTable ceo = bllCeo.GetCeo()
                    ?? throw new InvalidOperationException("CEO tanımı bulunamadı.");
                BLLActions.AdminUsers bllAdminUsers =
                    ShareContext(new BLLActions.AdminUsers(_configuration, _env, _mapper));
                AdminUser owner = bllAdminUsers.GetByID(record.userId)
                    ?? throw new InvalidOperationException("Harcama sahibi kullanıcı bulunamadı.");
                AdminUser ceoUser = bllAdminUsers.GetByID(ceo.userId)
                    ?? throw new InvalidOperationException("CEO kullanıcısı bulunamadı.");
                BLLActions.RepresentativeExpenseDetail bllDetail =
                    ShareContext(new BLLActions.RepresentativeExpenseDetail(_configuration, _env));

                if (userId == ceo.userId)
                {
                    record.onaySirasi = 10;
                    record.approval = true;
                    record.currentStateId = 4;
                    record.updatedDate = DateTime.Now;
                    record.updatedUserId = userId;
                    await Update(record);
                    await ResolveCurrentDetailAsync(bllDetail, repId, userId, true, userId);
                    await NotifyOwnerAsync(owner, repId, true, userId);
                    return 3;
                }

                int? nextApproverId;
                int approvalOrder;
                if (userId == owner.manager1)
                {
                    approvalOrder = 1;
                    if (owner.manager2.HasValue)
                        nextApproverId = owner.manager2;
                    else if (!owner.manager3.HasValue && !owner.manager4.HasValue)
                        nextApproverId = ceo.userId;
                    else
                        return 2;
                }
                else if (userId == owner.manager2)
                {
                    approvalOrder = 2;
                    if (owner.manager3.HasValue)
                        nextApproverId = owner.manager3;
                    else if (!owner.manager4.HasValue)
                        nextApproverId = ceo.userId;
                    else
                        return 4;
                }
                else if (userId == owner.manager3)
                {
                    approvalOrder = 3;
                    nextApproverId = owner.manager4 ?? ceo.userId;
                }
                else if (userId == owner.manager4)
                {
                    approvalOrder = 4;
                    nextApproverId = ceo.userId;
                }
                else
                {
                    return 2;
                }

                if (!nextApproverId.HasValue || nextApproverId.Value <= 0 || nextApproverId.Value == userId)
                    return 2;

                AdminUser nextApprover = bllAdminUsers.GetByID(nextApproverId.Value)
                    ?? throw new InvalidOperationException("Bir sonraki onaycı kullanıcı bulunamadı.");

                record.currentUserId = nextApprover.Id;
                record.currentStateId = 1;
                record.onaySirasi = approvalOrder;
                record.updatedDate = DateTime.Now;
                record.updatedUserId = userId;
                await Update(record);

                await ResolveCurrentDetailAsync(bllDetail, repId, userId, true, userId);
                await EnsurePendingDetailAsync(bllDetail, repId, nextApprover.Id, userId);
                await NotifyNextApproverAsync(nextApprover, ceoUser, repId, userId);
                return 1;
            }

            private async Task ResolveCurrentDetailAsync(
                BLLActions.RepresentativeExpenseDetail bllDetail,
                int repId,
                int approverId,
                bool approved,
                int actorUserId)
            {
                List<Data.Models.RepresentativeExpenseDetail> activeDetails =
                    bllDetail.getByActive(repId, approverId);
                if (activeDetails.Count == 0)
                    throw new InvalidOperationException("Aktif temsili harcama onay detayı bulunamadı.");

                DateTime now = DateTime.Now;
                Data.Models.RepresentativeExpenseDetail current = activeDetails[0];
                current.approved = approved;
                current.isReplied = true;
                current.replyDate = now;
                current.updatedDate = now;
                current.updatedUserId = actorUserId;
                await bllDetail.Update(current);

                foreach (Data.Models.RepresentativeExpenseDetail duplicate in activeDetails.Skip(1))
                {
                    duplicate.enabled = false;
                    duplicate.updatedDate = now;
                    duplicate.updatedUserId = actorUserId;
                    await bllDetail.Update(duplicate);
                }
            }

            private static async Task EnsurePendingDetailAsync(
                BLLActions.RepresentativeExpenseDetail bllDetail,
                int repId,
                int nextApproverId,
                int actorUserId)
            {
                if (bllDetail.getByActive(repId, nextApproverId).Count > 0)
                    return;

                await bllDetail.Add(new Data.Models.RepresentativeExpenseDetail
                {
                    repId = repId,
                    userId = nextApproverId,
                    approved = null,
                    isReplied = false,
                    enabled = true,
                    guid = Guid.NewGuid(),
                    createdDate = DateTime.Now,
                    createdUserId = actorUserId
                });
            }

            private async Task NotifyNextApproverAsync(
                AdminUser nextApprover,
                AdminUser ceoUser,
                int repId,
                int actorUserId)
            {
                if (nextApprover.Id == ceoUser.Id)
                {
                    string? smsNumber = GetSmsNumber(ceoUser);
                    if (!string.IsNullOrWhiteSpace(smsNumber))
                    {
                        BLLActions.SMSMessages bllSms =
                            ShareContext(new BLLActions.SMSMessages(_configuration, _env));
                        await bllSms.Add(new SMSMessage
                        {
                            plannedDate = DateTime.Now,
                            isSent = false,
                            isSentSMSControl = false,
                            enabled = true,
                            smsText = $"{repId}Id'li temsili harcama onayınızı beklemektedir.",
                            toNumbers = smsNumber
                        }, actorUserId);
                        return;
                    }
                }

                // CEO'nun mobile/phone bilgisi yoksa işlem NULL toNumbers yüzünden
                // bozulmasın; aynı bekleyen onay bildirimi e-posta kuyruğuna düşsün.
                if (string.IsNullOrWhiteSpace(nextApprover.email))
                {
                    Console.Error.WriteLine(
                        $"{nextApprover.Id} kullanıcısı için SMS veya e-posta iletişim bilgisi bulunamadı. Temsili harcama: {repId}");
                    return;
                }

                BLLActions.EmailMessages bllEmail =
                    ShareContext(new BLLActions.EmailMessages(_configuration, _env));
                BLLActions.EmailReaderFile emailReader = new();
                string emailText = emailReader.BuildEmailTemplate(
                    _configuration,
                    _env,
                    $"Sayın {nextApprover.name} Harcama Onayı hk.",
                    $"{repId} ID kodlu harcama onayınızı beklemektedir.");
                await bllEmail.Add(new EmailMessage
                {
                    subject = "Bekleyen Harcama Onayı hk.",
                    toAddress = nextApprover.email,
                    emailText = emailText,
                    mailTuru = 3,
                    enabled = true,
                    isSent = false,
                    plannedDate = DateTime.Now
                }, actorUserId);
            }

            private static string? GetSmsNumber(AdminUser user)
            {
                string? number = !string.IsNullOrWhiteSpace(user.mobile)
                    ? user.mobile
                    : user.phone;
                return string.IsNullOrWhiteSpace(number) ? null : number.Trim();
            }

            private async Task NotifyOwnerAsync(AdminUser owner, int repId, bool approved, int actorUserId)
            {
                BLLActions.EmailMessages bllEmail =
                    ShareContext(new BLLActions.EmailMessages(_configuration, _env));
                BLLActions.EmailReaderFile emailReader = new();
                string resultText = approved ? "onaylanmıştır" : "reddedilmiştir";
                string emailText = emailReader.BuildEmailTemplate(
                    _configuration,
                    _env,
                    $"Sayın {owner.name} Harcama Onayı hk.",
                    $"{repId} ID kodlu harcamanız {resultText}.");
                await bllEmail.Add(new EmailMessage
                {
                    subject = "Harcama Onayı hk.",
                    toAddress = owner.email,
                    emailText = emailText,
                    mailTuru = 3,
                    enabled = true,
                    isSent = false,
                    plannedDate = DateTime.Now
                }, actorUserId);
            }

            public async Task<int> DeleteTemporaryAsync(int repId, int userId)
            {
                return await ExecuteActionInTransactionAsync(async () =>
                {
                    Data.Models.RepresentativeExpenseTable record = GetByID(repId)
                        ?? throw new InvalidOperationException("Temsili harcama kaydı bulunamadı.");
                    record.enabled = false;
                    record.updatedDate = DateTime.Now;
                    record.updatedUserId = userId;
                    await Update(record);

                    List<Data.Models.RepresentativeExpenseDetail> details =
                        dal.dB.RepresentativeExpenseDetail
                            .Where(item => item.repId == repId && item.enabled)
                            .ToList();
                    foreach (Data.Models.RepresentativeExpenseDetail detail in details)
                    {
                        detail.enabled = false;
                        detail.updatedDate = DateTime.Now;
                        detail.updatedUserId = userId;
                    }
                    await dal.dB.SaveChangesAsync();
                    return 1;
                });
            }

            public async Task<Data.Models.RepresentativeExpenseTable> UpdateUploadedFilesAsync(
                int repId,
                IReadOnlyCollection<string> fileNames,
                int userId)
            {
                if (fileNames.Count == 0)
                    throw new InvalidOperationException("Yüklenecek dosya bulunamadı.");

                return await ExecuteInTransactionAsync(async () =>
                {
                    Data.Models.RepresentativeExpenseTable record = GetByID(repId)
                        ?? throw new InvalidOperationException("Temsili harcama kaydı bulunamadı.");
                    record.fileNames = string.Join(",", fileNames);
                    record.updatedDate = DateTime.Now;
                    record.updatedUserId = userId;
                    return await Update(record);
                });
            }

            private static DateTime? ParseRepresentativeDate(string? value, DateTime? fallback)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return fallback;

                string[] formats =
                {
                    "dd.MM.yyyy", "dd.MM.yyyy HH:mm", "dd.MM.yyyy HH:mm:ss",
                    "yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss.fff"
                };
                if (DateTime.TryParseExact(
                    value,
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out DateTime exact))
                    return exact;

                if (DateTime.TryParse(value, CultureInfo.GetCultureInfo("tr-TR"), DateTimeStyles.AllowWhiteSpaces, out DateTime parsed))
                    return parsed;

                throw new FormatException($"Geçersiz harcama tarihi: {value}");
            }

            private static string? FormatRepresentativeDate(DateTime? value) =>
                value?.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

            public byte[] CreatePdf(int repId)
            {
                try
                {
                    Data.Models.RepresentativeExpenseTable? expense = dal.Get(u =>
                            u.Id == repId && u.enabled)
                        .AsNoTracking()
                        .Include(u => u.user)
                        .Include(u => u.type)
                        .SingleOrDefault();

                    if (expense == null)
                    {
                        throw new Exception($"{repId} numaralı temsili harcama kaydı bulunamadı.");
                    }

                    DataTable approvalData = CreateRepresentativeApprovalDataTable(repId);
                    string reportPath = ResolveRepresentativeReportPath();

                    using LocalReport localReport = new LocalReport
                    {
                        ReportPath = reportPath
                    };

                    localReport.DataSources.Clear();
                    localReport.DataSources.Add(
                        new ReportDataSource("ApprovalDataSet", approvalData));

                    localReport.SetParameters(new[]
                    {
                        new ReportParameter("username", expense.user?.name ?? string.Empty),
                        new ReportParameter("perno", expense.user?.perNo ?? string.Empty),
                        new ReportParameter("harcamaId", expense.Id.ToString()),
                        new ReportParameter("harcamaTuru", expense.type?.typeName ?? string.Empty),
                        new ReportParameter("harcamaZamani", FormatRepresentativeDate(expense.spendingTime) ?? string.Empty),
                        new ReportParameter("harcamaAciklamasi", SanitizeRepresentativeExpenseHtml(expense.description)),
                        new ReportParameter("harcamaTutari", FormatRepresentativeMoney(expense.amount)),
                        new ReportParameter("onaylananTutar", FormatRepresentativeMoney(expense.approvedAmount))
                    });

                    byte[] pdf = localReport.Render("PDF");
                    if (pdf == null || pdf.Length == 0)
                    {
                        throw new Exception("LocalReport PDF oluşturdu ancak çıktı boş geldi.");
                    }

                    return pdf;
                }
                catch (Exception ex)
                {
                    throw new Exception(
                        $"RepresentativeExpense PDF oluşturulurken hata oluştu: {ex.Message}",
                        ex);
                }
            }

            private DataTable CreateRepresentativeApprovalDataTable(int repId)
            {
                DataTable table = new DataTable("ApprovalDataSet");
                table.Columns.Add("Photo", typeof(byte[]));
                table.Columns.Add("PhotoMimeType", typeof(string));
                table.Columns.Add("UserName", typeof(string));
                table.Columns.Add("StatusText", typeof(string));
                table.Columns.Add("StatusColor", typeof(string));

                // Tamamlanmış harcamalarda geçmiş onay adımlarının tamamını göstermeliyiz.
                // Bu yüzden enabled filtresi uygulanmıyor. Eski kayıtlarda enabled=false olsa bile
                // onay geçmişi rapordan kaybolmuyor.

                List<Data.Models.RepresentativeExpenseDetail> approvals =
                    dal.dB.RepresentativeExpenseDetail
                        .AsNoTracking()
                        .Include(item => item.user)
                        .Where(item =>
                            item.repId == repId &&
                            (item.enabled || item.isReplied))
                        .OrderBy(item => item.createdDate)
                        .ThenBy(item => item.Id)
                        .ToList();

                List<int> proxyUserIds = approvals
                    .Where(item => item.vekaletUserId.HasValue)
                    .Select(item => item.vekaletUserId!.Value)
                    .Distinct()
                    .ToList();

                Dictionary<int, Data.Models.AdminUser> proxyUsers =
                    proxyUserIds.Count == 0
                        ? new Dictionary<int, Data.Models.AdminUser>()
                        : dal.dB.AdminUser
                            .AsNoTracking()
                            .Where(item => proxyUserIds.Contains(item.Id))
                            .ToDictionary(item => item.Id);

                foreach (Data.Models.RepresentativeExpenseDetail approval in approvals)
                {
                    Data.Models.AdminUser? proxyUser = null;
                    if (approval.vekaletUserId.HasValue)
                    {
                        proxyUsers.TryGetValue(approval.vekaletUserId.Value, out proxyUser);
                    }

                    Data.Models.AdminUser? photoUser = proxyUser ?? approval.user;
                    (byte[]? photo, string mimeType) =
                        ReadRepresentativeUserPhoto(photoUser?.imageUrl);

                    (string statusText, string statusColor) =
                        GetRepresentativeApprovalStatus(approval);

                    DataRow row = table.NewRow();
                    row["Photo"] = photo == null ? DBNull.Value : photo;
                    row["PhotoMimeType"] = mimeType;
                    row["UserName"] = GetRepresentativeApproverName(approval, proxyUser);
                    row["StatusText"] = statusText;
                    row["StatusColor"] = statusColor;
                    table.Rows.Add(row);
                }

                return table;
            }

            private string ResolveRepresentativeReportPath()
            {
                const string reportFileName = "RepresentativeExpenseReport.rdl";

                string[] candidates =
                {
                    Path.Combine(_env.ContentRootPath, "Raporlar", reportFileName),
                    Path.Combine(_env.ContentRootPath, "AskalePortal.BLL", "Raporlar", reportFileName),
                    Path.GetFullPath(Path.Combine(_env.ContentRootPath, "..", "AskalePortal.BLL", "Raporlar", reportFileName)),
                    Path.Combine(AppContext.BaseDirectory, "Raporlar", reportFileName),
                    Path.Combine(AppContext.BaseDirectory, "AskalePortal.BLL", "Raporlar", reportFileName)
                };

                string? reportPath = candidates.FirstOrDefault(File.Exists);
                if (reportPath == null)
                {
                    throw new FileNotFoundException(
                        $"{reportFileName} rapor dosyası bulunamadı. Kontrol edilen yollar: {string.Join("; ", candidates)}");
                }

                return reportPath;
            }

            private (byte[]? Photo, string MimeType) ReadRepresentativeUserPhoto(string? fileName)
            {
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    return (null, "image/png");
                }

                string basePath;
                if (_env.EnvironmentName == "Development")
                {
                    basePath = _configuration["FilePath:local"] ?? string.Empty;
                }
                else if (_env.EnvironmentName == "Production")
                {
                    basePath = _configuration["FilePath:server"] ?? string.Empty;
                }
                else
                {
                    basePath = _configuration["FilePath:test"] ?? string.Empty;
                }

                string fullPath = Path.Combine(
                    basePath,
                    "adminusers",
                    "images",
                    Path.GetFileName(fileName));

                if (!File.Exists(fullPath))
                {
                    return (null, "image/png");
                }

                string mimeType = Path.GetExtension(fullPath).ToLowerInvariant() switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".gif" => "image/gif",
                    ".bmp" => "image/bmp",
                    _ => "image/png"
                };

                return (File.ReadAllBytes(fullPath), mimeType);
            }

            private static string GetRepresentativeApproverName(
                Data.Models.RepresentativeExpenseDetail approval,
                Data.Models.AdminUser? proxyUser)
            {
                string approver = approval.user?.name ?? string.Empty;

                if (proxyUser == null)
                {
                    return approver;
                }

                string proxy = proxyUser.name ?? string.Empty;
                return string.IsNullOrWhiteSpace(approver)
                    ? $"{proxy} (Vekaleten)"
                    : $"{approver} / Vekaleten: {proxy}";
            }

            private static (string StatusText, string StatusColor)
                GetRepresentativeApprovalStatus(Data.Models.RepresentativeExpenseDetail approval)
            {
                if (!approval.isReplied && !approval.approved.HasValue)
                {
                    return ("ONAYI BEKLENİYOR...", "#D9EDF7");
                }

                string date = approval.replyDate?.ToString("dd.MM.yyyy HH:mm") ?? string.Empty;

                return approval.approved switch
                {
                    true => ($"Onaylandı - {date}", "#DFF0D8"),
                    false => ($"Reddedildi - {date}", "#F2DEDE"),
                    null => ("YANITLANDI", "#FCF8E3")
                };
            }

            private static string FormatRepresentativeMoney(decimal value)
            {
                return $"{value:N2} TL";
            }

            private static string SanitizeRepresentativeExpenseHtml(string? html)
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

                text = Regex.Replace(text, @"<\s*strong\b[^>]*>", "<b>", RegexOptions.IgnoreCase);
                text = Regex.Replace(text, @"<\s*/\s*strong\s*>", "</b>", RegexOptions.IgnoreCase);
                text = Regex.Replace(text, @"<\s*b\b[^>]*>", "<b>", RegexOptions.IgnoreCase);
                text = Regex.Replace(text, @"<\s*br\b[^>]*\/?>", "<br/>", RegexOptions.IgnoreCase);
                text = Regex.Replace(text, @"<\s*p\b[^>]*>", "<p>", RegexOptions.IgnoreCase);
                text = Regex.Replace(
                    text,
                    @"<(?!/?(?:b|br|p)\b)[^>]+>",
                    string.Empty,
                    RegexOptions.IgnoreCase);

                return text.Trim();
            }


        }


    }

}
