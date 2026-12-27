import { useState } from "react";
import { useERP } from "../../../hooks/useERP";
import ReportFilters, { emptyFilters } from "../components/ReportFilters";
import PageHeader from "../../../components/common/PageHeader";
import DataTable from "../../../components/common/DataTable";
import { formatCurrency } from "../../../utils/formatCurrency";
import { sumMoney } from "../../../utils/calculations";
export default function OutstandingReportPage() {
  const { store } = useERP();
  const [f, setF] = useState(emptyFilters);
  const rows = store.customers.filter((c) => !f.party || c.id === f.party);
  return (
    <>
      <PageHeader
        title="Customer outstanding"
        subtitle="Review credit sales, collections and remaining dues."
      />
      <section className="panel form-stack">
        <ReportFilters
          filters={f}
          onChange={setF}
          parties={store.customers.map((c) => ({ value: c.id, label: c.name }))}
        />
        <DataTable
          headers={[
            "Code",
            "Customer",
            "Credit sales",
            "Collections",
            "Outstanding",
          ]}
          rows={rows.map((c) => [
            c.code,
            c.name,
            formatCurrency(
              sumMoney(
                store.sales
                  .filter(
                    (t) => t.partyId === c.id && t.paymentType === "Credit",
                  )
                  .map((t) => t.total),
              ),
            ),
            formatCurrency(
              sumMoney(
                store.collections
                  .filter((t) => t.customerId === c.id)
                  .map((t) => t.amount),
              ),
            ),
            formatCurrency(c.outstanding),
          ])}
        />
        <div className="total-box">
          <span>Total outstanding</span>
          <strong>
            {formatCurrency(sumMoney(rows.map((c) => c.outstanding)))}
          </strong>
        </div>
      </section>
    </>
  );
}
