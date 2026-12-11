using Domain.DTO.Response;
using Domain.Enums;

namespace Domain.IServices;
public interface IReportService 
{

    Task<AccountStatement> GetAccountStatement(DateTime? from, DateTime? to, int accountId, IReadOnlyCollection<int>? costCenterIds, bool openingBalance);
    Task<AccountStatement> GetCostCenterStatement(DateTime? from, DateTime? to, IReadOnlyCollection<int>? costCenterIds, bool openingBalance);
    Task<IEnumerable<AccountSummaryDTO>> GetIncomeStatement(DateTime from, DateTime to, int? costCenterId);
    Task<IEnumerable<AccountSummaryDTO>> GetAccountsSummary(DateTime from, DateTime to, int? costCenterId);
    Task<IEnumerable<AccountSummaryDTO>> GetBalanceSheet(DateTime to, int? maxLevel);
    Task<IEnumerable<AccountSummaryDTO>> GetAccountsOverview(DateTime from, DateTime to, int? maxLevel, int? costCenterId);
    Task<BudgetSummaryReportDTO> GetBudgetSummary(DateTime from, DateTime to);
    Task<AccountComparerDTO> GetAccountComparer(DateTime? from, DateTime? to, int accountId, int? costCenterId, AccountComparerGroups groupType, bool openingBalance);
}


