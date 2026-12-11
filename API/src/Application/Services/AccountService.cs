using Domain.DTO.Request;
using Domain.DTO.Response;
using Domain.Entities;
using Domain.IRepository;
using Domain.IServices;
using System.IO.Compression;
using System.Linq.Expressions;
using System.Text;

namespace Application.Services;
public class AccountService : IAccountService
{
    private readonly IUnitOfWork _uow;
    private readonly IAccountNumberService _accountNumberService;
    public AccountService(IUnitOfWork uow, IAccountNumberService accountNumberService)
    {
        _uow = uow;
        _accountNumberService = accountNumberService;
    }
    public async Task<IEnumerable<GetAccountDTO>> GetAll(bool archive = false)
    {
        return (await _uow.Accounts.GetAll(x => x.IsArchive == archive ,"Parent"))
            .OrderBy(a => a.Level).Select(a =>
            new GetAccountDTO
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                ParentId = a.ParentId,
                AccountNumber = a.Number,
                ParentNumber = a.Parent?.Number,
                ParentName = a.Parent?.Name,
                IsParent = a.IsParent,
                IsArchive = a.IsArchive,

            });
    }
    public async Task<IEnumerable<AccountingTreeItem>> GetPrimaryAccounts() {

        return await _uow.Accounts.SelectAll(a => a.ParentId == null, a => new AccountingTreeItem { Name = a.Name, Number = a.Number, Id = a.Id, Level = a.Level });
    }
    public async Task<IEnumerable<AccountingTreeItem>> GetChilds(int id)
    {
        return await _uow.Accounts.SelectAll(a => a.ParentId == id, a => new AccountingTreeItem { Name = a.Name, Number = a.Number, Id = a.Id, Level = a.Level, IsArchived = a.IsArchive });

    }
    public async Task<IEnumerable<GetAccountDTO>> Search(string criteria) {
        var allAccounts = await _uow.Accounts.GetAll(a => a.Name.Contains(criteria), "Parent");
        return allAccounts.Select(a =>
            new GetAccountDTO
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                ParentId = a.ParentId,
                AccountNumber = a.Number,
                ParentNumber = a.Parent?.Number,
                ParentName = a.Parent?.Name,
                IsParent = a.IsParent,
                IsArchive = a.IsArchive
            });
    }
    public async Task<IEnumerable<SelectItemDTO>> GetSelectList(Expression<Func<Account, bool>>? criteria = null)
    {
        return (await _uow.Accounts.SelectAll(criteria is null ? a => true : criteria, a => new SelectItemDTO { Id = a.Id, Name = a.Name })).OrderBy(a => a.Name);
    }
    public async Task<GetAccountDTO?> GetById(int id)
    {
        var account = await _uow.Accounts.Get(a => a.Id == id, "Parent");

        if (account is null || id == 0)
            return new GetAccountDTO();

        return new GetAccountDTO
        {
            Id = account.Id,
            Name = account.Name,
            Description = account.Description,
            ParentId = account.ParentId,
            AccountNumber = account.Number,
            ParentNumber = account.Parent?.Number,
            ParentName = account.Parent?.Name,
            IsParent = account.IsParent,
            IsArchive = account.IsArchive,
            Accounts = await GetSelectList(a => a.Id != id)
        };
    }
    public async Task<ConfirmationResponse> Create(CreateAccountDTO DTO)
    {

        var response = await _accountNumberService.GetAccountNumberAndLevel(DTO);

        if (!response.IsSucceed)
            return new ConfirmationResponse { Message = response.Message };

        var newAccount = new Account
        {
            IsParent = false,
            Description = DTO.Description,
            Name = DTO.Name,
            ParentId = DTO.ParentId > 0 ? DTO.ParentId : null,
            Level = response.AccountLevel,
            Number = response.AccountNumber,
            IsArchive = DTO.IsArchive,
        };

        await _uow.Accounts.AddAsync(newAccount);
        await _uow.SaveChangesAync();
        return new ConfirmationResponse { IsSucceed = true, Message = "Account Has Been Created Successfully" }; ;

    }
    public async Task<ConfirmationResponse> Edit(CreateAccountDTO DTO)
    {
        var account = await _uow.Accounts.Get(DTO.Id);
        if (account == null)
            return new ConfirmationResponse { IsSucceed = false, Message = "Account Not Found" };

        if (account.IsParent && !account.ParentId.Equals(DTO.ParentId))
            return new ConfirmationResponse { IsSucceed = false, Message = "Can Not Change Account Number Because It Has Childs" };

        if (DTO.ParentId == account.Id)
            return new ConfirmationResponse { IsSucceed = false, Message = "Account Can Not Be A Parent For Him Self" };

        int? oldParentId = account?.ParentId;

        // If Change In Basic Data Only
        if (oldParentId.Equals(DTO.ParentId))
        {
            account.Name = DTO.Name;
            account.Description = DTO.Description;
            account.IsArchive = DTO.IsArchive;

            _uow.Accounts.Update(account);
            await _uow.SaveChangesAync();

            return new ConfirmationResponse { IsSucceed = true, Message = "Account Has Been Updated Successfully" };
        }


        var response = await _accountNumberService.GetAccountNumberAndLevel(DTO);

        if (!response.IsSucceed)
            return new ConfirmationResponse { Message = response.Message };

        account.ParentId = DTO.ParentId;
        account.Name = DTO.Name;
        account.Description = DTO.Description;
        account.Level = response.AccountLevel;
        account.Number = response.AccountNumber;


        _uow.Accounts.Update(account);
        await _uow.SaveChangesAync();

        if (!await _uow.Accounts.Exists(a => a.ParentId == oldParentId && a.Id != account.Id))
        {
            await _uow.Accounts.ExecuteUpdateAsync(a => a.Id == oldParentId, e => e.SetProperty(a => a.IsParent, false));
            await _uow.SaveChangesAync();
        }

        return new ConfirmationResponse { IsSucceed = true, Message = "Account Has Been Updated Successfully" };
    }
    public async Task<ConfirmationResponse> Delete(int id)
    {
        var account = await _uow.Accounts.Get(id);
        if (account == null)
            return new ConfirmationResponse { Message = "Account Not Found" };

        if (account.IsParent)
            return new ConfirmationResponse { Message = "Can not Remove The Account Because It Has Childs" };

        if (await _uow.JournalDetail.Exists(d => d.AccountId == id))
            return new ConfirmationResponse { Message = "Can not Remove The Account Because There Are Transactions On It" };


        account.IsDeleted = true;
        _uow.Accounts.Update(account);

        if (account.ParentId != null)
        {
            var parentAccountHasOtherChild = await _uow.Accounts.Exists(a => a.ParentId == account.ParentId && !a.IsDeleted && a.Id != account.Id);

            if (!parentAccountHasOtherChild)
            {
                var parentAccount = await _uow.Accounts.Get(account.ParentId.Value);
                parentAccount.IsParent = false;
                _uow.Accounts.Update(parentAccount);
            }
        }

        await _uow.SaveChangesAync();

        return new ConfirmationResponse { IsSucceed = true, Message = "Account Deleted Successfully" };
    }
    public async Task<decimal> GetBalance(int accId)
    {
        var account = await _uow.Accounts.Get(accId);
        if (account == null) return 0;

        var balance = await _uow
            .JournalDetail
            .Sum(d => d.Account.Number.StartsWith(account.Number)
            , d => d.Debit - d.Credit);

        return balance;
    }
    public async Task<decimal> GetBalanceByNumber(string accountNumber)
    {
        if (string.IsNullOrEmpty(accountNumber)) return 0;

        var balance = await _uow.JournalDetail.Sum(d => d.Account.Number.StartsWith(accountNumber), d => d.Debit - d.Credit);

        return balance;
    }

    public async Task<AccountBalanceDTO> GetBalanceBasedOnType(AccountBalanceRequest request)
    {
        var (accId, from, to, costCenterIds, matchAllCostCenters, openingBalance) = (request.Id, request.From, request.To, request.CostCenters, request.MatchAllCostCenters, request.OpeningBalance);

        var filterByCostCenters = costCenterIds is { Count: > 0 };
        var matchAll = matchAllCostCenters ?? false;
        var costCenterIdsList = filterByCostCenters ? costCenterIds!.Distinct().ToList() : new List<int>();

        var account = (await _uow.Accounts.SelectAllOrderByDesc(x => x.Id ==accId,  x => new { x.Number, x.Description, x.Name }, x => x.Id)).FirstOrDefault();
        var settings = (await _uow.Settings.SelectAllOrderByDesc(x => true, x => new { x.RevenueAccount, x.ExpensesAccount }, x => x.Id)).FirstOrDefault();
        var accountBudgetNotes = (await _uow.BudgetAccounts.SelectAll(a => a.AccountId == accId, a => a.Notes)).FirstOrDefault();

        if (account is null || settings is null)
            return new AccountBalanceDTO ();

        var RevExpNumbers = await _uow.Accounts.SelectAll(a => a.Id == settings.RevenueAccount || a.Id == settings.ExpensesAccount, a => a.Number);

        var isLimtedToMonth = openingBalance.HasValue ? !openingBalance!.Value : RevExpNumbers.Any(account.Number.StartsWith);

        var amount = await _uow.JournalDetail
                   .Sum(d => d.Account.Number.StartsWith(account.Number)
                    && (!isLimtedToMonth ||  (d.Journal.CreatedAt.Date >= from && d.Journal.CreatedAt.Date <= to))
                    && (!filterByCostCenters || (matchAll ? costCenterIdsList.All(id => d.CostCenters.Any(cc => cc.CostCenterId == id)) : d.CostCenters.Any(cc => costCenterIdsList.Contains(cc.CostCenterId)))),
                    d => d.Debit - d.Credit);

        return new AccountBalanceDTO
        {
            AccountId = accId,
            AccountName = account.Name,
            Balance = amount.ToString("c"),
            IsRevExp = isLimtedToMonth,
            IsCredit = amount < 0,
            AccountDescreption = string.Join(" - ", new[] { account.Description, accountBudgetNotes }.Where(d => !string.IsNullOrEmpty(d))),
            LastJournal = await _uow.Accounts.GetLastAccountJournal(accId, costCenterIdsList, matchAll),
        };
    }

    public async Task<decimal> GetBalance(Account account)
    {
        if (account is null) return 0;

        return await _uow.JournalDetail
            .Sum(d => d.Account.Number.StartsWith(account.Number), d => d.Debit - d.Credit);
    }
}
