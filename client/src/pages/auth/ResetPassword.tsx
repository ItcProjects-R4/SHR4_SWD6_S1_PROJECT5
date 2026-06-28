import { useState, useRef, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { Lock, Eye, EyeOff, KeyRound } from "lucide-react";
import authService from "../../services/authService";
import useAuthStore from "../../store/authStore";
import AuthSidePanel from "./AuthSidePanel";
import "./auth.css";

const OTP_LENGTH = 6;

const ResetPassword = () => {
  const navigate = useNavigate();
  const { pendingEmail, clearPendingEmail } = useAuthStore();

  const [digits, setDigits] = useState<string[]>(Array(OTP_LENGTH).fill(""));
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [showPass, setShowPass] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const inputRefs = useRef<(HTMLInputElement | null)[]>([]);

  useEffect(() => {
    if (!pendingEmail) navigate("/forgot-password");
  }, [pendingEmail, navigate]);

  const handleDigit = (index: number, value: string) => {
    if (!/^\d*$/.test(value)) return;
    const newDigits = [...digits];
    newDigits[index] = value.slice(-1);
    setDigits(newDigits);
    if (value && index < OTP_LENGTH - 1) {
      inputRefs.current[index + 1]?.focus();
    }
  };

  const handleKeyDown = (index: number, e: React.KeyboardEvent) => {
    if (e.key === "Backspace" && !digits[index] && index > 0) {
      inputRefs.current[index - 1]?.focus();
    }
  };

  const handlePaste = (e: React.ClipboardEvent) => {
    const text = e.clipboardData
      .getData("text")
      .replace(/\D/g, "")
      .slice(0, OTP_LENGTH);
    if (text.length === OTP_LENGTH) {
      setDigits(text.split(""));
      inputRefs.current[OTP_LENGTH - 1]?.focus();
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    const otp = digits.join("");
    if (otp.length < OTP_LENGTH) {
      setError("يرجى إدخال الكود المكون من 6 أرقام.");
      return;
    }
    if (newPassword.length < 8) {
      setError("كلمة المرور يجب أن تكون 8 أحرف على الأقل.");
      return;
    }
    if (newPassword !== confirmPassword) {
      setError("كلمتا المرور غير متطابقتين.");
      return;
    }
    setLoading(true);
    try {
      await authService.resetPassword({
        email: pendingEmail!,
        otp,
        newPassword,
      });
      clearPendingEmail();
      navigate("/login", {
        state: {
          message: "تم تعيين كلمة المرور بنجاح! يمكنك تسجيل الدخول الآن.",
        },
      });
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
            <h2>تعيين كلمة مرور جديدة</h2>
            <p>أدخل الكود المُرسل إلى بريدك وكلمة المرور الجديدة</p>
          </div>

          {error && <div className="alert alert-danger">{error}</div>}

          <form onSubmit={handleSubmit}>
            {/* OTP */}
            <div className="form-group">
              <label className="form-label">كود الاستعادة</label>
              <div className="otp-inputs" onPaste={handlePaste}>
                {digits.map((d, i) => (
                  <input
                    key={i}
                    ref={(el) => {
                      inputRefs.current[i] = el;
                    }}
                    className={`otp-input ${d ? "filled" : ""}`}
                    type="text"
                    inputMode="numeric"
                    maxLength={1}
                    value={d}
                    onChange={(e) => handleDigit(i, e.target.value)}
                    onKeyDown={(e) => handleKeyDown(i, e)}
                    autoFocus={i === 0}
                  />
                ))}
              </div>
            </div>

            {/* New password */}
            <div className="form-group">
              <label className="form-label">كلمة المرور الجديدة</label>
              <div className="input-wrapper">
                <span className="input-icon">
                  <Lock size={15} />
                </span>
                <input
                  type={showPass ? "text" : "password"}
                  className="input-with-icon"
                  placeholder="••••••••"
                  value={newPassword}
                  onChange={(e) => setNewPassword(e.target.value)}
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

            {/* Confirm password */}
            <div className="form-group">
              <label className="form-label">تأكيد كلمة المرور</label>
              <div className="input-wrapper">
                <span className="input-icon">
                  <Lock size={15} />
                </span>
                <input
                  type={showPass ? "text" : "password"}
                  className="input-with-icon"
                  placeholder="••••••••"
                  value={confirmPassword}
                  onChange={(e) => setConfirmPassword(e.target.value)}
                  required
                />
              </div>
            </div>

            <button type="submit" className="btn-auth" disabled={loading}>
              {loading ? (
                "جارٍ التحديث..."
              ) : (
                <>
                  <KeyRound size={17} /> تعيين كلمة المرور
                </>
              )}
            </button>
          </form>
        </div>
      </div>
    </div>
  );
};

export default ResetPassword;
