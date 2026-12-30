using Domain.DTO.Request;
using Domain.DTO.Response;
using Domain.Entities;
using Domain.Enums;
using Domain.IRepository;
using Domain.IServices;
using Domain.Static;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System.Collections.ObjectModel;

namespace Application.Services;
internal class JournalService : IJournalService
{
    private readonly IUnitOfWork _uow;
    private readonly IAccountService _accountService;
    private readonly ICostCenterService _costCenterService;

    public JournalService(IUnitOfWork uow, IAccountService accountService, ICostCenterService costCenterService)
    {
        _uow = uow;
        _accountService = accountService;
        _costCenterService = costCenterService;
    }
    public async Task<Result<GetJournalDTO>> New(int? periodId)
    {
        var settings = await _uow.Settings.GetFirst();
        if (settings is null)
            return new Result<GetJournalDTO> { Message = "Application Settings Not Found", IsSucceed = false };
        

        return new Result<GetJournalDTO>
        {
            IsSucceed = true,
            Data = new GetJournalDTO()
            {
                Accounts = await _accountService.GetSelectList(a => !a.IsParent && !a.IsArchive),
                CostCenters = await _costCenterService.GetAllSelectList(),
                Code = await GetNextCode(),
                DebitAccountId = settings.DefaultDebitAccount.GetValueOrDefault(),
                CreditAccountId = settings.DefaultCreditAccount.GetValueOrDefault(),
                PeriodId = periodId.GetValueOrDefault(),
                CreatedAt = DateTime.Now,
            }
        };
       
    }
    public async Task<Result<GetJournalDTO>> Get(int id)
    {
  
        var journal = (await _uow.Journal.SelectAll(j => j.Id == id,
            j => new
            {
                Journal = j,
                DebitAccount =  j.JournalDetails.First(d => d.Debit > 0)!.Account,
                CreditAccount = j.JournalDetails.First(d => d.Credit > 0)!.Account,
                CostCentersIds = j.JournalDetails.First().CostCenters.Where(c => c.CostCenter != null).Select(cc => cc.CostCenterId).ToList(),
                HasArchiveAccount = j.JournalDetails.FirstOrDefault(x => x.Account.IsArchive) != null,
                HasArchiveCostCenter = j.JournalDetails.FirstOrDefault(x => x.CostCenters.Any(cc => cc.CostCenter.IsArchived == true)) != null,
            })).FirstOrDefault();

        if (journal is null)
            return await New(null);

        if (journal.HasArchiveAccount)
            return new Result<GetJournalDTO> { Message = "Can't Load This Journal Because It Contains Archived Account", IsSucceed = false };

        if (journal.HasArchiveCostCenter)
            return new Result<GetJournalDTO> { Message = "Can't Load This Journal Because It Contains Archived Cost Center", IsSucceed = false };

        return new Result<GetJournalDTO>
        {
            IsSucceed = true,
            Data = new GetJournalDTO()
            {
                Id = journal.Journal.Id,
                CostCentersIds = journal.CostCentersIds,
                DebitAccountId = journal.DebitAccount?.Id ?? 0,
                CreditAccountId = journal.CreditAccount?.Id ?? 0,
                CreatedAt = journal.Journal.CreatedAt,
                Amount = Math.Abs(journal.Journal.Amount),
                Type = journal.Journal.Type,
                Code = journal.Journal.Code,
                Notes = $"{journal.CreditAccount?.Name ?? ""} -> {journal.DebitAccount?.Name ?? ""}",
                LastUpdatedAt = journal.Journal.LastUpdatedAt?.ToString("dddd, dd/MM/yyyy hh:mm tt"),
                ActualCreatedAt = journal.Journal.ActualCreatedAt?.ToString("dddd, dd/MM/yyyy hh:mm tt"),
                PeriodId = journal.Journal.PeriodId,
                Detail = journal.Journal.Detail,
                Description = journal.Journal.Description,
                CostCenters = await _costCenterService.GetAllSelectList(),
                Accounts = await _accountService.GetSelectList(a => !a.IsParent && !a.IsArchive),
            }
        };

    }
    public async Task<IEnumerable<JournalListItemDTO>> Search(string criteria)
    {
        return (await _uow.Journal.GetAll(a => a.Detail.Contains(criteria) || a.Code.ToString().Contains(criteria) || (a.Description != null && a.Description.Contains(criteria))))
            .OrderByDescending(j => j.CreatedAt)
            .Select(a =>  new JournalListItemDTO
            {
                Id = a.Id,
                Amount = a.Amount,
                Type = a.Type,
                Code = a.Code,
                CreatedAt = a.CreatedAt.ToString("f"),
                Detail = a.Detail,
                Description = a.Description,
                periodId = a.PeriodId,
                Notes = $"{a.JournalDetails.First(d => d.Credit > 0).Account.Name} -> {a.JournalDetails.First(d => d.Debit > 0).Account.Name}",
                CostCenters = a.JournalDetails.First().CostCenters.Select(cc => cc.CostCenter.Name).ToList(),
            });
    }
    public async Task<IEnumerable<JournalListItemDTO>> AdvancedSearch(JournalAdvancedSearchDTO DTO)
    {
        var query = _uow.Journal.AsQueryable();

        if (DTO.filterByKey && string.IsNullOrWhiteSpace(DTO.key))
            return Enumerable.Empty<JournalListItemDTO>();

        if (DTO.filterByKey && !string.IsNullOrWhiteSpace(DTO.key))
{
    var key = DTO.key.Trim();

    if (key.StartsWith("C:", StringComparison.OrdinalIgnoreCase))
    {
        var parsedKey = key[2..].Trim();

        if (int.TryParse(parsedKey, out var code))
            query = query.Where(j => j.Code == code);
    }
    else if (key.StartsWith("A:", StringComparison.OrdinalIgnoreCase))
    {
        var parsedKey = key[2..].Trim();

        if (decimal.TryParse(parsedKey, out var amount))
            query = query.Where(j => j.Amount == amount);
    }
    else
    {
        query = query.Where(j =>
            j.Detail.Contains(key) ||
            (j.Description != null && j.Description.Contains(key)));
    }
}

        if (DTO.filterByDate && DTO.from.HasValue && DTO.to.HasValue)
            query = query.Where(j => j.CreatedAt.Date >= DTO.from.Value.Date && j.CreatedAt.Date <= DTO.to.Value.Date);

        if (DTO.type != 0)
            query = query.Where(j => j.Type == DTO.type);

        switch (DTO.orderBy)
        {   
            case 1: // By CreatedAt ASC
                query = query.OrderBy(j => j.CreatedAt);
                break;
            case 2: // By CreatedAt DESC
                query = query.OrderByDescending(j => j.CreatedAt);
                break;
            case 3: // By Last Update ASC
                query = query.OrderBy(j => j.LastUpdatedAt);
                break;
            case 4: // By Last Update DESC
                query = query.OrderByDescending(j => j.LastUpdatedAt);
                break;
            case 5: // By Amount ASC
                query = query.OrderBy(j => j.Amount);
                break;
            case 6: // By Amount DESC
                query = query.OrderByDescending(j => j.Amount);
                break;
            case 7: // By Code ASC
                query = query.OrderBy(j => j.Code);
                break;
            case 8: // By Code DESC
                query = query.OrderByDescending(j => j.Code);
                break;
            case 9: // By Period ASC
                query = query.OrderBy(j => j.PeriodId);
                break;
            case 10: // By Period DESC
                query = query.OrderByDescending(j => j.PeriodId);
                break;
            default:
                query = query.OrderByDescending(j => j.CreatedAt);
                break;
        }

      return await query.Select(a => new JournalListItemDTO
        {
            Id = a.Id,
            Amount = a.Amount,
            Type = a.Type,
            Code = a.Code,
            CreatedAt = a.CreatedAt.ToString("f"),
            Detail = a.Detail,
            Description = a.Description,
            periodId = a.PeriodId,
            Notes = $"{a.JournalDetails.First(d => d.Credit > 0).Account.Name} -> {a.JournalDetails.First(d => d.Debit > 0).Account.Name}",
            CostCenters = a.JournalDetails.First().CostCenters.Select(cc => cc.CostCenter.Name).ToList(),
      }).ToListAsync();

    }
   
