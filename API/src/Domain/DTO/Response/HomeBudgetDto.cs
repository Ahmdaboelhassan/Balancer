namespace Domain.DTO.Response;

public class HomeBudgetDto
{
   public IEnumerable<BudgetAccountDTO>? BudgetProgress { get; set;}
   public BudgetAccountDTO? CurrentCash { get; set; }
   public SavingTargetStattictisDto? CurrentCashRecentSpent { get; set; }
   public AvailibeFundsDto? AvailibeFunds { get; set; }


    public class SavingTargetStattictisDto
    {
        public decimal Today { get; set; }
        public decimal CurrentPeriod { get; set; }
        public decimal Last3Days { get; set; }
        public decimal CurrentCashBudgetAfterRemian { get; set; }
        public decimal TotalRemains { get; set; }
    }

    public class AvailibeFundsDto
    {
        public decimal OtherExpenses { get; set; }
        public decimal OverBudget { get; set; }
        public decimal NetAvailableFunds { get; set; }
        public decimal TotalAvailableFunds { get; set; }
        public decimal NetOtherExpensesTarget { get; set; }
        public decimal TotalOtherExpensesTarget { get; set; }

    }
}
