using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;
public class DashboardSettings
{
    public int Id { get; set; }
    public int? Account1 { get; set; }
    public int? Account2 { get; set; }
    public int? Account3 { get; set; }
    public int? Account4 { get; set; }
    public decimal OtherExpensesTarget { get; set; }
    public decimal AddOnExpensesTarget { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalIncome { get; set; }
    public int? SavingTargetAccountId { get; set; }
    public string? SavingTargetDisplayName { get; set; }
    public string? SavingTargetNotes { get; set; }
    public bool ApplyOverBudgetToFunds { get; set; }

    [ForeignKey(nameof(SavingTargetAccountId))]
    public Account? SavingTargetAccount { get; set; }

    [ForeignKey(nameof(Account1))]
    public Account? Account1Navigation { get; set; }
    [ForeignKey(nameof(Account2))]
    public Account? Account2Navigation { get; set; }
    [ForeignKey(nameof(Account3))]
    public Account? Account3Navigation { get; set; }
    [ForeignKey(nameof(Account4))]
    public Account? Account4Navigation { get; set; }
}
