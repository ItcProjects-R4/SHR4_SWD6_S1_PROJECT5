import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import ProtectedRoute from './routes/ProtectedRoute';
import DashboardLayout from './components/DashboardLayout';
import Dashboard from './pages/Dashboard';
import NotFound from './pages/NotFound';
import Unauthorized from './pages/Unauthorized';
import Login from './pages/auth/Login';
// Register is disabled — accounts are created by Admin via /admin/users
import VerifyEmail from './pages/auth/VerifyEmail';
import ForgotPassword from './pages/auth/ForgotPassword';
import ResetPassword from './pages/auth/ResetPassword';
import Halaqas from './pages/Halaqas';
import Students from './pages/Students';
import Attendance from './pages/Attendance';
import Recitation from './pages/Recitation';
import Achievements from './pages/Achievements';
import Notifications from './pages/Notifications';
import AdminUsers from './pages/AdminUsers';
import useAuthStore from './store/authStore';

function App() {
  const { isAuthenticated } = useAuthStore();

  return (
    <BrowserRouter>
      <Routes>
        {/* ── Public / Auth Routes ───────────────────────────────────────── */}
        <Route
          path="/login"
          element={isAuthenticated ? <Navigate to="/dashboard" replace /> : <Login />}
        />
        {/* /register is disabled — accounts are created by Admin only */}
        <Route path="/register" element={<Navigate to="/login" replace />} />
        <Route path="/verify-email"    element={<VerifyEmail />} />
        <Route path="/forgot-password" element={<ForgotPassword />} />
        <Route path="/reset-password"  element={<ResetPassword />} />
        <Route path="/unauthorized"    element={<Unauthorized />} />

        {/* ── Protected — All authenticated users ───────────────────────── */}
        <Route element={<ProtectedRoute />}>
          <Route element={<DashboardLayout />}>
            <Route path="/dashboard"    element={<Dashboard />} />
            <Route path="/achievements" element={<Achievements />} />
            <Route path="/notifications" element={<Notifications />} />
          </Route>
        </Route>

        {/* ── Protected — Admin & Teacher only ──────────────────────────── */}
        <Route element={<ProtectedRoute allowedRoles={['Admin', 'Teacher']} />}>
          <Route element={<DashboardLayout />}>
            <Route path="/halaqas"    element={<Halaqas />} />
            <Route path="/students"   element={<Students />} />
            <Route path="/attendance" element={<Attendance />} />
            <Route path="/recitation" element={<Recitation />} />
          </Route>
        </Route>

        {/* ── Protected — Admin only ─────────────────────────────────────── */}
        <Route element={<ProtectedRoute allowedRoles={['Admin']} />}>
          <Route element={<DashboardLayout />}>
            <Route path="/admin/users" element={<AdminUsers />} />
          </Route>
        </Route>

        {/* ── Defaults ──────────────────────────────────────────────────── */}
        <Route
          path="/"
          element={<Navigate to={isAuthenticated ? '/dashboard' : '/login'} replace />}
        />
        <Route path="*" element={<NotFound />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
