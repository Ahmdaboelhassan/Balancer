namespace Domain.DTO.Response;
public class JournalListItemDTO
{
    public int Id { get; set; }
    public int Code { get; set; }
    public string Detail { get; set; }
    public string? Description { get; set; }
    public string CreatedAt { get; set; }
    public byte Type { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
    public int periodId { get; set; }
    public List<string?> CostCenters { get; set; } = new List<string?>();
}
