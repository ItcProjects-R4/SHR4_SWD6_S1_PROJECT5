import { Link } from 'react-router-dom';

const Unauthorized = () => (
  <div style={{ textAlign: 'center', padding: '80px 20px', direction: 'rtl' }}>
    <h1 style={{ fontSize: '80px', margin: 0, color: 'var(--danger)' }}>403</h1>
    <h2 style={{ marginBottom: '16px' }}>غير مصرح لك بالوصول</h2>
    <p style={{ color: 'var(--text-muted)', marginBottom: '28px' }}>
      ليس لديك الصلاحيات الكافية للوصول لهذه الصفحة.
    </p>
    <Link to="/dashboard" className="btn btn-primary">العودة للرئيسية</Link>
  </div>
);

export default Unauthorized;
