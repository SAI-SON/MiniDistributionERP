import { Outlet } from "react-router-dom";
import { Boxes, ShoppingCart, Warehouse, Wallet } from "lucide-react";
export default function AuthLayout() {
  return (
    <div className="auth-layout">
      <section className="auth-aside">
        <div className="brand">
          <span className="brand-icon">
            <Boxes size={27} />
          </span>
          <strong>Distribution ERP</strong>
        </div>
        <div>
          <h1>
            Manage distribution.
            <br />
            Stay in control.
          </h1>
          <p>One workspace for purchases, stock, sales and collections.</p>
          <div className="auth-features">
            <div>
              <ShoppingCart />
              Purchase management
            </div>
            <div>
              <Warehouse />
              Inventory tracking
            </div>
            <div>
              <Wallet />
              Customer balances
            </div>
          </div>
        </div>
      </section>
      <section className="auth-main">
        <Outlet />
      </section>
    </div>
  );
}
