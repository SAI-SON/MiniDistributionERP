export type Movement = {
  id: string;
  date: string;
  productId: string;
  reference: string;
  type: "IN" | "OUT";
  quantity: number;
  before: number;
  after: number;
};
