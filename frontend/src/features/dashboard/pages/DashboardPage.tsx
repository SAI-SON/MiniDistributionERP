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
import WeeklySalesChart from "../components/WeeklySalesChart";
import RecentTransactions from "../components/RecentTransactions";
import { getDashboardData } from "../dashboard.data";
import { formatCurrency } from "../../../utils/formatCurrency";
export default function DashboardPage() {
  const { store } = useERP();
  const d = getDashboardData(store);
  return (
    <>
      <PageHeader
        title="Dashboard"
        subtitle="Monitor sales, purchases and inventory from one place."
        action={
          <Link className="btn btn-primary" to="/sales/new">
            <Plus size={18} /> New sale
          </Link>
        }
      />
      <div className="stats-grid">
        <StatCard
          title="Today's sales"
          value={formatCurrency(d.sales)}
          icon={TrendingUp}
          color="teal"
          description="Completed sales today"
        />
        <StatCard
          title="Today's purchases"
          value={formatCurrency(d.purchases)}
          icon={ShoppingCart}
          color="blue"
          description="Completed purchases today"
        />
        <StatCard
          title="Customer outstanding"
          value={formatCurrency(d.outstanding)}
          icon={Wallet}
          color="orange"
          description="Total pending payments"
        />
        <StatCard
          title="Active products"
          value={d.products}
          icon={Package}
          color="purple"
          description="Products in your catalogue"
        />
      </div>
      <div className="dashboard-grid">
        <WeeklySalesChart days={d.days} />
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
      </div>
      <RecentTransactions items={d.recent} />
    </>
  );
}
