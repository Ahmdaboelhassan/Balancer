using Application.Mappers;
using Domain.DTO.Both;
using Domain.DTO.Response;
using Domain.Entities;
using Domain.IRepository;
using Domain.IServices;

namespace Application.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SettingsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SettingDTO> GetSettings()
        {

            var settings = await _unitOfWork.Settings.GetFirst();

            if (settings == null)
                return new SettingDTO();

            return settings.ToDTO();
        }

        public async Task<ConfirmationResponse> EditSettings(SettingDTO settings)
        {
            var existingSettings = await _unitOfWork.Settings.GetFirst();

            if (existingSettings == null)
            {
                await _unitOfWork.Settings.AddAsync(settings.ToEntity());
                await _unitOfWork.SaveChangesAync();
                return new  ConfirmationResponse(){ IsSucceed = true, Message = "Settings created successfully."};
            }
       
            // Update existing settings

            existingSettings.DefaultCreditAccount = settings.DefaultCreditAccount;
            existingSettings.DefaultDebitAccount = settings.DefaultDebitAccount;
            existingSettings.DefaultPeriodDays = settings.DefaultPeriodDays;
            existingSettings.DefaultDayRate = settings.DefaultDayRate;
            existingSettings.ExpensesAccount = settings.ExpensesAccount;
            existingSettings.RevenueAccount = settings.RevenueAccount;
            existingSettings.AssetsAccount = settings.AssetsAccount;
            existingSettings.CurrentAssetsAccount = settings.CurrentAssetsAccount;
            existingSettings.FixedAssetsAccount = settings.FixedAssetsAccount;
            existingSettings.CurrentCashAccount = settings.CurrentCashAccount;
            existingSettings.LiabilitiesAccount = settings.LiabilitiesAccount;
            existingSettings.InvestmentAccount = settings.InvestmentAccount;
            existingSettings.BanksAccount = settings.BanksAccount;
            existingSettings.DrawersAccount = settings.DrawersAccount;
            existingSettings.LevelOneDigits = settings.LevelOneDigits;
            existingSettings.LevelTwoDigits = settings.LevelTwoDigits;
            existingSettings.LevelThreeDigits = settings.LevelThreeDigits;
            existingSettings.LevelFourDigits = settings.LevelFourDigits;
            existingSettings.LevelFiveDigits = settings.LevelFiveDigits;
            existingSettings.MaxAccountLevel = settings.MaxAccountLevel;
            existingSettings.NotBudgetCostCenter = settings.NotBudgetCostCenter;
            existingSettings.MonthPlanCostCenter = settings.MonthPlanCostCenter;
            
            _unitOfWork.Settings.Update(existingSettings);
            await _unitOfWork.SaveChangesAync();

            return new ConfirmationResponse() { IsSucceed = true, Message = "Settings updated successfully." };
        }


        public async Task<DashboardSettingsDTO> GetDashboardSettings()
        {
            var settings = await _unitOfWork.DashboardSettings.GetFirst();

            if (settings == null)
                return new DashboardSettingsDTO();

            return settings.ToDTO();
        }

        public async Task<ConfirmationResponse> EditDashboardSettings(DashboardSettingsDTO settings)
        {
            var existedSettings = await _unitOfWork.DashboardSettings.GetFirst();

            if (existedSettings == null)
            {
                await _unitOfWork.DashboardSettings.AddAsync(settings.ToEntity());
                await _unitOfWork.SaveChangesAync();
                return new ConfirmationResponse() { IsSucceed = true, Message = "Dashboard Settings created successfully." };
            }

            existedSettings.Account1 = settings.Account1;
            existedSettings.Account2 = settings.Account2;
            existedSettings.Account3 = settings.Account3;
            existedSettings.Account4 = settings.Account4;

            _unitOfWork.DashboardSettings.Update(existedSettings);
            await _unitOfWork.SaveChangesAync();

            return new ConfirmationResponse() { IsSucceed = true, Message = "Dashboard Settings updated successfully." };
        }

        public async Task<IEnumerable<BudgetAccountSettingsDTO>> GetBudgetAccountSettings()
        {
            var settings = await _unitOfWork.BudgetAccounts.GetAll();

            if (settings == null)
                return Enumerable.Empty<BudgetAccountSettingsDTO>();

            return settings.ToDTO();
        }

        public async Task<ConfirmationResponse> EditBudgetAccountSettings(BudgetSettingsDTO settings)
        {
            if (!settings.BudgetAccounts.Any())
                return new ConfirmationResponse() { IsSucceed = false, Message = "No Budget Account Settings provided to update." };

            if (settings.BudgetAccounts.Any(s => !Enum.IsDefined(s.PaidMethodId) || !Enum.IsDefined(s.TypeId)))
                return new ConfirmationResponse() { IsSucceed = false, Message = "Invalid Paid Method or Type in Budget Account Settings." };

            if (settings.SavingTargetAccountId.HasValue && !await _unitOfWork.Accounts.Exists(a => a.Id == settings.SavingTargetAccountId))
                return new ConfirmationResponse() { IsSucceed = false, Message = "Saving Target Account Not Found." };

            var existedSettings = await _unitOfWork.BudgetAccounts.GetAll();

            if (existedSettings.Any())
                _unitOfWork.BudgetAccounts.DeleteRange(existedSettings);

            await _unitOfWork.BudgetAccounts.AddRange(settings.BudgetAccounts.ToEntity());

            // Expenses targets, totals and over budget option are stored on DashboardSettings, saved in the same transaction
            var dashboardSettings = await _unitOfWork.DashboardSettings.GetFirst();

            if (dashboardSettings == null)
            {
                await _unitOfWork.DashboardSettings.AddAsync(new DashboardSettings
                {
                    OtherExpensesTarget = settings.OtherExpensesTarget,
                    AddOnExpensesTarget = settings.AddOnExpensesTarget,
                    TotalRevenue = settings.TotalRevenue,
                    TotalIncome = settings.TotalIncome,
                    SavingTargetAccountId = settings.SavingTargetAccountId,
                    SavingTargetDisplayName = settings.SavingTargetDisplayName,
                    SavingTargetNotes = settings.SavingTargetNotes,
                    ApplyOverBudgetToFunds = settings.ApplyOverBudgetToFunds
                });
            }
            else
            {
                dashboardSettings.OtherExpensesTarget = settings.OtherExpensesTarget;
                dashboardSettings.AddOnExpensesTarget = settings.AddOnExpensesTarget;
                dashboardSettings.TotalRevenue = settings.TotalRevenue;
                dashboardSettings.TotalIncome = settings.TotalIncome;
                dashboardSettings.SavingTargetAccountId = settings.SavingTargetAccountId;
                dashboardSettings.SavingTargetDisplayName = settings.SavingTargetDisplayName;
                dashboardSettings.SavingTargetNotes = settings.SavingTargetNotes;
                dashboardSettings.ApplyOverBudgetToFunds = settings.ApplyOverBudgetToFunds;
                _unitOfWork.DashboardSettings.Update(dashboardSettings);
            }

            await _unitOfWork.SaveChangesAync();

            return new ConfirmationResponse() { IsSucceed = true, Message = "Budget Account Settings saved successfully." };
        }
    }
}
