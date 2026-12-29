import { useState } from "react";
import {
  TrendingUp,
  ShoppingCart,
  Wallet,
  Package,
  ArrowRight,
  Plus,
} from "lucide-react";
import { Link } from "react-router-dom";
import { useERP } from "../../../hooks/useERP";
import StatCard from "../../../components/common/StatCard";
import PageHeader from "../../../components/common/PageHeader";
import DashboardCharts from "../components/DashboardCharts";
import RecentTransactions from "../components/RecentTransactions";
import {
  getDashboardData,
  type DashboardPeriod,
} from "../dashboard.data";
import { formatCurrency } from "../../../utils/formatCurrency";
import "../dashboard.css";

const PERIODS: { label: string; value: DashboardPeriod }[] = [
  { label: "Today", value: "today" },
  { label: "Last 7 Days", value: "7d" },
  { label: "This Month", value: "month" },
  { label: "All Time", value: "all" },
];

export default function DashboardPage() {
  const { store } = useERP();
  const [period, setPeriod] = useState<DashboardPeriod>("7d");
  const d = getDashboardData(store, period);

  return (
    <>
      <PageHeader
        title="Dashboard"
        subtitle="Analyze sales, purchases, collections, and inventory from one place."
        action={
          <Link className="btn btn-primary" to="/sales/new">
            <Plus size={18} /> New sale
          </Link>
        }
      />

      <div className="analytics-toolbar">
        <div className="analytics-presets">
          {PERIODS.map((p) => (
            <button
              key={p.value}
              type="button"
              className={period === p.value ? "active" : ""}
              onClick={() => setPeriod(p.value)}
            >
              {p.label}
            </button>
          ))}
        </div>
        <span className="analytics-range-label">
          Period: {d.fromDate} to {d.toDate}
        </span>
      </div>

      <div className="stats-grid">
        <StatCard
          title="Period sales"
          value={formatCurrency(d.metrics.totalSales)}
          icon={TrendingUp}
          color="teal"
          description="Completed sales in period"
        />
        <StatCard
          title="Period purchases"
          value={formatCurrency(d.metrics.totalPurchases)}
          icon={ShoppingCart}
          color="blue"
          description="Completed purchases in period"
        />
        <StatCard
          title="Customer outstanding"
          value={formatCurrency(d.metrics.outstanding)}
          icon={Wallet}
          color="orange"
          description="Total pending payments"
        />
        <StatCard
          title="Active products"
          value={d.metrics.activeProducts}
          icon={Package}
          color="purple"
          description={`${d.metrics.outOfStock} out of stock`}
        />
      </div>

      <DashboardCharts data={d} />

      <div className="dashboard-grid">
        <section className="panel">
          <div className="section-heading">
            <div>
              <h2>Quick actions</h2>
              <p>Record daily operations</p>
            </div>
          </div>
          <div className="quick-actions">
            <Link to="/purchases/new">
              <span className="stat-icon blue">
                <ShoppingCart size={20} />
              </span>
              <div>
                <strong>New purchase</strong>
                <small>Receive stock</small>
              </div>
              <ArrowRight size={17} />
            </Link>
            <Link to="/sales/new">
              <span className="stat-icon teal">
                <TrendingUp size={20} />
              </span>
              <div>
                <strong>New sale</strong>
                <small>Create an invoice</small>
              </div>
              <ArrowRight size={17} />
            </Link>
            <Link to="/collections/new">
              <span className="stat-icon orange">
                <Wallet size={20} />
              </span>
              <div>
                <strong>New collection</strong>
                <small>Record a payment</small>
              </div>
              <ArrowRight size={17} />
            </Link>
          </div>
        </section>

        <RecentTransactions items={d.recent} />
      </div>
    </>
  );
}
