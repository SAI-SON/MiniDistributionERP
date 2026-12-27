import { Link, useParams } from "react-router-dom";
import { ArrowLeft } from "lucide-react";
import { useERP } from "../../../hooks/useERP";
import PageHeader from "../../../components/common/PageHeader";
import EmptyState from "../../../components/common/EmptyState";
import Badge from "../../../components/ui/Badge";
import { formatCurrency } from "../../../utils/formatCurrency";
import { formatDate } from "../../../utils/formatDate";
export default function CollectionDetailsPage() {
  const { id } = useParams();
  const { store } = useERP();
  const r = store.collections.find((c) => c.id === id);
  return (
    <>
      <PageHeader
        title={r?.number ?? "Receipt details"}
        subtitle="Completed collection · Read only"
        action={
          <Link className="btn btn-secondary" to="/collections">
            <ArrowLeft size={17} /> Back
          </Link>
        }
      />
      <section className="panel form-stack">
        {r ? (
          <>
            <div className="detail-grid">
              <div>
                <small>Date</small>
                <strong>{formatDate(r.date)}</strong>
              </div>
              <div>
                <small>Customer</small>
                <strong>
                  {store.customers.find((c) => c.id === r.customerId)?.name ??
                    "—"}
                </strong>
              </div>
              <div>
                <small>Payment mode</small>
                <strong>{r.mode}</strong>
              </div>
              <div>
                <small>Status</small>
                <Badge>Completed</Badge>
              </div>
            </div>
            <div className="detail-grid">
              <div>
                <small>Outstanding before</small>
                <strong>
                  {r.outstandingBefore === undefined
                    ? "—"
                    : formatCurrency(r.outstandingBefore)}
                </strong>
              </div>
              <div>
                <small>Outstanding after</small>
                <strong>
                  {r.outstandingAfter === undefined
                    ? "—"
                    : formatCurrency(r.outstandingAfter)}
                </strong>
              </div>
            </div>
            <div>
              <small>Remarks</small>
              <p>{r.remarks || "—"}</p>
            </div>
            <div className="total-box">
              <span>Amount collected</span>
              <strong>{formatCurrency(r.amount)}</strong>
            </div>
          </>
        ) : (
          <EmptyState message="Receipt not found" />
        )}
      </section>
    </>
  );
}
