import { Link } from 'react-router-dom';

const NotFound = () => (
  <div style={{ textAlign: 'center', padding: '80px 20px', direction: 'rtl' }}>
    <h1 style={{ fontSize: '80px', margin: 0, color: 'var(--primary)' }}>404</h1>
    <h2 style={{ marginBottom: '16px' }}>الصفحة غير موجودة</h2>
    <p style={{ color: 'var(--text-muted)', marginBottom: '28px' }}>
      الرابط الذي طلبته غير موجود أو تم حذفه.
    </p>
    <Link to="/dashboard" className="btn btn-primary">العودة للرئيسية</Link>
  </div>
);

export default NotFound;
