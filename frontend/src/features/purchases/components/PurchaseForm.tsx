import TransactionForm from "../../../components/common/TransactionForm";
import PurchaseItemsTable from "./PurchaseItemsTable";
export default function PurchaseForm() {
  return <TransactionForm kind="purchase" Items={PurchaseItemsTable} />;
}
