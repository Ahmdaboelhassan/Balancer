export interface DashboardSettingsDTO {
  id: number;
  account1: number;
  account2: number;
  account3: number;
  account4: number;
  otherExpensesTarget: number;
  addOnExpensesTarget: number;
  totalRevenue: number;
  totalIncome: number;
  savingTargetAccountId?: number | null;
  savingTargetDisplayName?: string | null;
  savingTargetNotes?: string | null;
  applyOverBudgetToFunds: boolean;
}
