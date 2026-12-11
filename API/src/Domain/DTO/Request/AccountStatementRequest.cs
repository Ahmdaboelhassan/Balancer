namespace Domain.DTO.Request;
public class AccountStatementRequest
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Account { get; set; }
    public List<int>? CostCenters { get; set; }
    public bool MatchAllCostCenters { get; set; }
    public bool OpeningBalance { get; set; }
}
