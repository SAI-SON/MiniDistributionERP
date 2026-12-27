import PageHeader from "../../../components/common/PageHeader";
import CollectionForm from "../components/CollectionForm";
export default function CreateCollectionPage() {
  return (
    <>
      <PageHeader
        title="New collection"
        subtitle="Record a payment against customer outstanding."
      />
      <CollectionForm />
    </>
  );
}
