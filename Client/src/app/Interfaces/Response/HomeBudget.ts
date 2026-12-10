import { BudgetProgress } from './BudgetProgress';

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
  otherExpenses: number;
  overBudget: number;
  availableFunds: number;
  target: number;
}
