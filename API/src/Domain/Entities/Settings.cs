using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class Settings
{
    public int Id { get; set; }
    public int? DefaultCreditAccount { get; set; }
    public int? DefaultDebitAccount { get; set; }
    public int? DefaultPeriodDays { get; set; }
    public decimal DefaultDayRate { get; set; }

    public int? ExpensesAccount { get; set; }
    public int? RevenueAccount { get; set; }
    public int? AssetsAccount { get; set; }
    public int? CurrentAssetsAccount { get; set; }
    public int? FixedAssetsAccount { get; set; }
    public int? CurrentCashAccount { get; set; }
    public int? LiabilitiesAccount { get; set; }
    public int? InvestmentAccount { get; set; }
    public int? BanksAccount { get; set; }
    public int? DrawersAccount { get; set; }
    public int? NotBudgetCostCenter { get; set; }
    public int? MonthPlanCostCenter { get; set; }
    public int LevelOneDigits { get; set; }
    public int LevelTwoDigits { get; set; }
    public int LevelThreeDigits { get; set; }
    public int LevelFourDigits { get; set; }
    public int LevelFiveDigits { get; set; }
    public int MaxAccountLevel { get; set; }

    // Navigation properties (all optional)
    [ForeignKey(nameof(DefaultCreditAccount))]
    public Account? DefaultCreditAccountNavigation { get; set; }
    [ForeignKey(nameof(DefaultDebitAccount))]
    public Account? DefaultDebitAccountNavigation { get; set; }
    [ForeignKey(nameof(ExpensesAccount))]
    public Account? ExpensesAccountNavigation { get; set; }
    [ForeignKey(nameof(RevenueAccount))]
    public Account? RevenueAccountNavigation { get; set; }
    [ForeignKey(nameof(AssetsAccount))]
    public Account? AssetsAccountNavigation { get; set; }
    [ForeignKey(nameof(CurrentAssetsAccount))]
    public Account? CurrentAssetsAccountNavigation { get; set; }
    [ForeignKey(nameof(FixedAssetsAccount))]
    public Account? FixedAssetsAccountNavigation { get; set; }
    [ForeignKey(nameof(CurrentCashAccount))]
    public Account? CurrentCashAccountNavigation { get; set; }
    [ForeignKey(nameof(LiabilitiesAccount))]
    public Account? LiabilitiesAccountNavigation { get; set; }
    [ForeignKey(nameof(InvestmentAccount))]
    public Account? InvestmentAccountNavigation { get; set; }
    [ForeignKey(nameof(BanksAccount))]
    public Account? BanksAccountNavigation { get; set; }
    [ForeignKey(nameof(DrawersAccount))]
    public Account? DrawersAccountNavigation { get; set; }
    [ForeignKey(nameof(NotBudgetCostCenter))]
    public CostCenter? NotBudgetCostCenterNavigation { get; set; }
    [ForeignKey(nameof(MonthPlanCostCenter))]
    public CostCenter? MonthPlanCostCenterNavigation { get; set; }
}
