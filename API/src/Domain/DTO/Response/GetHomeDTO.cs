using Domain.Entities;

namespace Domain.DTO.Response;

public class GetHomeDTO
{
    public IEnumerable<AccountBalanceDTO>? AccountsSummary { get; set; }
    public IEnumerable<decimal>? LastPeriods { get; set; }
    public IEnumerable<decimal>? JournalsTypesSummary { get; set; }
    public IEnumerable<decimal>? Expenses { get; set; }
    public IEnumerable<decimal>? Revenues{ get; set; }
    public IEnumerable<string>? MonthsNames{ get; set; }
    public HomeBudgetDto? Budget { get; set; }
    public int? OutSideBudgetCostCenterId { get; set; }
    public int? MonthPlanCostCenterId { get; set; }
    public decimal DayRate { get; set; }
    public decimal PeriodDays { get; set; }
}


public class CurrentCashDto
{
    public int AccountId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public decimal Spent { get; set; }
    public decimal Today { get; set; }
    public decimal CurrentPeriod { get; set; }
    public decimal Last3Days { get; set; }
    public decimal TotalRemains { get; set; }
    public decimal BudgetAfterRemain { get; set; }
}

public record HomeDashboaredDto
{
    public HomeDashboaredAccountDto? Account1 { get; set; }
    public HomeDashboaredAccountDto? Account2 { get; set; }
    public HomeDashboaredAccountDto? Account3 { get; set; }
    public HomeDashboaredAccountDto? Account4 { get; set; }
    public HomeDashboaredSavingTargetAccountDto? SavingTargetAccount { get; set; }
    public decimal OtherExpensesTarget { get; set; }
    public decimal AddOnExpensesTarget { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalIncome { get; set; }
    public bool ApplyOverBudgetToFunds { get; set; }
}

public record HomeDashboaredSavingTargetAccountDto
{
    public int AccountId { get; set; }
    public string AccountNumber { get; set; }
    public string AccountName { get; set; }
    public string? DisplayName { get; set; }
}

public record HomeDashboaredAccountDto
{
    public string? Number { get; set; }
    public string? Name { get; set; }
}

public record HomeDashboaredSettingsDto
{
    public string? FixedAssetAccountNumber { get; set; }
    public string? ExpensesAccountNumber { get; set; }
    public int? OutsideBudgetCostCenter { get; set; }
    public int? MonthPlanCostCenter { get; set; }
    public decimal DefaultDayRate { get; set; }
    public decimal? DefaultPeriodDays { get; set; }
}
