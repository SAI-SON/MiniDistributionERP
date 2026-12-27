import {
  LayoutDashboard,
  FolderOpen,
  Package,
  Users,
  Truck,
  ShoppingCart,
  Receipt,
  Warehouse,
  ArrowLeftRight,
  Wallet,
  ClipboardList,
  BarChart3,
} from "lucide-react";
export const navigation = [
  {
    title: "Overview",
    items: [{ name: "Dashboard", path: "/", icon: LayoutDashboard }],
  },
  {
    title: "Master management",
    items: [
      { name: "Categories", path: "/categories", icon: FolderOpen },
      { name: "Products", path: "/products", icon: Package },
      { name: "Customers", path: "/customers", icon: Users },
      { name: "Suppliers", path: "/suppliers", icon: Truck },
    ],
  },
  {
    title: "Transactions",
    items: [
      { name: "Purchases", path: "/purchases", icon: ShoppingCart },
      { name: "Sales", path: "/sales", icon: Receipt },
      { name: "Collections", path: "/collections", icon: Wallet },
    ],
  },
  {
    title: "Inventory",
    items: [
      { name: "Current Stock", path: "/inventory", icon: Warehouse },
      {
        name: "Stock Movements",
        path: "/stock-movements",
        icon: ArrowLeftRight,
      },
    ],
  },
  {
    title: "Reports",
    items: [
      {
        name: "Purchase Register",
        path: "/reports/purchases",
        icon: ClipboardList,
      },
      { name: "Sales Register", path: "/reports/sales", icon: BarChart3 },
      { name: "Stock Report", path: "/reports/stock", icon: Package },
      {
        name: "Outstanding Report",
        path: "/reports/outstanding",
        icon: Wallet,
      },
      {
        name: "Collection Register",
        path: "/reports/collections",
        icon: Receipt,
      },
    ],
  },
];
