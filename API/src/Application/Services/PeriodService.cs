using Domain.DTO.Request;
using Domain.DTO.Response;
using Domain.Entities;
using Domain.IRepository;
using Domain.IServices;
using Domain.Static;

namespace Application.Services;
internal class PeriodService : IPeriodService
{
    private readonly IUnitOfWork _uow;
    public PeriodService(IUnitOfWork uow)
    {
        _uow = uow;
    }
    public async Task<IEnumerable<PeriodListItemDTO>> Search(string criteria)
    {
        var periods = await _uow.Periods.GetAll(p => p.Name.Contains(criteria));

        return periods.OrderByDescending(p => p.To).Select( sp => new PeriodListItemDTO
        {
            Id = sp.Id,
            Name = sp.Name,
            From = sp.From.ToShortDateString(),
            To = sp.To.ToShortDateString(),
            TotalAmount = sp.TotalAmount,
            IsCurrent = sp.IsCurrent,
            PeriodBudget = sp.PeriodBudget,
            Remains = sp.PeriodBudget.HasValue ? (sp.PeriodBudget > 0 ? sp.TotalAmount - sp.PeriodBudget : Math.Abs(sp.PeriodBudget.Value) - Math.Abs(sp.TotalAmount)) : null,
            IncreasedBalance = sp.TotalAmount >= 0,

        });
    }
    public async Task<IEnumerable<PeriodListItemDTO>> GetAll(int page)
    {
        const int pageSize = 20;

        return await _uow.Periods.SelectSome(p => true,
          sp => new PeriodListItemDTO
          {
              Id = sp.Id,
              Name = sp.Name,
              From = sp.From.ToShortDateString(),
              To = sp.To.ToShortDateString(),
              IsCurrent = sp.IsCurrent,
              TotalAmount = sp.TotalAmount,
              IncreasedBalance = sp.TotalAmount >= 0,
              PeriodBudget = sp.PeriodBudget,
              Remains = sp.PeriodBudget.HasValue ? (sp.PeriodBudget > 0 ? sp.TotalAmount - sp.PeriodBudget : Math.Abs(sp.PeriodBudget.Value) - Math.Abs(sp.TotalAmount)) : null
          }, p => p.To, page, pageSize);
    }
    public async Task<IEnumerable<PeriodListItemDTO>> GetAll(DateTime From, DateTime To)
    {
        var periods = await _uow.Periods.GetAll(p => (p.From >= From.Date || p.To >= From.Date) && p.From <= To.Date);  
        return periods.OrderByDescending(p => p.To).Select(sp => new PeriodListItemDTO
        {
            Id = sp.Id,
            Name = sp.Name,
            From = sp.From.ToShortDateString(),
            To = sp.To.ToShortDateString(),
            IsCurrent = sp.IsCurrent,
            TotalAmount = sp.TotalAmount,
            IncreasedBalance = sp.TotalAmount >= 0,
            PeriodBudget = sp.PeriodBudget,
            Remains = sp.PeriodBudget.HasValue ? (sp.PeriodBudget > 0 ? sp.TotalAmount - sp.PeriodBudget : Math.Abs(sp.PeriodBudget.Value) - Math.Abs(sp.TotalAmount)) : null,
        });
    }

    public async Task<IEnumerable<SelectItemDTO>> GetAllSelectList()
    {
        var periods = await _uow.Periods.GetAll();
        return periods.OrderByDescending(p => p.CreatedAt).Select(p => new SelectItemDTO { Id = p.Id, Name = p.Name });
    }
    public async Task<GetPeriodDTO?> New()
    {
        var DTO = new GetPeriodDTO();
        var lastPeriod = await _uow.Periods.GetLastOrderBy(p => p.Id);

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(MagicStrings.TimeZone);
        var time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);

