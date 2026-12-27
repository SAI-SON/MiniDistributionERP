import { Routes, Route, Navigate } from "react-router-dom";
import AdminLayout from "../layouts/AdminLayout";
import AuthLayout from "../layouts/AuthLayout";
import ProtectedRoute from "./ProtectedRoute";
import LoginPage from "../features/auth/pages/LoginPage";
import DashboardPage from "../features/dashboard/pages/DashboardPage";
import CategoriesPage from "../features/categories/pages/CategoriesPage";
import ProductsPage from "../features/products/pages/ProductsPage";
import CustomersPage from "../features/customers/pages/CustomersPage";
import SuppliersPage from "../features/suppliers/pages/SuppliersPage";
import PurchasesPage from "../features/purchases/pages/PurchasesPage";
import CreatePurchasePage from "../features/purchases/pages/CreatePurchasePage";
import PurchaseDetailsPage from "../features/purchases/pages/PurchaseDetailsPage";
import SalesPage from "../features/sales/pages/SalesPage";
import CreateSalePage from "../features/sales/pages/CreateSalePage";
import SaleDetailsPage from "../features/sales/pages/SaleDetailsPage";
import CurrentStockPage from "../features/inventory/pages/CurrentStockPage";
import StockMovementsPage from "../features/inventory/pages/StockMovementsPage";
import CollectionsPage from "../features/collections/pages/CollectionsPage";
import CreateCollectionPage from "../features/collections/pages/CreateCollectionPage";
import CollectionDetailsPage from "../features/collections/pages/CollectionDetailsPage";
import PurchaseRegisterPage from "../features/reports/pages/PurchaseRegisterPage";
import SalesRegisterPage from "../features/reports/pages/SalesRegisterPage";
import StockReportPage from "../features/reports/pages/StockReportPage";
import OutstandingReportPage from "../features/reports/pages/OutstandingReportPage";
import CollectionRegisterPage from "../features/reports/pages/CollectionRegisterPage";
export default function AppRoutes() {
  return (
    <Routes>
      <Route element={<AuthLayout />}>
        <Route path="/login" element={<LoginPage />} />
      </Route>
      <Route element={<ProtectedRoute />}>
        <Route element={<AdminLayout />}>
          <Route index element={<DashboardPage />} />
          <Route path="/categories" element={<CategoriesPage />} />
          <Route path="/products" element={<ProductsPage />} />
          <Route path="/customers" element={<CustomersPage />} />
          <Route path="/suppliers" element={<SuppliersPage />} />
          <Route path="/purchases" element={<PurchasesPage />} />
          <Route path="/purchases/new" element={<CreatePurchasePage />} />
          <Route path="/purchases/:id" element={<PurchaseDetailsPage />} />
          <Route path="/sales" element={<SalesPage />} />
          <Route path="/sales/new" element={<CreateSalePage />} />
          <Route path="/sales/:id" element={<SaleDetailsPage />} />
          <Route path="/inventory" element={<CurrentStockPage />} />
          <Route path="/stock-movements" element={<StockMovementsPage />} />
          <Route path="/collections" element={<CollectionsPage />} />
          <Route path="/collections/new" element={<CreateCollectionPage />} />
          <Route path="/collections/:id" element={<CollectionDetailsPage />} />
          <Route path="/reports/purchases" element={<PurchaseRegisterPage />} />
          <Route path="/reports/sales" element={<SalesRegisterPage />} />
          <Route path="/reports/stock" element={<StockReportPage />} />
          <Route
            path="/reports/outstanding"
            element={<OutstandingReportPage />}
          />
          <Route
            path="/reports/collections"
            element={<CollectionRegisterPage />}
          />
        </Route>
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
