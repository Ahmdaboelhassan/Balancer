using Domain.DTO.Response;
using Domain.Entities;
using Domain.Enums;
using Domain.IRepository;
using Domain.IServices;
using Domain.Static;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace Application.Services;

public class HomeService : IHomeService
{
    private readonly IServiceScopeFactory _scope;

    public HomeService(IAccountService accountService, IServiceScopeFactory scope)
    {
        _scope = scope;
    }

    public async Task<GetHomeDTO> GetHome()
    {
        // Statistics
        await using var scope = _scope.CreateAsyncScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(MagicStrings.TimeZone);
        var current = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);

        var dashboard = await unitOfWork.DashboardSettings.SelectFirstOrDefault(d => true, d => new HomeDashboaredDto
        {
            Account1 = d.Account1Navigation != null ? new HomeDashboaredAccountDto { Number = d.Account1Navigation.Number, Name = d.Account1Navigation.Name } : null,
            Account2 = d.Account2Navigation != null ? new HomeDashboaredAccountDto { Number = d.Account2Navigation.Number, Name = d.Account2Navigation.Name } : null,
            Account3 = d.Account3Navigation != null ? new HomeDashboaredAccountDto { Number = d.Account3Navigation.Number, Name = d.Account3Navigation.Name } : null,
            Account4 = d.Account4Navigation != null ? new HomeDashboaredAccountDto { Number = d.Account4Navigation.Number, Name = d.Account4Navigation.Name } : null,
            SavingTargetAccount = d.SavingTargetAccount != null ? new HomeDashboaredSavingTargetAccountDto { AccountId = d.SavingTargetAccount.Id, AccountNumber = d.SavingTargetAccount.Number, AccountName = d.SavingTargetAccount.Name } : null,
            ApplyOverBudgetToFunds = d.ApplyOverBudgetToFunds,
            AddOnExpensesTarget = d.AddOnExpensesTarget,
            OtherExpensesTarget = d.OtherExpensesTarget,
            TotalRevenue = d.TotalRevenue,
            TotalIncome = d.TotalIncome,
        });

        var settings = await unitOfWork.Settings.SelectFirstOrDefault(s => true, s => new HomeDashboaredSettingsDto
        {
            ExpensesAccountNumber = s.ExpensesAccountNavigation != null ? s.ExpensesAccountNavigation.Number : null,
            FixedAssetAccountNumber = s.FixedAssetsAccountNavigation != null ? s.FixedAssetsAccountNavigation.Number : null,
            OutsideBudgetCostCenter = s.NotBudgetCostCenter,
            MonthPlanCostCenter = s.MonthPlanCostCenter,
            DefaultDayRate = s.DefaultDayRate,
            DefaultPeriodDays = s.DefaultPeriodDays
        });

        if (dashboard == null || settings == null)
            return GetEmptyHome();

        // Get 4 accounts balances in parallel
        var accountsBalancesTasks = new[]
        {
            GetDashboardAccountBalance(dashboard.Account1),
            GetDashboardAccountBalance(dashboard.Account2),
            GetDashboardAccountBalance(dashboard.Account3),
            GetDashboardAccountBalance(dashboard.Account4),
        };

        var balances = await Task.WhenAll(accountsBalancesTasks);


        // Line Chart
        var lastPeriodsTask = GetLastPeriodsBalancesAsync(4);

        // Pie Chart
        var journalsTypesSummaryTask = GetJournalsTypesSummary(current);

        // Bar Chart
        var lastMonthsJournalsTask = GetLast12MonthJournalAsync(current);

        // Get budget progress and over budget
        var GetBudgetProgressTask = GetBudgetProgressAsync(dashboard, settings, current);

        await Task.WhenAll(lastPeriodsTask, journalsTypesSummaryTask, lastMonthsJournalsTask, GetBudgetProgressTask);

