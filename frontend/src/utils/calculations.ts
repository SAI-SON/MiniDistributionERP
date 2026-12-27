// Demo arithmetic: two decimal places. Production must use C# decimal and PostgreSQL NUMERIC.
export const roundMoney = (amount: number) =>
  Math.round((amount + Number.EPSILON) * 100) / 100;
export const sumMoney = (amounts: number[]) =>
  roundMoney(amounts.reduce((sum, amount) => sum + amount, 0));
