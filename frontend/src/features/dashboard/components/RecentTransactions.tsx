import { Link } from "react-router-dom";
import { ArrowUpRight } from "lucide-react";
import DataTable from "../../../components/common/DataTable";
import Badge from "../../../components/ui/Badge";
import { formatCurrency } from "../../../utils/formatCurrency";
import { formatDate } from "../../../utils/formatDate";
type Item = {
  id: string;
  number: string;
  type: string;
  date: string;
  party: string;
  amount: number;
  path: string;
};
export default function RecentTransactions({ items }: { items: Item[] }) {
  return (
    <section className="panel">
      <div className="section-heading">
        <div>
          <h2>Recent transactions</h2>
          <p>Latest recorded business activity</p>
        </div>
      </div>
      <DataTable
        headers={["Reference", "Date", "Type", "Party", "Amount", "Status"]}
        rows={items.map((t) => [
          <Link className="text-link" to={t.path}>
            {t.number}
            <ArrowUpRight size={14} />
          </Link>,
          formatDate(t.date),
          t.type,
          t.party,
          formatCurrency(t.amount),
          <Badge>Completed</Badge>,
        ])}
      />
    </section>
  );
}
