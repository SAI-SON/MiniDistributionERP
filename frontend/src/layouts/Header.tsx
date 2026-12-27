import { CalendarDays, Menu } from "lucide-react";
import { useLocation } from "react-router-dom";
import { navigation } from "../constants/navigation";
export default function Header({ open }: { open: () => void }) {
  const { pathname } = useLocation();
  const item = navigation
    .flatMap((g) => g.items)
    .filter((i) =>
      i.path === "/"
        ? pathname === "/"
        : pathname === i.path || pathname.startsWith(i.path + "/"),
    )
    .sort((a, b) => b.path.length - a.path.length)[0];
  return (
    <header className="header">
      <div className="header-left">
        <button
          className="menu-button icon-button"
          aria-label="Open menu"
          onClick={open}
        >
          <Menu size={24} />
        </button>
        <div>
          <small>Workspace</small>
          <strong>{item?.name || "Distribution ERP"}</strong>
        </div>
      </div>
      <div className="header-right">
        <span className="header-date">
          <CalendarDays size={17} />
          {new Intl.DateTimeFormat("en-IN", { dateStyle: "medium" }).format(
            new Date(),
          )}
        </span>
        <span className="demo-tag">Demo mode</span>
        <span className="avatar">A</span>
      </div>
    </header>
  );
}
