namespace Domain.DTO.Response;

public class HomeBudgetDto
{
   public IEnumerable<BudgetAccountDTO>? BudgetProgress { get; set;}
   public CurrentCashDto? CurrentCash { get; set; }
   public decimal OtherExpenses { get; set; }
   public decimal OverBudget { get; set; }
   public decimal AvailableFunds { get; set; }
   public decimal Target { get; set; }
}
