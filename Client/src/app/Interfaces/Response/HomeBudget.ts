import { BudgetProgress } from './BudgetProgress';

export interface AvailibeFunds {
  otherExpenses: number;
  overBudget: number;
  netAvailableFunds: number;
  totalAvailableFunds: number;
  netOtherExpensesTarget: number;
  totalOtherExpensesTarget: number;
}

export interface HomeBudget {
  budgetProgress: BudgetProgress[];
  currentCash?: BudgetProgress | null;
  availibeFunds?: AvailibeFunds | null;
  totalRemains: number;
  currentCashBudgetAfterRemian: number;
}