    public async Task<IEnumerable<JournalListItemDTO>> GetAll(DateTime from, DateTime to)
    {
        var query = _uow.Journal
                .AsQueryable()
                .Where(a => a.CreatedAt.Date >= from.Date && a.CreatedAt.Date <= to.Date)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new JournalListItemDTO
                {
                    Id = a.Id,
                    Amount = a.Amount,
                    Type = a.Type,
                    Code = a.Code,
                    CreatedAt = a.CreatedAt.ToString("f"),
                    Detail = a.Detail,
                    Description = a.Description,
                    periodId = a.PeriodId,
                    Notes = $"{a.JournalDetails.First(d => d.Credit > 0).Account.Name} -> {a.JournalDetails.First(d => d.Debit > 0).Account.Name}",
                    CostCenters = a.JournalDetails.First().CostCenters.Select(cc => cc.CostCenter.Name).ToList(),
                });

        return await query.ToListAsync();
    }
    public async Task<PeriodJournals> GetPeriodJournals(int periodId)
    {
        var currentPeriodId = periodId;

        if (currentPeriodId == 0)
        {
            var lastPeriod = await _uow.Periods.Get(p => p.IsCurrent);
            currentPeriodId = lastPeriod?.Id ?? 0;
        }
   
        var period  = await _uow.Periods
            .SelectAll(p => p.Id == currentPeriodId, period => new PeriodJournals
            {
                From = period.From.ToShortDateString(),
                To = period.To.ToShortDateString(),
                Id = period.Id,
                Name = period.Name,
                TotalAmount = period.TotalAmount,
                PeriodBudget = period.PeriodBudget,
                Journals = period.Journals.OrderBy(j => j.CreatedAt)
                .Select(j => new JournalListItemDTO
                {
                    Id = j.Id,
                    Amount = j.Amount,
                    Type = j.Type,
                    Code = j.Code,
                    CreatedAt = j.CreatedAt.ToString("f"),
                    Detail = j.Detail,
                    Description = j.Description,
                    Notes = $"{j.JournalDetails.First(d => d.Credit > 0).Account.Name} : {j.JournalDetails.First(d => d.Debit > 0).Account.Name}",
                    periodId = j.PeriodId,
                    CostCenters = j.JournalDetails.First().CostCenters.Select(cc => cc.CostCenter.Name).ToList(),
                })
               }
            );

         if (period is null || !period.Any())
            return new PeriodJournals();

         var result = period.First();
         result.Remains = result.PeriodBudget.HasValue ? (result.PeriodBudget > 0 ? result.TotalAmount - result.PeriodBudget : Math.Abs(result.PeriodBudget.Value) - Math.Abs(result.TotalAmount)) : null;

         return result;

    }
    public async Task<int> GetNextCode()
    {
        var isThereJournals = await _uow.Journal.Exists();
        if (isThereJournals)
           return _uow.Journal.GetMaxCode() + 1;

        return 1;
    }

    public async Task<Result<GetJournalDTO>> GetNextJournal(string date)
    {
        var journal = await _uow.Journal.GetNextJournal(date);

        if (journal is null)
            return new Result<GetJournalDTO> { Message = "No Next Journal Found", IsSucceed = false };

        return new Result<GetJournalDTO>
        {
            IsSucceed = true,
            Data = new GetJournalDTO()
            {
                Id = journal.Id,
                DebitAccountId = journal.JournalDetails.First(d => d.Debit > 0).AccountId,
                CreditAccountId = journal.JournalDetails.First(d => d.Credit > 0).AccountId,
                CreatedAt = journal.CreatedAt,
                ActualCreatedAt = journal.ActualCreatedAt?.ToString("f"),
                Amount = Math.Abs(journal.Amount),
                Type = journal.Type,
                Code = journal.Code,
                Notes = $"{journal.JournalDetails.First(d => d.Credit > 0).Account.Name} : {journal.JournalDetails.First(d => d.Debit > 0).Account.Name}",
                LastUpdatedAt = journal.LastUpdatedAt?.ToString("f"),
                PeriodId = journal.PeriodId,
                Detail = journal.Detail,
                Description = journal.Description,
                CostCentersIds = journal.JournalDetails.First().CostCenters.Select(cc => cc.CostCenterId).ToList(),
                CostCenters = await _costCenterService.GetAllSelectList(),
                Accounts = await _accountService.GetSelectList(a => !a.IsParent && !a.IsArchive),
            }
        };
    }
    public async Task<Result<GetJournalDTO>> GetPrevJournal(string date)
    {
        var journal = await _uow.Journal.GetPrevJournal(date);

        if (journal is null)
            return new Result<GetJournalDTO> { Message = "No Previous Journal Found", IsSucceed = false };

        return new Result<GetJournalDTO>
        {
            IsSucceed = true,
            Data = new GetJournalDTO()
            {
                Id = journal.Id,
                DebitAccountId = journal.JournalDetails.First(d => d.Debit > 0).AccountId,
                CreditAccountId = journal.JournalDetails.First(d => d.Credit > 0).AccountId,
                CreatedAt = journal.CreatedAt,
                Amount = Math.Abs(journal.Amount),
                Type = journal.Type,
                Code = journal.Code,
                Notes = $"{journal.JournalDetails.First(d => d.Credit > 0).Account.Name} : {journal.JournalDetails.First(d => d.Debit > 0).Account.Name}",
                ActualCreatedAt = journal.ActualCreatedAt?.ToString("f"),
                LastUpdatedAt = journal.LastUpdatedAt?.ToString("f"),
                PeriodId = journal.PeriodId,
                Detail = journal.Detail,
                Description = journal.Description,
                CostCentersIds = journal.JournalDetails.First().CostCenters.Select(cc => cc.CostCenterId).ToList(),
                CostCenters = await _costCenterService.GetAllSelectList(),
                Accounts = await _accountService.GetSelectList(a => !a.IsParent && !a.IsArchive),
            }
        };
    }


    public async Task<Result<int>> Create(CreateJournalDTO model)
    {
        using (var transaction = _uow.StartTransaction())
        {
            try
            {

                var credit = await _uow.Accounts.Get(model.CreditAccountId);
                var debit = await _uow.Accounts.Get(model.DebitAccountId);

                Period? period = model.PeriodId == 0 ? await _uow.Periods.Get(p => p.IsCurrent) : await _uow.Periods.Get(model.PeriodId);

                if (credit == null || debit == null)
                    return new Result<int> { Message = "Credit Account or Debit Account is Wrong" };

                if (credit.IsParent || debit.IsParent)
                    return new Result<int> { Message = "Can Not Make Journal From Using Parent Accounts" };

                if (period == null)
                    return new Result<int> { Message = "Some Thing Wrong While Selecting Journal Period" };

                if (model.CreatedAt.Date > period.To.Date)
                {
                    var difference = model.CreatedAt.Date.Subtract(period.To.Date).TotalDays;
                    var date = period.To.ToString("dd/MM/yyyy");
                    return new Result<int> { Message = $"Period Has Been Expired From {difference} Days Ago From Day {date}" };
                }

                if (model.CreatedAt.Date < period.From.Date)
                {
                    var difference = period.From.Date.Subtract(model.CreatedAt.Date).TotalDays;
                    var date = period.From.ToString("dd/MM/yyyy");
                    return new Result<int> { Message = $"Cannot Be Created Because It is {difference} Day(s) Before The Start Of The Selected Period From Day {date}" };
                }

                var code = await GetNextCode();

                var journalType = await GetJournalType(credit.Number , debit.Number);
                var journalAmount = journalType == JournalTypes.Subtract ? model.Amount * -1 : model.Amount;

                if (journalType == JournalTypes.Add || journalType == JournalTypes.Subtract)
                {
                    await _uow.Periods.ExecuteUpdateAsync(p => p.Id == period.Id, e => e.SetProperty(p => p.TotalAmount, p => p.TotalAmount + journalAmount));
                }

                var timeZone = TimeZoneInfo.FindSystemTimeZoneById(MagicStrings.TimeZone);
                var time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);

                period.LastUpdatedAt = time;

                await _uow.SaveChangesAync();

                if (!model.CostCentersIds.Any())
                {
                    var defualtCostCenter = await GetCostCenter(debit);

                    if (defualtCostCenter.HasValue)
                        model.CostCentersIds.Add(defualtCostCenter.Value);
                }

                var newJournal = new Journal
                {
                    Code = code,
                    CreatedAt = model.CreatedAt,
                    PeriodId = period.Id,
                    Detail = model.Detail,
                    Amount = journalAmount,
                    Type = (byte)journalType,
                    Description = model.Description,
                    ActualCreatedAt = time,
                };

                newJournal.JournalDetails = new Collection<JournalDetail>
                {
                    new JournalDetail
                    {
                        AccountId = model.DebitAccountId,
                        Credit = 0,
                        Debit = model.Amount,
                        JournalId = newJournal.Id,
                        CostCenters = model.CostCentersIds.Select(ccId => new JournalDetailCostCenter { CostCenterId = ccId }).ToList(),
                    },
                    new JournalDetail
                    {
                        AccountId = model.CreditAccountId,
                        Credit = model.Amount,
                        Debit = 0,
                        JournalId = newJournal.Id,
                        CostCenters = model.CostCentersIds.Select(ccId => new JournalDetailCostCenter { CostCenterId = ccId }).ToList(),

                    }
                };

                // Add Journal 
                await _uow.Journal.AddAsync(newJournal);
                await _uow.SaveChangesAync();

                transaction.Commit();

                return new Result<int> { Message = "Journal Has Been Created Successfully", Data = newJournal.Id, IsSucceed = true };
            }
            catch (Exception ex) {
                transaction.Rollback();
                return new Result<int> { Message = $"Exception Happens => {ex.Message}" };
            }
          }
    }
    public async Task<Result<int>> Edit(CreateJournalDTO model)
        {
        using (var transaction = _uow.StartTransaction())
        {
            try
            {
                if (model.Id == 0)
                    return await Create(model);

                var journal = await _uow.Journal.Get(j => j.Id == model.Id, "JournalDetails.CostCenters");

                if (journal is null)
                    return new Result<int> { Message = "Invalid Journal" };

                var accounts = await _uow.Accounts.GetAll(a => a.Id == model.CreditAccountId || a.Id == model.DebitAccountId);

                var credit = accounts.FirstOrDefault(d => d.Id == model.CreditAccountId);
                var debit = accounts.FirstOrDefault(d => d.Id == model.DebitAccountId);

                if (credit is null || debit is null)
                    return new Result<int> { Message = "Credit Account or Debit Account is Wrong" };

                if (credit.IsParent || debit.IsParent)
                    return new Result<int> { Message = "Can Not Make Journal Using Parent Accounts" };

                var period = await _uow.Periods.Get(model.PeriodId);
                if (period is null)
                    return new Result<int> { Message = "Some Thing Wrong While Selecting Journal Period" };

                if (model.CreatedAt.Date > period.To.Date)
                {
                    var difference = model.CreatedAt.Date.Subtract(period.To.Date).TotalDays;
                    var date = period.To.ToString("dd/MM/yyyy");
                    return new Result<int> { Message = $"Period Has Been Expired From {difference} Days Ago From Day {date}" };
                }

                if (model.CreatedAt.Date < period.From.Date)
                {
                    var difference = period.From.Date.Subtract(model.CreatedAt.Date).TotalDays;
                    var date = period.From.ToString("dd/MM/yyyy");
                    return new Result<int> { Message = $"Cannot Be Created Because It is {difference} Day(s) Before The Start Of The Selected Period From Day {date}" };
                }

                // Reset Period Value
                if (journal.Type == (byte)JournalTypes.Add || journal.Type == (byte)JournalTypes.Subtract)
                    await ResetPeriodValueBeforeJournal(journal.PeriodId, journal.Amount);

                var journalType = await GetJournalType(credit.Number, debit.Number);
                var journalAmount = journalType == JournalTypes.Subtract ? model.Amount * -1 : model.Amount;

                if (journalType == JournalTypes.Add || journalType == JournalTypes.Subtract)
                    await _uow.Periods.ExecuteUpdateAsync(p => p.Id == model.PeriodId, e => e.SetProperty(p => p.TotalAmount, p => p.TotalAmount + journalAmount));
                
                var timezone = TimeZoneInfo.FindSystemTimeZoneById(MagicStrings.TimeZone);
                var currentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timezone);

                period.LastUpdatedAt = currentTime;

                journal.PeriodId = model.PeriodId;
                journal.Detail = model.Detail;
                journal.Amount = journalAmount;
                journal.Type = (byte)journalType;
                journal.LastUpdatedAt = currentTime;
                journal.Description = model.Description;
                journal.CreatedAt = model.CreatedAt;

                var debitDetail = journal.JournalDetails.First(d => d.Debit > 0);
                var creditDetail = journal.JournalDetails.First(d => d.Credit > 0);

                debitDetail.AccountId = model.DebitAccountId;
                debitDetail.Debit = model.Amount;

                creditDetail.AccountId = model.CreditAccountId;
                creditDetail.Credit = model.Amount;

                // Sync Cost Centers
                foreach (var detail in new[] { debitDetail, creditDetail })
                {
                    var removed = detail.CostCenters.Where(c => !model.CostCentersIds.Contains(c.CostCenterId)).ToList();
                    _uow.JournalDetailCostCenters.DeleteRange(removed);

                    var existingIds = detail.CostCenters.Select(c => c.CostCenterId).ToHashSet();
                    var newCostCenters = model.CostCentersIds.Where(id => !existingIds.Contains(id)).ToList();
                    foreach (var ccId in newCostCenters)
                        detail.CostCenters.Add(new JournalDetailCostCenter { CostCenterId = ccId });
                }

                await _uow.SaveChangesAync();

                transaction.Commit();

                return new Result<int> { Message = "Journal Has Been Updated Successfully", Data = journal.Id ,IsSucceed = true };
            }
            catch (Exception ex) {
                transaction.Rollback();
                return new Result<int> { Message = $"Exception Happens => {ex.Message}" };

            }
        }
    }
    public async Task<ConfirmationResponse> Delete(int id)
    {
        using (var transaction = _uow.StartTransaction())
        {
            try
            {
                var journal = await _uow.Journal.Get(d => d.Id == id);

                if (journal is null)
                   return new ConfirmationResponse { Message = "Journal Not Found" };

                journal.IsDeleted = true;

                _uow.Journal.Update(journal);
                await _uow.SaveChangesAync();

                // Delete Cost Center Details
                await _uow.JournalDetailCostCenters.ExecuteUpdateAsync(d => d.JournalDetail.JournalId == id, e => e.SetProperty(d => d.IsDeleted, true));
                await _uow.SaveChangesAync();

                await _uow.JournalDetail.ExecuteUpdateAsync(d => d.JournalId == journal.Id, e => e.SetProperty(d => d.IsDeleted, true));

                await _uow.SaveChangesAync();

                if (journal.Type == (byte)JournalTypes.Add || journal.Type == (byte)JournalTypes.Subtract)
                    await ResetPeriodValueBeforeJournal(journal.PeriodId, journal.Amount);

                transaction.Commit();
               return new ConfirmationResponse { Message = "Journal Deleted Successfully", IsSucceed = true };
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return new ConfirmationResponse { Message = $"Something Error When Saving => {ex.Message}" };
            }
        }
    }

    public async Task<ConfirmationResponse> AdjustBudget(AdjustBudgetRequest dto)
    {
        if (dto.Amount <= 0)
            return new ConfirmationResponse { Message = "Amount Must Be Greater Than Zero" };

        var dashboard = await _uow.DashboardSettings.GetFirst();

        if (dashboard == null)
            return new ConfirmationResponse { Message = "Dashboard Settings Not Found" };

        var savingTargetChange = dto.IsBudgetIncrease ? (dto.Amount * -1) : dto.Amount; // When Increase Budget We Decrease Saving Target Budget

        // Current Cash saving target on Home is the Total Revenue
        dashboard.TotalRevenue += savingTargetChange;

        if (dto.IsBudgetIncrease)
            dashboard.AddOnExpensesTarget += dto.Amount;

        _uow.DashboardSettings.Update(dashboard);
        await _uow.SaveChangesAync();

        return new ConfirmationResponse { Message = "Budget Adjusted Successfully", IsSucceed = true };
    }

    private async Task ResetPeriodValueBeforeJournal(int periodId , decimal amount)
    {
        await _uow.Periods.ExecuteUpdateAsync(p => p.Id == periodId, e => e.SetProperty(p => p.TotalAmount, p => p.TotalAmount + -1 * amount));
        await _uow.SaveChangesAync();
    }
    private async Task<JournalTypes> GetJournalType(string creditNumber , string debitNumber)
    {
        JournalTypes journalType = JournalTypes.Add;

        var setting = await _uow.Settings.GetFirst();
        if (setting == null)
            throw new InvalidDataException("Application Has No Settings");

        var basicAccounts = new int[]
        {
            setting.CurrentCashAccount.GetValueOrDefault(),
            setting.LiabilitiesAccount.GetValueOrDefault(),
            setting.InvestmentAccount.GetValueOrDefault()
        };

        // From Banks and Drawers Then Decrease Balance 
        var accounts = await _uow.Accounts.GetAll(a => basicAccounts.Contains(a.Id));   
        var dict = accounts.ToDictionary(a => a.Id, a => a.Number);

        if (accounts.Count() != basicAccounts.Count()) // All Accounts Exists
              throw new InvalidDataException("There Are No Drawer, Banks Or Liabilities Accounts !");

        Predicate<string> IsCurrentCash = (accountNumber) => accountNumber.StartsWith(dict[setting.CurrentCashAccount.GetValueOrDefault()]);

        if (creditNumber.StartsWith(dict[setting.LiabilitiesAccount.GetValueOrDefault()]))
        {
            journalType = IsCurrentCash(debitNumber) ? JournalTypes.Add : JournalTypes.Due;

        }
        else if (debitNumber.StartsWith(dict[setting.InvestmentAccount.GetValueOrDefault()]))
        {
            journalType = JournalTypes.Investment;
        }
        else if (IsCurrentCash(creditNumber))
        {
            journalType = IsCurrentCash(debitNumber) ? JournalTypes.Forward : JournalTypes.Subtract;
        }
        else if (IsCurrentCash(debitNumber))
        {
            journalType = JournalTypes.Add;
        }
       

        return journalType;
    }
    public async Task<int?> GetCostCenter(Account debitAccount)
    {
        var setting = await _uow.Settings.SelectFirstOrDefault(d => true, 
            s => new 
            {
                ExpensesAccountNumber = s.ExpensesAccountNavigation != null ? s.ExpensesAccountNavigation.Number : null,
                FixedAssetsAccountNumber = s.FixedAssetsAccountNavigation != null ? s.FixedAssetsAccountNavigation.Number : null,
                NotBudgetCostCenterId = s.NotBudgetCostCenter,
                MonthPlanCostCenterId = s.MonthPlanCostCenter
            }
        );

        if (setting is null || setting.ExpensesAccountNumber is null || setting.FixedAssetsAccountNumber is null) return null;

        string[] outBudgetAccountNumbers = [setting.ExpensesAccountNumber, setting.FixedAssetsAccountNumber];

        if (outBudgetAccountNumbers.Any(debitAccount.Number.StartsWith))
        {
            var budgetAccount = await _uow.BudgetAccounts.SelectFirstOrDefault(d => debitAccount.Id == d.AccountId, d => new { d.Account.Number , d.TypeId});
            
            if (budgetAccount is null && setting.NotBudgetCostCenterId.HasValue)
                return setting.NotBudgetCostCenterId;

            if (budgetAccount?.TypeId == BudgetAccountTypes.MonthPlan && setting.MonthPlanCostCenterId.HasValue)
                return setting.MonthPlanCostCenterId;
        }

        return null; 
    }

}

