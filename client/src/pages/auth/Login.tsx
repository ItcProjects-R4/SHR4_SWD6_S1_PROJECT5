import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { Mail, Lock, Eye, EyeOff, LogIn } from "lucide-react";
import authService from "../../services/authService";
import useAuthStore from "../../store/authStore";
import type { CurrentUser, UserRole } from "../../types";
import AuthSidePanel from "./AuthSidePanel";
import "./auth.css";

const Login = () => {
  const navigate = useNavigate();
  const { setAuth } = useAuthStore();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPass, setShowPass] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    setLoading(true);
    try {
      const res = await authService.login({ email, password });
      const user: CurrentUser = {
        userId: res.userId,
        firstName: res.firstName,
        lastName: res.lastName,
        email: res.email,
        roles: res.roles as UserRole[],
      };
      setAuth(user); // Token is now in httpOnly cookie, no need to pass it
      navigate("/dashboard");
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
            <h2>تسجيل الدخول</h2>
            <p>أدخل بياناتك للوصول إلى حسابك</p>
          </div>

          {error && (
            <div className="alert alert-danger">
              <Lock size={15} />
              {error}
            </div>
          )}

          <form onSubmit={handleSubmit}>
            {/* Email */}
            <div className="form-group">
              <label className="form-label">البريد الإلكتروني</label>
              <div className="input-wrapper">
                <span className="input-icon">
                  <Mail size={16} />
                </span>
                <input
                  type="email"
                  className="input-with-icon"
                  placeholder="example@email.com"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  required
                  autoComplete="email"
                />
              </div>
            </div>

            {/* Password */}
            <div className="form-group">
              <label className="form-label">كلمة المرور</label>
              <div className="input-wrapper">
                <span className="input-icon">
                  <Lock size={16} />
                </span>
                <input
                  type={showPass ? "text" : "password"}
                  className="input-with-icon"
                  placeholder="••••••••"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                  autoComplete="current-password"
                />
                <button
                  type="button"
                  className="input-action"
                  onClick={() => setShowPass(!showPass)}
                  aria-label="إظهار/إخفاء كلمة المرور"
                >
                  {showPass ? <EyeOff size={16} /> : <Eye size={16} />}
                </button>
              </div>
              <div style={{ textAlign: "left", marginTop: 6 }}>
                <Link
                  to="/forgot-password"
                  style={{ fontSize: 13, color: "var(--primary-light)" }}
                >
                  نسيت كلمة المرور؟
                </Link>
              </div>
            </div>

            <button type="submit" className="btn-auth" disabled={loading}>
              {loading ? (
                <span>جارٍ تسجيل الدخول...</span>
              ) : (
                <>
                  <LogIn size={17} />
                  تسجيل الدخول
                </>
              )}
            </button>
          </form>

          <div
            className="auth-footer"
            style={{
              color: "var(--text-muted)",
              fontSize: 13,
              textAlign: "center",
              marginTop: 12,
            }}
          >
            للحصول على حساب، تواصل مع مدير المنظومة.
          </div>
        </div>
      </div>
    </div>
  );
};

export default Login;
