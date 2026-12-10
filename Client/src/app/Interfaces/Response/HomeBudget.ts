import { BudgetProgress } from './BudgetProgress';

export interface CurrentCash {
  accountId: number;
  displayName: string;
  budget: number;
  spent: number;
  today: number;
  currentPeriod: number;
  last3Days: number;
  totalRemains: number;
  budgetAfterRemain: number;
}

export interface HomeBudget {
  budgetProgress: BudgetProgress[];
  currentCash?: CurrentCash | null;
  otherExpenses: number;
  overBudget: number;
  availableFunds: number;
  target: number;
}
