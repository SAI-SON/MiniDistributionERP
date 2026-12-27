import { Link, useParams } from "react-router-dom";
import { ArrowLeft } from "lucide-react";
import { useERP } from "../../hooks/useERP";
import { formatCurrency } from "../../utils/formatCurrency";
import { formatDate } from "../../utils/formatDate";
import { lineTotal } from "../../lib/store";
import PageHeader from "./PageHeader";
import DataTable from "./DataTable";
import Badge from "../ui/Badge";
import EmptyState from "./EmptyState";
export default function TransactionDetails({
  kind,
}: {
  kind: "purchase" | "sale";
}) {
  const { id } = useParams();
  const { store } = useERP();
  const buying = kind === "purchase";
  const base = buying ? "/purchases" : "/sales";
  const t = (buying ? store.purchases : store.sales).find((t) => t.id === id);
  const parties = buying ? store.suppliers : store.customers;
  return (
    <>
      <PageHeader
        title={t?.number ?? "Transaction details"}
        subtitle="Completed transaction · Read only"
        action={
          <Link className="btn btn-secondary" to={base}>
            <ArrowLeft size={17} /> Back
          </Link>
        }
      />
      {!t ? (
        <section className="panel">
          <EmptyState message="Transaction not found" />
        </section>
      ) : (
        <section className="panel form-stack">
          <div className="detail-grid">
            <div>
              <small>Date</small>
              <strong>{formatDate(t.date)}</strong>
            </div>
            <div>
              <small>{buying ? "Supplier" : "Customer"}</small>
              <strong>
                {parties.find((p) => p.id === t.partyId)?.name ?? "—"}
              </strong>
            </div>
            <div>
              <small>{buying ? "Supplier invoice" : "Payment type"}</small>
              <strong>{buying ? t.reference : t.paymentType}</strong>
            </div>
            <div>
              <small>Status</small>
              <Badge>Completed</Badge>
            </div>
          </div>
          <DataTable
            headers={["Product", "Quantity", "Rate", "Amount"]}
            rows={t.lines.map((l) => [
              store.products.find((p) => p.id === l.productId)?.name ?? "—",
              l.quantity,
              formatCurrency(l.rate),
              formatCurrency(lineTotal(l)),
            ])}
          />
          <div className="total-box">
            <span>Total</span>
            <strong>{formatCurrency(t.total)}</strong>
          </div>
        </section>
      )}
    </>
  );
}
