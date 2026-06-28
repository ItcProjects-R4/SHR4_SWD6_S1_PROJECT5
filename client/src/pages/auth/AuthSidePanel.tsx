import { BookOpen, CheckCircle } from 'lucide-react';

const features = [
  'إدارة الحلقات القرآنية بكل يسر',
  'متابعة حضور وغياب الطلاب',
  'تسجيل التسميع ورصد التقدم',
  'إشعارات فورية لأولياء الأمور',
];

const AuthSidePanel = () => (
  <div className="auth-panel-left">
    <div className="auth-brand">
      <div className="auth-brand-icon">
        <BookOpen size={36} />
      </div>
      <h1>حلقات</h1>
      <p>
        منصة متكاملة لإدارة الحلقات القرآنية — تيسّر على المعلم متابعة طلابه
        وتُمكّن الإدارة من الإشراف الشامل.
      </p>
    </div>
    <div className="auth-features">
      {features.map((f) => (
        <div key={f} className="auth-feature-item">
          <CheckCircle size={18} />
          <span>{f}</span>
        </div>
      ))}
    </div>
  </div>
);

export default AuthSidePanel;
