namespace Domain.DTO.Response;

public class HomeBudgetDto
{
   public IEnumerable<BudgetAccountDTO>? BudgetProgress { get; set;}
   public BudgetAccountDTO? CurrentCash { get; set; }
   public SavingTargetStattictisDto? CurrentCashRecentSpent { get; set; }
   public decimal OtherExpenses { get; set; }
   public decimal OverBudget { get; set; }
   public decimal AvailableFunds { get; set; }
   public decimal Target { get; set; }


    public class SavingTargetStattictisDto
    {
        public decimal Today { get; set; }
        public decimal CurrentPeriod { get; set; }
        public decimal Last3Days { get; set; }
        public decimal CurrentCashBudgetAfterRemian { get; set; }
        public decimal TotalRemains { get; set; }
    }
}
