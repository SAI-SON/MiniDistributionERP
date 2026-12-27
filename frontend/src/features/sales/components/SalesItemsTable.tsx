import TransactionItemsTable from "../../../components/common/TransactionItemsTable";
import type { ItemsProps } from "../../../components/common/TransactionForm";
export default function SalesItemsTable(props: ItemsProps) {
  return <TransactionItemsTable kind="sale" {...props} />;
}
