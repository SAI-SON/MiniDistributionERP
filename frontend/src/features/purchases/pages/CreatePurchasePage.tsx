import PageHeader from "../../../components/common/PageHeader";
import PurchaseForm from "../components/PurchaseForm";
export default function CreatePurchasePage() {
  return (
    <>
      <PageHeader
        title="New purchase"
        subtitle="Enter transaction details and product quantities."
      />
      <PurchaseForm />
    </>
  );
}
