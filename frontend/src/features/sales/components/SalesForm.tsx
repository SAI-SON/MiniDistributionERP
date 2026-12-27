import TransactionForm from "../../../components/common/TransactionForm";
import SalesItemsTable from "./SalesItemsTable";
export default function SalesForm() {
  return <TransactionForm kind="sale" Items={SalesItemsTable} />;
}