        var Settings = await _uow.Settings.GetFirst();
        DTO.DaysCount = Settings?.DefaultPeriodDays ?? 7;
        DTO.From = lastPeriod != null ? lastPeriod.To.AddDays(1) : time;
        DTO.To = DTO.From.AddDays(DTO.DaysCount - 1);
        DTO.PeriodBudget = lastPeriod?.PeriodBudget;
        DTO.Notes = string.IsNullOrWhiteSpace(lastPeriod?.Notes) || lastPeriod?.Notes?.Trim().StartsWith("Period In") == true ? $"Period In {time.ToShortTimeString()}" : $"From Last Period:\n{lastPeriod.Notes}";
        DTO.IsCurrent = true;
        return DTO;
    }
    public async Task<GetPeriodDTO> GetById(int id)
    {
        var period = await _uow.Periods.Get(p => p.Id == id, "Journals");

        if (period == null)
            return new GetPeriodDTO();


        var periodDto = new GetPeriodDTO
        {
            CreatedAt = period.CreatedAt.ToString("F"),
            DaysCount = period.DaysCount,
            From = period.From,
            To = period.To,
            Id = period.Id,
            Name = period.Name,
            Notes = period.Notes,
            TotalAmount = period.TotalAmount,
            LastUpdatedAt = period.LastUpdatedAt?.ToString("F") ?? "",
            PeriodBudget = period.PeriodBudget,
            IsCurrent = period.IsCurrent
        };

        return periodDto;
    }
    public async Task<GetPeriodDTO> GetLast()
    {
        var lastPeriod = await _uow.Periods.GetLastOrderBy(p => p.Id ,"Journals");
        if (lastPeriod == null)
            return new GetPeriodDTO();

        var lastPeriodDto = new GetPeriodDTO
        {
            CreatedAt = lastPeriod.CreatedAt.ToString("F"),
            DaysCount = lastPeriod.DaysCount,
            From = lastPeriod.From,
            To = lastPeriod.To,
            Id = lastPeriod.Id,
            Name = lastPeriod.Name,
            Notes = lastPeriod.Notes,
            TotalAmount = lastPeriod.TotalAmount,
            LastUpdatedAt = lastPeriod.LastUpdatedAt?.ToString("F") ?? "",
            PeriodBudget = lastPeriod.PeriodBudget,
            IsCurrent = lastPeriod.IsCurrent
        };

        return lastPeriodDto;
    }
    public async Task<ConfirmationResponse> Create(CreatePeriodDTO DTO)
    {
        var From = DTO.From;
        var To = DTO.To;

        int periodNo = await GetPeriodNumber(From, DTO.Id);

        var periodName = $"Period No. {periodNo} In Month {From.Month} In Year {From.Year}";

        if (DTO.From > DTO.To)
            return new ConfirmationResponse { IsSucceed = false, Message = "From Date Can Not Be Bigger Than To Date"};

        var days = DTO.To.Subtract(DTO.From).TotalDays + 1;
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(MagicStrings.TimeZone);
        var time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);


        if (DTO.IsCurrent)
            await _uow.Periods
                    .ExecuteUpdateAsync(p => p.IsCurrent, e => e.SetProperty(p => p.IsCurrent, false));
        
        var newPeriod = new Period
        {
            Name = periodName,
            From = DTO.From,
            To = To,
            CreatedAt = time,
            DaysCount = (int)days,
            Notes = DTO.Notes,
            PeriodBudget = DTO.PeriodBudget,
            IsCurrent = DTO.IsCurrent,
        };
        await _uow.Periods.AddAsync(newPeriod);
        await _uow.SaveChangesAync();
        return new ConfirmationResponse { IsSucceed = true , Message = "Period Has Been Created Successfully"};
    }
    public async Task<ConfirmationResponse> Edit(CreatePeriodDTO DTO)
    {
        if (DTO.Id == 0)
            return await Create(DTO);

        var period = await _uow.Periods.Get(DTO.Id);
        if (period is null)
            return new ConfirmationResponse { IsSucceed = false, Message = "Period Is Not Exist!" };

        if (DTO.From > DTO.To)
            return new ConfirmationResponse { IsSucceed = false, Message = "From Date Can Not Be Bigger Than To Date" };

        var days = DTO.To.Subtract(DTO.From).TotalDays + 1;

        var From = DTO.From;
        int periodNo = await GetPeriodNumber(From, DTO.Id);

        var periodName = $"Period No. {periodNo} In Month {From.Month} In Year {From.Year}";

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(MagicStrings.TimeZone);
        var time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);

        if (period.IsCurrent && !DTO.IsCurrent)
            return new ConfirmationResponse { IsSucceed = false, Message = "You Can Not Change Current Period To Not Current!" };

        if (period.IsCurrent != DTO.IsCurrent && DTO.IsCurrent)
            await _uow.Periods
                    .ExecuteUpdateAsync(p => p.IsCurrent, e => e.SetProperty(p => p.IsCurrent, false));

        period.Name = periodName;
        period.From = DTO.From;
        period.To = DTO.To;
        period.LastUpdatedAt = time;
        period.DaysCount = (int)days;
        period.Notes = DTO.Notes;
        period.PeriodBudget = DTO.PeriodBudget;
        period.IsCurrent = DTO.IsCurrent;

        _uow.Periods.Update(period);
        await _uow.SaveChangesAync();
        return new ConfirmationResponse { IsSucceed = true, Message = "Period Has Been Updated Successfully" };
    }
    public async Task<ConfirmationResponse> Delete(int id)
    {
        var period = await _uow.Periods.Get(p => p.Id == id, "Journals");

        if (period is null || period.IsDeleted)  
            return new ConfirmationResponse { IsSucceed = false, Message = "Period Is Not Exist!" };

        if (period.IsCurrent)
            return new ConfirmationResponse { IsSucceed = false, Message = "You Can Not Delete Current Period!" };

        var JournalIds = period.Journals.Select(j => j.Id);

        await _uow.JournalDetail.ExecuteUpdateAsync(d => JournalIds.Contains(d.JournalId), e => e.SetProperty(d => d.IsDeleted, true));
        await _uow.Journal.ExecuteUpdateAsync(j => j.PeriodId == id, e => e.SetProperty(j => j.IsDeleted ,true));

        period.IsDeleted = true;
        period.Journals.Clear();

        _uow.Periods.Update(period);
        await _uow.SaveChangesAync();
        return  new ConfirmationResponse { IsSucceed = true, Message = "Period Has Been Deleted Successfully" }; ;
    }
    private async Task<int> GetPeriodNumber(DateTime FromDate , int Id)
    {
        int periodsInSameMonth = await _uow.Periods.Count(p => p.From < FromDate && p.From.Month == FromDate.Month && p.From.Year == FromDate.Year && p.Id != Id);
        return periodsInSameMonth == 0 ? 1 : periodsInSameMonth + 1;
    }

}
