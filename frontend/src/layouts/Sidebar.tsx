import { Boxes, LogOut, X } from "lucide-react";
import { NavLink } from "react-router-dom";
import { navigation } from "../constants/navigation";
import { useAuth } from "../hooks/useAuth";
export default function Sidebar({
  open,
  close,
}: {
  open: boolean;
  close: () => void;
}) {
  const { logout, user } = useAuth();
  return (
    <>
      {open && (
        <button
          className="sidebar-overlay"
          onClick={close}
          aria-label="Close navigation"
        />
      )}
      <aside className={"sidebar " + (open ? "sidebar-open" : "")}>
        <div className="brand">
          <span className="brand-icon">
            <Boxes size={25} />
          </span>
          <div>
            <strong>Distribution ERP</strong>
            <small>Operations workspace</small>
          </div>
          <button
            className="mobile-close icon-button"
            onClick={close}
            aria-label="Close sidebar"
          >
            <X size={20} />
          </button>
        </div>
        <nav>
          {navigation.map((group) => (
            <div key={group.title} className="nav-group">
              <div className="nav-label">{group.title}</div>
              {group.items.map((item) => (
                <NavLink
                  key={item.path}
                  end={item.path === "/"}
                  to={item.path}
                  onClick={close}
                  className={({ isActive }) =>
                    "nav-item " + (isActive ? "active" : "")
                  }
                >
                  <item.icon size={18} />
                  <span>{item.name}</span>
                </NavLink>
              ))}
            </div>
          ))}
        </nav>
        <div className="sidebar-footer">
          <span className="avatar">
            {user?.name.charAt(0).toUpperCase() || "A"}
          </span>

          <div>
            <strong>{user?.name}</strong>
            <small>Administrator</small>
          </div>

          <button
            className="icon-button"
            onClick={() => void logout()}
            title="Sign out"
            aria-label="Sign out"
          >
            <LogOut size={19} />
          </button>
        </div>
      </aside>
    </>
  );
}
