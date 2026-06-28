import { Link, useNavigate } from "react-router-dom";
import { LogOut, Bell, ChevronDown, BookOpen } from "lucide-react";
import useAuthStore from "../store/authStore";
import "./DashboardLayout.css";
import { useState } from "react";
import { Outlet } from "react-router-dom";
import type { UserRole } from "../types";

const navLinks: { label: string; path: string; roles: string[] }[] = [
  {
    label: "لوحة التحكم",
    path: "/dashboard",
    roles: ["Admin", "Teacher", "Student", "Guardian"],
  },
  { label: "الحلقات", path: "/halaqas", roles: ["Admin", "Teacher"] },
  { label: "الطلاب", path: "/students", roles: ["Admin", "Teacher"] },
  { label: "الحضور", path: "/attendance", roles: ["Admin", "Teacher"] },
  { label: "التسميع", path: "/recitation", roles: ["Admin", "Teacher"] },
  {
    label: "الإنجازات",
    path: "/achievements",
    roles: ["Admin", "Teacher", "Student"],
  },
  {
    label: "الإشعارات",
    path: "/notifications",
    roles: ["Admin", "Teacher", "Student", "Guardian"],
  },
  { label: "إدارة المستخدمين", path: "/admin/users", roles: ["Admin"] },
];

const DashboardLayout = () => {
  const { user, logout, hasRole } = useAuthStore();
  const navigate = useNavigate();
  const [menuOpen, setMenuOpen] = useState(false);
  const [sidebarOpen, setSidebarOpen] = useState(true);

  const handleLogout = () => {
    logout();
    navigate("/login");
  };

  const visibleLinks = navLinks.filter((link) =>
    link.roles.some((role) => hasRole(role as UserRole)),
  );

  return (
    <div
      className={`layout ${sidebarOpen ? "sidebar-open" : "sidebar-closed"}`}
    >
      {/* Sidebar */}
      <aside className="sidebar">
        <div className="sidebar-logo">
          <BookOpen size={24} />
          <span>{sidebarOpen && "حلقات"}</span>
        </div>
        <nav className="sidebar-nav">
          {visibleLinks.map((link) => (
            <Link key={link.path} to={link.path} className="sidebar-link">
              {link.label}
            </Link>
          ))}
        </nav>
        <button
          className="sidebar-toggle"
          onClick={() => setSidebarOpen(!sidebarOpen)}
        >
          {sidebarOpen ? "◀" : "▶"}
        </button>
      </aside>

      {/* Main area */}
      <div className="layout-main">
        {/* Topbar */}
        <header className="topbar">
          <div className="topbar-left">
            <h2 className="topbar-title">نظام إدارة الحلقات القرآنية</h2>
          </div>
          <div className="topbar-right">
            <Link
              to="/notifications"
              className="topbar-icon"
              aria-label="الإشعارات"
            >
              <Bell size={20} />
            </Link>
            <div className="user-menu" onClick={() => setMenuOpen(!menuOpen)}>
              <div className="user-avatar">
                {user?.firstName?.charAt(0)}
                {user?.lastName?.charAt(0)}
              </div>
              <span className="user-name">
                {user?.firstName} {user?.lastName}
              </span>
              <ChevronDown size={16} />
              {menuOpen && (
                <div className="user-dropdown">
                  <div className="dropdown-info">
                    <strong>
                      {user?.firstName} {user?.lastName}
                    </strong>
                    <small>{user?.email}</small>
                    <small className="role-badge">{user?.roles[0]}</small>
                  </div>
                  <button onClick={handleLogout} className="dropdown-logout">
                    <LogOut size={15} />
                    تسجيل الخروج
                  </button>
                </div>
              )}
            </div>
          </div>
        </header>

        {/* Page Content */}
        <main className="page-content">
          <Outlet />
        </main>
      </div>
    </div>
  );
};

export default DashboardLayout;
