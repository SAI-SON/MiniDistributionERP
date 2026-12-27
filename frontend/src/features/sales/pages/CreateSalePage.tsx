import PageHeader from "../../../components/common/PageHeader";
import SalesForm from "../components/SalesForm";
export default function CreateSalePage() {
  return (
    <>
      <PageHeader
        title="New sale"
        subtitle="Enter transaction details and product quantities."
      />
      <SalesForm />
    </>
  );
}
