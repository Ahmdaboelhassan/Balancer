using Domain.DTO.Request;
using Domain.Enums;
using Domain.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;
[Route("[controller]")]
[ApiController]
[Authorize]
public class ReportController : ControllerBase
{

    private readonly IServiceContext _serviceContext;
    public ReportController(IServiceContext serviceContext)
    {
        _serviceContext = serviceContext;
    }

    [HttpPost("AccountStatement")]
    public async Task<IActionResult> AccountStatement(AccountStatementRequest request)
    {
        return Ok(await _serviceContext.ReportService.GetAccountStatement(request.From, request.To, request.Account, request.CostCenters, request.OpeningBalance));
    }
    
    [HttpPost("CostCenterStatement")]
    public async Task<IActionResult> CostCenterStatement(CostCenterStatementRequest request)
    {
        return Ok(await _serviceContext.ReportService.GetCostCenterStatement(request.From, request.To, request.CostCenters, request.OpeningBalance));
    }

    [HttpGet("IncomeStatement")]
    public async Task<IActionResult> IncomeStatement(DateTime from, DateTime to, int? costCenter)
    {
        return Ok(await _serviceContext.ReportService.GetIncomeStatement(from, to, costCenter));
    }
    [HttpGet("AccountsSummary")]
    public async Task<IActionResult> AccountsSummary(DateTime from, DateTime to, int? costCenter)
    {
        return Ok(await _serviceContext.ReportService.GetAccountsSummary(from, to, costCenter));
    }

    [HttpGet("BudgetSummary")]
    public async Task<IActionResult> BudgetSummary(DateTime from, DateTime to)
    {
        return Ok(await _serviceContext.ReportService.GetBudgetSummary(from, to));
    }

    [HttpGet("AccountsOverview")]
    public async Task<IActionResult> AccountsOverview(DateTime from, DateTime to, int? maxLevel, int? costCenter)
    {
        return Ok(await _serviceContext.ReportService.GetAccountsOverview(from, to, maxLevel, costCenter));
    }

    [HttpGet("AccountComparer")]
    public async Task<IActionResult> AccountComparer(DateTime? from, DateTime? to, int account, int? costCenter, int groupType, bool openingBalance)
    {
        return Ok(await _serviceContext.ReportService.GetAccountComparer(from, to ,account , costCenter , (AccountComparerGroups)groupType, openingBalance));
    }
    [HttpGet("BalanceSheet")]
    public async Task<IActionResult> GetBalanceSheet(DateTime to, int? maxLevel)
    {
        return Ok(await _serviceContext.ReportService.GetBalanceSheet(to , maxLevel));
    }
}
