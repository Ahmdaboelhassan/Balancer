export interface JournalListItem {
  id: number;
  code: number;
  detail: string;
  description?: string;
  createdAt: string;
  type: number;
  amount: number;
  notes: string;
  periodId: number;
  costCenters: string[];
}