        return new GetHomeDTO
        {
            AccountsSummary = balances,
            LastPeriods = lastPeriodsTask.Result,
            Expenses = lastMonthsJournalsTask.Result.expenses,
            Revenues = lastMonthsJournalsTask.Result.revenues,
            MonthsNames = lastMonthsJournalsTask.Result.months,
            JournalsTypesSummary = journalsTypesSummaryTask.Result,
            Budget = GetBudgetProgressTask.Result,
            DayRate = settings.DefaultDayRate,
            PeriodDays = settings.DefaultPeriodDays.GetValueOrDefault(),
            OutSideBudgetCostCenterId = settings.OutsideBudgetCostCenter,
            MonthPlanCostCenterId = settings.MonthPlanCostCenter
        };
    }

    private async Task<HomeBudgetDto> GetBudgetProgressAsync(HomeDashboaredDto dashboard, HomeDashboaredSettingsDto settings, DateTime current)
    {
        await using var scope = _scope.CreateAsyncScope();

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        // Prepare budget accounts and current month journals
        var budgetAccounts = await unitOfWork.BudgetAccounts
            .SelectAll(ac => true, ac => new { AccountNumber = ac.Account.Number, ac.TypeId, ac.Budget, ac.Color, ac.AccountId, ac.DisplayName });

        var currentMonthJournals = await unitOfWork.JournalDetail
                   .SelectAll(j => j.Journal.CreatedAt.Month == current.Month && j.Journal.CreatedAt.Year == current.Year, 
                              d => new { AccountNumber = d.Account.Number, d.Debit, d.Credit, CostCentersIds = d.CostCenters.Select(cc => cc.CostCenterId) });

        var groupedJournals = currentMonthJournals 
                   .GroupBy(j => j.AccountNumber)
                   .Select(j => new { AccountNumber = j.Key, Total = j.Sum(j => j.Debit - j.Credit) });


        // Calculate budget progress and over budget

        var otherExpensesAccountNumbers = new[] { settings.ExpensesAccountNumber, settings.FixedAssetAccountNumber }.OfType<string>();

        var IsAccountNumberInAccountSet = (string n) => otherExpensesAccountNumbers.Any(a => n.StartsWith(a));

        decimal overBudget = 0;

        var budgetProgress = budgetAccounts
             .GroupJoin(groupedJournals,
                 ba => ba.AccountNumber,
                 cmj => cmj.AccountNumber,
                 (ba, cmjGroup) => new { ba, cmjGroup })
             .SelectMany(
                 x => x.cmjGroup.DefaultIfEmpty(),
                 (x, cmj) =>
                 {
                     var totalSpent = groupedJournals
                         .Where(d => d.AccountNumber.StartsWith(x.ba.AccountNumber))
                         .Sum(d => d.Total);

                     if (IsAccountNumberInAccountSet(x.ba.AccountNumber))
                        overBudget += Math.Max(0, totalSpent - x.ba.Budget);

                     return new BudgetAccountDTO
                     {   AccountId =  x.ba.AccountId,
                         DisplayName = x.ba.DisplayName,
                         Type = x.ba.TypeId,
                         Budget = x.ba.Budget,
                         Spent = totalSpent,
                         Percentage = (x.ba.Budget != 0) ? Math.Round((totalSpent / x.ba.Budget) * 100) : 0,
                         Color = x.ba.Color
                     };
                 }).ToList();


        // Exclude account in budget progress
        var excludedAccountsNumbers = !settings.OutsideBudgetCostCenter.HasValue
            ? budgetAccounts.Where(a => IsAccountNumberInAccountSet(a.AccountNumber)).Select(x => x.AccountNumber)
            : [];

        var otherExpenses = currentMonthJournals
         .Where(x =>
             IsAccountNumberInAccountSet(x.AccountNumber)
             && (
                  settings.OutsideBudgetCostCenter.HasValue
                     ? x.CostCentersIds.Any(cc => cc == settings.OutsideBudgetCostCenter)
                     : !excludedAccountsNumbers.Any(a => x.AccountNumber.StartsWith(a))
                )
         )
         .Sum(x => x.Debit - x.Credit);

        otherExpenses += (dashboard.ApplyOverBudgetToFunds ? overBudget : 0);

        // other expenses Budget already Calc
        var otherExpneseTargets = dashboard.OtherExpensesTarget + dashboard.AddOnExpensesTarget;
        var availableFunds = otherExpneseTargets - otherExpenses;

        var totalRemains = budgetProgress.Where(d => d.Spent < d.Budget).Sum(d => d.Budget - d.Spent);

        // Saving Target is calculated separately, its budget is the Total Revenue
        BudgetAccountDTO? currentCash = null;
        HomeBudgetDto.SavingTargetStattictisDto? currentCashRecentSpent = null;

        if (dashboard.SavingTargetAccount != null)
        {
            var savingTargetSpent = groupedJournals
                .Where(d => d.AccountNumber.StartsWith(dashboard.SavingTargetAccount.AccountNumber))
                .Sum(d => d.Total);

            currentCash = new BudgetAccountDTO
            {
                AccountId = dashboard.SavingTargetAccount.AccountId,
                DisplayName = dashboard.SavingTargetAccount.DisplayName ?? string.Empty,
                Budget = dashboard.TotalRevenue,
                Spent = savingTargetSpent,
                Percentage = dashboard.TotalRevenue != 0 ? Math.Round((savingTargetSpent / dashboard.TotalRevenue) * 100) : 0,
            };

            var today = current.Date;

            // Current period start; falls back to the last Thursday when no period is marked as current.
            var currentPeriodStart = await unitOfWork.Periods.SelectFirstOrDefault(p => p.IsCurrent, p => (DateTime?)p.From);
                    
            var periodStart = currentPeriodStart?.Date ?? today.AddDays(-(((int)today.DayOfWeek - (int)DayOfWeek.Thursday + 7) % 7));
            var last3DaysStart = today.AddDays(-2);
            var rangeStart = periodStart < last3DaysStart ? periodStart : last3DaysStart;

            var recentDetails = await unitOfWork.JournalDetail
                .SelectAll(j => j.Journal.CreatedAt >= rangeStart && j.Account.Number.StartsWith(dashboard.SavingTargetAccount.AccountNumber),
                           j => new { Date = j.Journal.CreatedAt.Date, Amount = j.Debit - j.Credit }); 

            decimal SumFrom(DateTime from) => recentDetails.Where(d => d.Date >= from).Sum(d => d.Amount);

            currentCashRecentSpent = new HomeBudgetDto.SavingTargetStattictisDto
            {
                Today = SumFrom(today),
                CurrentPeriod = SumFrom(periodStart),
                Last3Days = SumFrom(last3DaysStart),
                TotalRemains = totalRemains,
                CurrentCashBudgetAfterRemian = currentCash.Spent - Math.Max(0, availableFunds) - totalRemains,
            };
        }

        return new HomeBudgetDto
        {
            BudgetProgress = budgetProgress.Where(d => d.Spent < d.Budget),
            CurrentCash = currentCash,
            CurrentCashRecentSpent = currentCashRecentSpent,
            AvailibeFunds = new HomeBudgetDto.AvailibeFundsDto {
                OverBudget = overBudget,
                OtherExpenses = otherExpenses,
                NetAvailableFunds = availableFunds,
                TotalAvailableFunds = availableFunds,
                NetOtherExpensesTarget = otherExpneseTargets,
                TotalOtherExpensesTarget = otherExpneseTargets,
            }
        };
    }
    private async Task<IEnumerable<decimal>> GetLastPeriodsBalancesAsync(int count)
    {
        await using var scope = _scope.CreateAsyncScope();

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        return (await unitOfWork.Periods.
                TakeLastOrderBy(count, p => new { p.From, p.TotalAmount }, p => p.From.Date))
                .OrderBy(p => p.From).Select(p => p.TotalAmount);
    }
    private async Task<IEnumerable<decimal>> GetJournalsTypesSummary(DateTime current)
    {
        await using var scope = _scope.CreateAsyncScope();

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();


        // Pie Chart
        var journalsTypesSummary = (await unitOfWork.Journal
               .GetAll(j => j.CreatedAt.Date.Month == current.Month && j.CreatedAt.Date.Year == current.Year))
               .GroupBy(j => j.Type)
               .Select(j => new { j.Key, total = j.Sum(j => Math.Abs(j.Amount)) })
               .ToDictionary(x => x.Key, x => x.total);

        return new List<decimal> {
            journalsTypesSummary.GetValueOrDefault((byte)JournalTypes.Add),
            journalsTypesSummary.GetValueOrDefault((byte)JournalTypes.Subtract),
            journalsTypesSummary.GetValueOrDefault((byte)JournalTypes.Forward),
            journalsTypesSummary.GetValueOrDefault((byte)JournalTypes.Due),
            journalsTypesSummary.GetValueOrDefault((byte)JournalTypes.Investment),
        };

    }
    private async Task<(List<decimal> expenses, List<decimal> revenues, List<string> months)> GetLast12MonthJournalAsync(DateTime current)
    {
        await using var scope = _scope.CreateAsyncScope();

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        // Bar Chart 
        var last11Month = current.AddMonths(-11).Date;
        var firstDayInLast11Month = new DateTime(last11Month.Year, last11Month.Month, 1);
        var lastDayOfCurrentMonth = current.AddMonths(1).AddDays(-1).Date;
        

        List<decimal> expenses = new List<decimal>();
        List<decimal> revenues = new List<decimal>();
        List<string> months = new List<string>();

        var currentYearJournal = (await unitOfWork.Journal
                .GetAll(j => j.CreatedAt.Date >= firstDayInLast11Month.Date && j.CreatedAt.Date <= lastDayOfCurrentMonth.Date && (j.Type == (byte)JournalTypes.Subtract || j.Type == (byte)JournalTypes.Add)))
                .OrderBy(j => j.CreatedAt);

        var expensesMonthlyGrouped = currentYearJournal.Where(j => j.Type == (byte)JournalTypes.Subtract)
                                                       .GroupBy(j => new { j.CreatedAt.Year, j.CreatedAt.Month })
                                                       .Select(j => new { j.Key, Total = j.Sum(j => j.Amount * -1) })
                                                       .ToDictionary(j => j.Key, j => j.Total);


        var revenuesMonthlyGrouped = currentYearJournal.Where(j => j.Type == (byte)JournalTypes.Add)
                                                        .GroupBy(j => new { j.CreatedAt.Year, j.CreatedAt.Month })
                                                       .Select(j => new { j.Key, Total = j.Sum(j => j.Amount) })
                                                       .ToDictionary(j => j.Key, j => j.Total);


        var keys = expensesMonthlyGrouped.Keys;

        foreach (var k in keys)
        {
            expenses.Add(expensesMonthlyGrouped.TryGetValue(k, out decimal expensesValue) ? expensesValue : 0);

            revenues.Add(revenuesMonthlyGrouped.TryGetValue(k, out decimal revenueValue) ? revenueValue : 0);

            var month = new DateTime(k.Year, k.Month, 1).ToString("MMM yy", CultureInfo.CurrentCulture);

            months.Add(month);
        }

        return (expenses, revenues, months);
    }
    private async Task<AccountBalanceDTO> GetDashboardAccountBalance(HomeDashboaredAccountDto? account)
    {
        if (account == null || string.IsNullOrWhiteSpace(account.Number) || string.IsNullOrWhiteSpace(account.Name))
        {
            return new AccountBalanceDTO
            {
                AccountName = "No Account",
                Balance = 0.ToString("C")
            };
        }

        await using var scope = _scope.CreateAsyncScope();

        var accountService = scope.ServiceProvider.GetRequiredService<IAccountService>();

        var balance = await accountService.GetBalanceByNumber(account.Number);

        return new AccountBalanceDTO
        {
            AccountName = account.Name,
            Balance = balance.ToString("C")
        };
    }

    private GetHomeDTO GetEmptyHome()
    {
        return new GetHomeDTO
        {
            AccountsSummary = new List<AccountBalanceDTO>() {
                 new AccountBalanceDTO { AccountName = "No Account", Balance = "0" },
                 new AccountBalanceDTO { AccountName = "No Account", Balance = "0" },
                 new AccountBalanceDTO { AccountName = "No Account", Balance = "0" },
                 new AccountBalanceDTO { AccountName = "No Account", Balance = "0" },
            },
            LastPeriods = new List<decimal> { 0 , 0 , 0 , 0},
            JournalsTypesSummary = new List<decimal> { 0, 0},
            Expenses = new List<decimal> { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            Revenues = new List<decimal> { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            MonthsNames = new List<string> {
                "Jan", "Feb", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
            },
            DayRate = 0,
            PeriodDays = 0,
            Budget = new HomeBudgetDto
            {
                AvailibeFunds = new HomeBudgetDto.AvailibeFundsDto(),
                BudgetProgress = new List<BudgetAccountDTO> {
                    new BudgetAccountDTO {
                        Budget = 0,
                        Color = "",
                        DisplayName = "No Account",
                        Percentage = 0,
                        Spent = 0

                    } }
            }
        };
    }


}

