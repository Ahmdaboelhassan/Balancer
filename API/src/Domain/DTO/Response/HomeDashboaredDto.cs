using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Response
{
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

}
