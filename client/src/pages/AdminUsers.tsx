import { useEffect, useState } from "react";
import type { UserAdminDto } from "../types";
import userService from "../services/userService";
import type { CreateUserPayload } from "../services/userService";
import {
  Trash2,
  ToggleLeft,
  ToggleRight,
  Shield,
  Search,
  Users,
  UserPlus,
  X,
  Mail,
  Phone,
  User,
  Lock,
} from "lucide-react";
import "./AdminUsers.css";

const ALL_ROLES = ["Teacher", "Student", "Guardian"];

const ROLE_LABELS: Record<string, string> = {
  Admin: "مدير",
  Teacher: "معلم 👨‍🏫",
  Student: "طالب 🎓",
  Guardian: "ولي أمر 👨‍👦",
};

const EMPTY_FORM: CreateUserPayload = {
  firstName: "",
  lastName: "",
  email: "",
  phoneNumber: "",
  password: "",
  role: "Student",
};

const AdminUsers = () => {
  const [users, setUsers] = useState<UserAdminDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");
  const [filterRole, setFilterRole] = useState("");

  // ── Create-user modal state ──────────────────────────────────────────────
  const [showModal, setShowModal] = useState(false);
  const [form, setForm] = useState<CreateUserPayload>(EMPTY_FORM);
  const [creating, setCreating] = useState(false);
  const [createError, setCreateError] = useState("");
  const [createSuccess, setCreateSuccess] = useState("");
  const [showPass, setShowPass] = useState(false);
  const fetchUsers = async () => {
    setLoading(true);
    try {
      const data = await userService.getAll();
      setUsers(data);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      console.error(message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchUsers();
  }, []);

  const handleToggleStatus = async (id: string) => {
    try {
      const newStatus = await userService.toggleStatus(id);
      setUsers((prev) =>
        prev.map((u) => (u.id === id ? { ...u, isActive: newStatus } : u)),
      );
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل تغيير الحالة");
    }
  };

  const handleDelete = async (id: string, name: string) => {
    if (!window.confirm(`هل أنت متأكد من حذف المستخدم "${name}"؟`)) return;
    try {
      await userService.delete(id);
      setUsers((prev) => prev.filter((u) => u.id !== id));
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل الحذف");
    }
  };

  // ── Create-user handlers ─────────────────────────────────────────────────
  const openModal = () => {
    setForm(EMPTY_FORM);
    setCreateError("");
    setCreateSuccess("");
    setShowModal(true);
  };

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setCreateError("");
    setCreateSuccess("");
    if (!form.firstName.trim() || !form.lastName.trim() || !form.email.trim()) {
      setCreateError("الاسم والبريد الإلكتروني مطلوبان.");
      return;
    }
    if (form.password && form.password.length < 8) {
      setCreateError("كلمة المرور يجب أن تكون 8 أحرف على الأقل.");
      return;
    }
    setCreating(true);
    try {
      const newUser = await userService.createUser(form);
      setUsers((prev) => [newUser, ...prev]);
      setCreateSuccess(
        "✅ تم إنشاء الحساب بنجاح وإرسال بيانات الدخول عبر البريد الإلكتروني.",
      );
      setForm(EMPTY_FORM);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      setCreateError(message || "فشل إنشاء الحساب.");
    } finally {
      setCreating(false);
    }
  };

  // ── Filter ────────────────────────────────────────────────────────────────
  const filtered = users.filter((u) => {
    // إخفاء المستخدمين بدور Admin من القائمة
    if (u.roles.includes("Admin")) return false;
    const matchSearch = `${u.firstName} ${u.lastName} ${u.email}`
      .toLowerCase()
      .includes(search.toLowerCase());
    const matchRole = filterRole ? u.roles.includes(filterRole) : true;
    return matchSearch && matchRole;
  });

  const nonAdminUsers = users.filter((u) => !u.roles.includes("Admin"));
  const stats = {
    total: nonAdminUsers.length,
    active: nonAdminUsers.filter((u) => u.isActive).length,
    unverified: nonAdminUsers.filter((u) => !u.isEmailVerified).length,
  };

  if (loading)
    return (
      <div className="loading-container">
        <div className="spinner" />
        <p>جاري تحميل المستخدمين...</p>
      </div>
    );

  return (
    <div className="admin-users-page" style={{ direction: "rtl" }}>
      <div className="page-header">
        <div>
          <h1>إدارة المستخدمين 👥</h1>
          <p>الأدمن يضيف الحسابات ويرسل بيانات الدخول للمستخدمين مباشرةً.</p>
        </div>
        <button
          className="btn-primary"
          onClick={openModal}
          id="open-create-user-modal"
        >
          <UserPlus size={17} /> إضافة مستخدم جديد
        </button>
      </div>

      <div className="users-stats">
        <div className="stat-chip-lg">
          <Users size={16} /> {stats.total} مستخدم إجمالي
        </div>
        <div className="stat-chip-lg active">
          <Shield size={16} /> {stats.active} نشط
        </div>
        <div className="stat-chip-lg warn">{stats.unverified} غير موثق</div>
      </div>

      <div className="users-filter glass-card">
        <div className="search-bar">
          <Search size={15} className="search-icon" />
          <input
            type="text"
            placeholder="بحث بالاسم أو البريد الإلكتروني..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
        <div className="filter-group">
          <label>الدور</label>
          <select
            value={filterRole}
            onChange={(e) => setFilterRole(e.target.value)}
          >
            <option value="">-- كل الأدوار --</option>
            {ALL_ROLES.map((r) => (
              <option key={r} value={r}>
                {r}
              </option>
            ))}
          </select>
        </div>
      </div>

      <div className="users-table-wrapper">
        <table className="data-table">
          <thead>
            <tr>
              <th>المستخدم</th>
              <th>البريد الإلكتروني</th>
              <th>الأدوار</th>
              <th>التحقق</th>
              <th>الحالة</th>
              <th>إجراءات</th>
            </tr>
          </thead>
          <tbody>
            {filtered.length === 0 ? (
              <tr>
                <td colSpan={6} className="empty-cell">
                  لا يوجد مستخدمون مطابقون.
                </td>
              </tr>
            ) : (
              filtered.map((u) => (
                <tr key={u.id}>
                  <td>
                    <div className="user-name-cell">
                      <div className="avatar">{u.firstName.charAt(0)}</div>
                      <div>
                        <span className="user-full-name">
                          {u.firstName} {u.lastName}
                        </span>
                        {u.phoneNumber && (
                          <small className="user-phone">{u.phoneNumber}</small>
                        )}
                      </div>
                    </div>
                  </td>
                  <td className="email-cell">{u.email}</td>
                  <td>
                    <div className="roles-list">
                      {u.roles.map((r) => (
                        <span
                          key={r}
                          className={`role-tag role-${r.toLowerCase()}`}
                        >
                          {r}
                        </span>
                      ))}
                    </div>
                  </td>
                  <td>
                    <span
                      className={`verify-pill ${u.isEmailVerified ? "verified" : "unverified"}`}
                    >
                      {u.isEmailVerified ? "✓ موثق" : "✗ غير موثق"}
                    </span>
                  </td>
                  <td>
                    <button
                      className={`toggle-btn ${u.isActive ? "active" : "inactive"}`}
                      onClick={() => handleToggleStatus(u.id)}
                      title={u.isActive ? "إلغاء التنشيط" : "تنشيط"}
                    >
                      {u.isActive ? (
                        <ToggleRight size={22} />
                      ) : (
                        <ToggleLeft size={22} />
                      )}
                      <span>{u.isActive ? "نشط" : "موقوف"}</span>
                    </button>
                  </td>
                  <td>
                    <button
                      className="action-btn delete"
                      onClick={() =>
                        handleDelete(u.id, `${u.firstName} ${u.lastName}`)
                      }
                      title="حذف المستخدم"
                    >
                      <Trash2 size={15} />
                    </button>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* ── Create User Modal ─────────────────────────────────────────────── */}
      {showModal && (
        <div className="modal-overlay" onClick={() => setShowModal(false)}>
          <div className="modal-card" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>
                <UserPlus size={20} /> إضافة مستخدم جديد
              </h2>
              <button
                className="modal-close"
                onClick={() => setShowModal(false)}
              >
                <X size={20} />
              </button>
            </div>

            {createError && (
              <div className="alert alert-danger">{createError}</div>
            )}
            {createSuccess && (
              <div className="alert alert-success">{createSuccess}</div>
            )}

            <form onSubmit={handleCreate} className="create-user-form">
              {/* Name row */}
              <div className="form-row-2">
                <div className="form-group">
                  <label className="form-label">الاسم الأول *</label>
                  <div className="input-wrapper">
                    <span className="input-icon">
                      <User size={15} />
                    </span>
                    <input
                      className="input-with-icon"
                      placeholder="محمد"
                      value={form.firstName}
                      onChange={(e) =>
                        setForm((p) => ({ ...p, firstName: e.target.value }))
                      }
                      required
                    />
                  </div>
                </div>
                <div className="form-group">
                  <label className="form-label">الاسم الأخير *</label>
                  <div className="input-wrapper">
                    <span className="input-icon">
                      <User size={15} />
                    </span>
                    <input
                      className="input-with-icon"
                      placeholder="أحمد"
                      value={form.lastName}
                      onChange={(e) =>
                        setForm((p) => ({ ...p, lastName: e.target.value }))
                      }
                      required
                    />
                  </div>
                </div>
              </div>

              {/* Email */}
              <div className="form-group">
                <label className="form-label">البريد الإلكتروني *</label>
                <div className="input-wrapper">
                  <span className="input-icon">
                    <Mail size={15} />
                  </span>
                  <input
                    type="email"
                    className="input-with-icon"
                    placeholder="example@email.com"
                    value={form.email}
                    onChange={(e) =>
                      setForm((p) => ({ ...p, email: e.target.value }))
                    }
                    required
                  />
                </div>
              </div>

              {/* Phone */}
              <div className="form-group">
                <label className="form-label">رقم الهاتف (اختياري)</label>
                <div className="input-wrapper">
                  <span className="input-icon">
                    <Phone size={15} />
                  </span>
                  <input
                    className="input-with-icon"
                    placeholder="0123456789"
                    value={form.phoneNumber}
                    onChange={(e) =>
                      setForm((p) => ({ ...p, phoneNumber: e.target.value }))
                    }
                  />
                </div>
              </div>

              {/* Password */}
              <div className="form-group">
                <label className="form-label">
                  كلمة المرور
                  <span
                    style={{
                      color: "var(--text-muted)",
                      fontWeight: 400,
                      fontSize: 12,
                      marginRight: 6,
                    }}
                  >
                    (اتركها فارغة لتوليد كلمة مرور تلقائية)
                  </span>
                </label>
                <div className="input-wrapper">
                  <span className="input-icon">
                    <Lock size={15} />
                  </span>
                  <input
                    type={showPass ? "text" : "password"}
                    className="input-with-icon"
                    placeholder="••••••••"
                    value={form.password}
                    onChange={(e) =>
                      setForm((p) => ({ ...p, password: e.target.value }))
                    }
                  />
                  <button
                    type="button"
                    className="input-action"
                    onClick={() => setShowPass((s) => !s)}
                  >
                    {showPass ? "🙈" : "👁️"}
                  </button>
                </div>
              </div>

              {/* Role */}
              <div className="form-group">
                <label className="form-label">نوع الحساب *</label>
                <div className="role-grid-modal">
                  {(["Teacher", "Student", "Guardian"] as const).map((r) => (
                    <div
                      key={r}
                      className={`role-card-modal ${form.role === r ? "selected" : ""}`}
                      onClick={() => setForm((p) => ({ ...p, role: r }))}
                    >
                      {ROLE_LABELS[r]}
                    </div>
                  ))}
                </div>
              </div>

              <div className="modal-actions">
                <button
                  type="button"
                  className="btn-secondary"
                  onClick={() => setShowModal(false)}
                >
                  إلغاء
                </button>
                <button
                  type="submit"
                  className="btn-primary"
                  disabled={creating}
                  id="submit-create-user"
                >
                  {creating ? (
                    "جارٍ الإنشاء..."
                  ) : (
                    <>
                      <UserPlus size={15} /> إنشاء الحساب وإرسال البيانات
                    </>
                  )}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default AdminUsers;
