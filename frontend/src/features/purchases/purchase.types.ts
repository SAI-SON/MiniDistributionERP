export type Line = { productId: string; quantity: number; rate: number };
export type Transaction = {
  id: string;
  number: string;
  date: string;
  partyId: string;
  reference: string;
  paymentType: "Cash" | "Credit" | "";
  lines: Line[];
  total: number;
  createdAt?: string;
};
