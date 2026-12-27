import TransactionItemsTable from "../../../components/common/TransactionItemsTable";
import type { ItemsProps } from "../../../components/common/TransactionForm";
export default function PurchaseItemsTable(props: ItemsProps) {
  return <TransactionItemsTable kind="purchase" {...props} />;
}
