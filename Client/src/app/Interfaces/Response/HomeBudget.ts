import { BudgetProgress } from './BudgetProgress';

export interface AvailibeFunds {
  otherExpenses: number;
  overBudget: number;
  netAvailableFunds: number;
  totalAvailableFunds: number;
  netOtherExpensesTarget: number;
  totalOtherExpensesTarget: number;
}

export interface SavingTargetStattictisDto {
  today: number;
  currentPeriod: number;
  last3Days: number;
  currentCashBudgetAfterRemian: number;
  totalRemains: number;
}

export interface HomeBudget {
  currentCashRecentSpent?: SavingTargetStattictisDto | null;
  budgetProgress: BudgetProgress[];
  currentCash?: BudgetProgress | null;
  availibeFunds?: AvailibeFunds | null;
}
