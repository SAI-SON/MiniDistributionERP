import { useState } from "react";
import { Outlet } from "react-router-dom";
import Header from "./Header";
import Sidebar from "./Sidebar";
export default function AdminLayout() {
  const [open, setOpen] = useState(false);
  return (
    <div className="admin-layout">
      <Sidebar open={open} close={() => setOpen(false)} />
      <div className="main-content">
        <Header open={() => setOpen(true)} />
        <main className="page-content">
          <Outlet />
        </main>
        <footer>Mini Distribution Management System · Frontend demo</footer>
      </div>
    </div>
  );
}
