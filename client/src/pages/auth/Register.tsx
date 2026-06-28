import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { Mail, Lock, User, Phone, Eye, EyeOff, UserPlus } from "lucide-react";
import authService from "../../services/authService";
import useAuthStore from "../../store/authStore";
import AuthSidePanel from "./AuthSidePanel";
import "./auth.css";

const roles = [
  { value: "Teacher", label: "معلم", icon: "👨‍🏫" },
  { value: "Student", label: "طالب", icon: "🎓" },
  { value: "Guardian", label: "ولي أمر", icon: "👨‍👦" },
];

const Register = () => {
  const navigate = useNavigate();
  const { setPendingEmail } = useAuthStore();

  const [form, setForm] = useState({
    firstName: "",
    lastName: "",
    email: "",
    password: "",
    phoneNumber: "",
    role: "Student",
  });
  const [showPass, setShowPass] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const update = (field: string, value: string) =>
    setForm((prev) => ({ ...prev, [field]: value }));

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    if (form.password.length < 8) {
      setError("كلمة المرور يجب أن تكون 8 أحرف على الأقل.");
      return;
    }
    setLoading(true);
    try {
      await authService.register(form);
      setPendingEmail(form.email);
      navigate("/verify-email");
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      setError(message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-page">
      <AuthSidePanel />

      <div className="auth-panel-right">
        <div className="auth-form-container">
          <div className="auth-form-header">
            <h2>إنشاء حساب جديد</h2>
            <p>أدخل بياناتك لإنشاء حسابك في المنصة</p>
          </div>

          {error && <div className="alert alert-danger">{error}</div>}

          <form onSubmit={handleSubmit}>
            {/* Name row */}
            <div className="grid grid-2" style={{ marginBottom: 18 }}>
              <div>
                <label className="form-label">الاسم الأول</label>
                <div className="input-wrapper">
                  <span className="input-icon">
                    <User size={15} />
                  </span>
                  <input
                    className="input-with-icon"
                    placeholder="محمد"
                    value={form.firstName}
                    onChange={(e) => update("firstName", e.target.value)}
                    required
                  />
                </div>
              </div>
              <div>
                <label className="form-label">الاسم الأخير</label>
                <div className="input-wrapper">
                  <span className="input-icon">
                    <User size={15} />
                  </span>
                  <input
                    className="input-with-icon"
                    placeholder="أحمد"
                    value={form.lastName}
                    onChange={(e) => update("lastName", e.target.value)}
                    required
                  />
                </div>
              </div>
            </div>

            {/* Email */}
            <div className="form-group">
              <label className="form-label">البريد الإلكتروني</label>
              <div className="input-wrapper">
                <span className="input-icon">
                  <Mail size={15} />
                </span>
                <input
                  type="email"
                  className="input-with-icon"
                  placeholder="example@email.com"
                  value={form.email}
                  onChange={(e) => update("email", e.target.value)}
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
                  onChange={(e) => update("phoneNumber", e.target.value)}
                />
              </div>
            </div>

            {/* Password */}
            <div className="form-group">
              <label className="form-label">كلمة المرور</label>
              <div className="input-wrapper">
                <span className="input-icon">
                  <Lock size={15} />
                </span>
                <input
                  type={showPass ? "text" : "password"}
                  className="input-with-icon"
                  placeholder="••••••••"
                  value={form.password}
                  onChange={(e) => update("password", e.target.value)}
                  required
                />
                <button
                  type="button"
                  className="input-action"
                  onClick={() => setShowPass(!showPass)}
                >
                  {showPass ? <EyeOff size={15} /> : <Eye size={15} />}
                </button>
              </div>
            </div>

            {/* Role selector */}
            <div className="form-group">
              <label className="form-label">نوع الحساب</label>
              <div className="role-grid">
                {roles.map((r) => (
                  <div
                    key={r.value}
                    className={`role-card ${form.role === r.value ? "selected" : ""}`}
                    onClick={() => update("role", r.value)}
                  >
                    <span className="role-icon">{r.icon}</span>
                    <span>{r.label}</span>
                  </div>
                ))}
              </div>
            </div>

            <button type="submit" className="btn-auth" disabled={loading}>
              {loading ? (
                "جارٍ إنشاء الحساب..."
              ) : (
                <>
                  <UserPlus size={17} /> إنشاء الحساب
                </>
              )}
            </button>
          </form>

          <div className="auth-footer">
            لديك حساب بالفعل؟ <Link to="/login">تسجيل الدخول</Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Register;
