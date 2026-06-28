import { useState, useRef, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { ShieldCheck, RefreshCw } from "lucide-react";
import authService from "../../services/authService";
import useAuthStore from "../../store/authStore";
import type { CurrentUser, UserRole } from "../../types";
import AuthSidePanel from "./AuthSidePanel";
import "./auth.css";

const OTP_LENGTH = 6;
const RESEND_TIMEOUT = 60;

const VerifyEmail = () => {
  const navigate = useNavigate();
  const { pendingEmail, setAuth, clearPendingEmail } = useAuthStore();

  const [digits, setDigits] = useState<string[]>(Array(OTP_LENGTH).fill(""));
  const [loading, setLoading] = useState(false);
  const [resending, setResending] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");
  const [timer, setTimer] = useState(RESEND_TIMEOUT);
  const inputRefs = useRef<(HTMLInputElement | null)[]>([]);

  // Redirect if no pending email
  useEffect(() => {
    if (!pendingEmail) navigate("/register");
  }, [pendingEmail, navigate]);

  // Countdown timer
  useEffect(() => {
    if (timer <= 0) return;
    const id = setInterval(() => setTimer((t) => t - 1), 1000);
    return () => clearInterval(id);
  }, [timer]);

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
    const otp = digits.join("");
    if (otp.length < OTP_LENGTH) {
      setError("يرجى إدخال الكود المكون من 6 أرقام كاملاً.");
      return;
    }
    setError("");
    setLoading(true);
    try {
      const res = await authService.verifyEmail({ email: pendingEmail!, otp });
      const user: CurrentUser = {
        userId: res.userId,
        firstName: res.firstName,
        lastName: res.lastName,
        email: res.email,
        roles: res.roles as UserRole[],
      };
      setAuth(user);
      clearPendingEmail();
      navigate("/dashboard");
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      setError(message);
    } finally {
      setLoading(false);
    }
  };

  const handleResend = async () => {
    if (timer > 0 || !pendingEmail) return;
    setResending(true);
    setError("");
    try {
      await authService.resendOtp(pendingEmail);
      setSuccess("تم إرسال كود جديد إلى بريدك الإلكتروني.");
      setTimer(RESEND_TIMEOUT);
      setDigits(Array(OTP_LENGTH).fill(""));
      inputRefs.current[0]?.focus();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      setError(message);
    } finally {
      setResending(false);
    }
  };

  return (
    <div className="auth-page">
      <AuthSidePanel />

      <div className="auth-panel-right">
        <div className="auth-form-container">
          <div className="auth-form-header" style={{ textAlign: "center" }}>
            <div
              style={{
                width: 64,
                height: 64,
                borderRadius: "50%",
                background: "rgba(var(--secondary-rgb), 0.12)",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                margin: "0 auto 16px",
                color: "var(--secondary)",
              }}
            >
              <ShieldCheck size={30} />
            </div>
            <h2>تأكيد البريد الإلكتروني</h2>
            <p>
              تم إرسال كود مكوّن من 6 أرقام إلى
              <br />
              <strong style={{ color: "var(--text-main)" }}>
                {pendingEmail}
              </strong>
            </p>
          </div>

          {error && <div className="alert alert-danger">{error}</div>}
          {success && <div className="alert alert-success">{success}</div>}

          <form onSubmit={handleSubmit}>
            <div className="form-group">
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

            <button type="submit" className="btn-auth" disabled={loading}>
              {loading ? (
                "جارٍ التحقق..."
              ) : (
                <>
                  <ShieldCheck size={17} /> تأكيد الحساب
                </>
              )}
            </button>
          </form>

          <div className="resend-row">
            {timer > 0 ? (
              <>
                لم يصل الكود؟ يمكنك إعادة الإرسال بعد <strong>{timer}s</strong>
              </>
            ) : (
              <button
                className="resend-btn"
                onClick={handleResend}
                disabled={resending}
              >
                <RefreshCw
                  size={13}
                  style={{ verticalAlign: "middle", marginLeft: 4 }}
                />
                {resending ? "جارٍ الإرسال..." : "إعادة إرسال الكود"}
              </button>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default VerifyEmail;
