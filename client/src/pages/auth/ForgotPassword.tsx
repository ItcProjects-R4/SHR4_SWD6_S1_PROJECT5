import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { Mail, ArrowLeft, Send } from "lucide-react";
import authService from "../../services/authService";
import useAuthStore from "../../store/authStore";
import AuthSidePanel from "./AuthSidePanel";
import "./auth.css";

const ForgotPassword = () => {
  const navigate = useNavigate();
  const { setPendingEmail } = useAuthStore();

  const [email, setEmail] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [sent, setSent] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    setLoading(true);
    try {
      await authService.forgotPassword({ email });
      setPendingEmail(email);
      setSent(true);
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
          {sent ? (
            <div style={{ textAlign: "center" }}>
              <div
                style={{
                  width: 64,
                  height: 64,
                  borderRadius: "50%",
                  background: "rgba(var(--secondary-rgb),0.12)",
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "center",
                  margin: "0 auto 20px",
                  color: "var(--secondary)",
                }}
              >
                <Send size={28} />
              </div>
              <h2 style={{ marginBottom: 8 }}>تم إرسال الكود!</h2>
              <p style={{ color: "var(--text-muted)", marginBottom: 28 }}>
                تم إرسال كود إعادة تعيين كلمة المرور إلى
                <br />
                <strong style={{ color: "var(--text-main)" }}>{email}</strong>
              </p>
              <button
                className="btn-auth"
                onClick={() => navigate("/reset-password")}
              >
                إدخال الكود وتعيين كلمة مرور جديدة
              </button>
            </div>
          ) : (
            <>
              <div className="auth-form-header">
                <h2>نسيت كلمة المرور؟</h2>
                <p>أدخل بريدك الإلكتروني وسنرسل لك كود لإعادة التعيين</p>
              </div>

              {error && <div className="alert alert-danger">{error}</div>}

              <form onSubmit={handleSubmit}>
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
                      autoFocus
                    />
                  </div>
                </div>

                <button type="submit" className="btn-auth" disabled={loading}>
                  {loading ? (
                    "جارٍ الإرسال..."
                  ) : (
                    <>
                      <Send size={17} /> إرسال كود الاستعادة
                    </>
                  )}
                </button>
              </form>

              <div className="auth-footer">
                <Link
                  to="/login"
                  style={{
                    display: "inline-flex",
                    alignItems: "center",
                    gap: 6,
                  }}
                >
                  <ArrowLeft size={15} /> العودة لتسجيل الدخول
                </Link>
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
};

export default ForgotPassword;
