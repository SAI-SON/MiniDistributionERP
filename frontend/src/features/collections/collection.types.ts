export type Receipt = {
  id: string;
  number: string;
  date: string;
  customerId: string;
  amount: number;
  mode: "Cash" | "UPI" | "Bank Transfer";
  remarks: string;
  createdAt?: string;
  outstandingBefore?: number;
  outstandingAfter?: number;
};
