import { useEffect, useState } from "react";
import {
  BookOpen,
  Users,
  ClipboardList,
  Award,
  ChevronRight,
  User,
  CheckCircle,
  AlertCircle,
  Sparkles,
  Star,
} from "lucide-react";
import { Link } from "react-router-dom";
import useAuthStore from "../store/authStore";
import halaqaService from "../services/halaqaService";
import studentService from "../services/studentService";
import achievementService from "../services/achievementService";
import notificationService from "../services/notificationService";
import userService from "../services/userService";
import type { UserProfileDto, StudentProfileDto } from "../types";
import "./Dashboard.css";

const RECITATION_TYPES: Record<string, string> = {
  NewMemorization: "حفظ جديد 📖",
  Revision: "مراجعة 🔁",
  Test: "اختبار 🏆",
  Correction: "تصحيح تلاوة 🎙️",
};

const RELATIONSHIP_LABELS: Record<string, string> = {
  Father: "أب",
  Mother: "أم",
  Brother: "أخ",
  Sister: "أخت",
  Uncle: "عم / خال",
  Aunt: "عمة / خالة",
  Other: "آخر",
};

const Dashboard = () => {
  const { user, hasRole } = useAuthStore();
  const [stats, setStats] = useState({
    students: 0,
    halaqas: 0,
    achievements: 0,
    unread: 0,
  });
  const [loading, setLoading] = useState(true);

  // Role-specific dashboard state
  const [profile, setProfile] = useState<UserProfileDto | null>(null);
  const [profileLoading, setProfileLoading] = useState(false);
  const [selectedChildId, setSelectedChildId] = useState<string>("");

  useEffect(() => {
    const fetchStats = async () => {
      if (!hasRole("Admin") && !hasRole("Teacher")) return;
      try {
        const results = await Promise.allSettled([
          studentService.getAll(),
          halaqaService.getAll(),
          achievementService.getAll(),
          notificationService.getMyUnreadCount(),
        ]);

        setStats({
          students:
            results[0].status === "fulfilled" ? results[0].value.length : 0,
          halaqas:
            results[1].status === "fulfilled"
              ? results[1].value.filter(
                  (h: { isActive: boolean }) => h.isActive,
                ).length
              : 0,
          achievements:
            results[2].status === "fulfilled" ? results[2].value.length : 0,
          unread:
            results[3].status === "fulfilled"
              ? (results[3].value as number)
              : 0,
        });
      } catch (err) {
        console.error("Failed to fetch stats:", err);
      } finally {
        setLoading(false);
      }
    };

    fetchStats();
  }, [hasRole, user?.userId]);

  useEffect(() => {
    const fetchProfile = async () => {
      if (hasRole("Admin")) {
        setLoading(false);
        return;
      }
      setProfileLoading(true);
      try {
        const data = await userService.getProfile();
        setProfile(data);

        // If guardian, set default selected child
        if (
          data.guardianProfile?.children &&
          data.guardianProfile.children.length > 0
        ) {
          setSelectedChildId(data.guardianProfile.children[0].studentId);
        }
      } catch (err) {
        console.error("Failed to load user profile details:", err);
      } finally {
        setProfileLoading(false);
        setLoading(false);
      }
    };

    fetchProfile();
  }, [hasRole, user?.userId]);

  const activeStudentProfile = (): StudentProfileDto | undefined => {
    if (hasRole("Student")) {
      return profile?.studentProfile;
    }
    if (hasRole("Guardian")) {
      return profile?.guardianProfile?.children.find(
        (c) => c.studentId === selectedChildId,
      )?.profile;
    }
    return undefined;
  };

  const getAttendanceSummary = (studentProfile?: StudentProfileDto) => {
    if (!studentProfile?.attendances)
      return { present: 0, absent: 0, late: 0, excused: 0, rate: 100 };
    const logs = studentProfile.attendances;
    const totals = {
      present: logs.filter((a) => a.status === "Present").length,
      absent: logs.filter((a) => a.status === "Absent").length,
      late: logs.filter((a) => a.status === "Late").length,
      excused: logs.filter((a) => a.status === "Excused").length,
    };
    const totalDays = logs.length;
    const rate =
      totalDays > 0
        ? Math.round(((totals.present + totals.late) / totalDays) * 100)
        : 100;
    return { ...totals, rate };
  };

  const statCards = [
    {
      label: "إجمالي الطلاب",
      value: stats.students,
      icon: Users,
      color: "primary",
      link: "/students",
      show: hasRole("Admin") || hasRole("Teacher"),
    },
    {
      label: "الحلقات النشطة",
      value: stats.halaqas,
      icon: BookOpen,
      color: "secondary",
      link: "/halaqas",
      show: hasRole("Admin") || hasRole("Teacher"),
    },
    {
      label: "الإنجازات المسجلة",
      value: stats.achievements,
      icon: Award,
      color: "success",
      link: "/achievements",
      show: hasRole("Admin") || hasRole("Teacher"),
    },
    {
      label: "إشعارات غير مقروءة",
      value: stats.unread,
      icon: ClipboardList,
      color: "accent",
      link: "/notifications",
      show: hasRole("Admin") || hasRole("Teacher"),
    },
  ].filter((c) => c.show);

  if (loading || profileLoading)
    return (
      <div className="loading-container">
        <div className="spinner" />
        <p>جاري تحميل لوحة التحكم...</p>
      </div>
    );

  const studentData = activeStudentProfile();
  const attSummary = getAttendanceSummary(studentData);

  return (
    <div className="dashboard-page" style={{ direction: "rtl" }}>
      <div className="page-header">
        <div>
          <h1>مرحباً، {user?.firstName} 👋</h1>
          <p>أهلاً بك في نظام إدارة الحلقات القرآنية التعليمي.</p>
        </div>
      </div>

      {/* ── Admin Dashboard ────────────────────────────────────────────────── */}
      {hasRole("Admin") && (
        <>
          <div className="stat-grid">
            {statCards.map((card) => {
              const Icon = card.icon;
              return (
                <Link
                  key={card.label}
                  to={card.link}
                  className={`stat-card stat-card--${card.color}`}
                >
                  <div className="stat-icon">
                    <Icon size={24} />
                  </div>
                  <div className="stat-info">
                    <span className="stat-value">{card.value}</span>
                    <span className="stat-label">{card.label}</span>
                  </div>
                  <ChevronRight size={16} className="stat-arrow" />
                </Link>
              );
            })}
          </div>

          <div
            className="dashboard-welcome glass-card"
            style={{ marginTop: "2rem" }}
          >
            <div className="welcome-content">
              <h2>🌟 أهلاً بك في لوحة تحكم الإدارة</h2>
              <p>
                بصفتك مديراً للنظام، يمكنك إدارة حسابات المعلمين والطلاب وأولياء
                الأمور بالكامل، وإنشاء الحلقات وتعيين الكوادر التعليمية.
              </p>
              <div className="quick-links">
                <Link to="/admin/users" className="quick-link">
                  👥 إدارة الحسابات
                </Link>
                <Link to="/halaqas" className="quick-link">
                  📖 الحلقات
                </Link>
                <Link to="/students" className="quick-link">
                  👨‍🎓 الطلاب
                </Link>
                <Link to="/attendance" className="quick-link">
                  📋 الحضور
                </Link>
                <Link to="/recitation" className="quick-link">
                  🎙️ التسميع
                </Link>
                <Link to="/achievements" className="quick-link">
                  🏆 الإنجازات
                </Link>
              </div>
            </div>
          </div>
        </>
      )}

      {/* ── Teacher Dashboard ──────────────────────────────────────────────── */}
      {hasRole("Teacher") && profile?.teacherProfile && (
        <div className="teacher-dashboard-section">
          <div
            className="dashboard-welcome glass-card"
            style={{ marginBottom: "2rem" }}
          >
            <div className="welcome-content">
              <h2>
                👨‍🏫 لوحة المعلم: {profile.firstName} {profile.lastName}
              </h2>
              <p>
                المستوى الأكاديمي:{" "}
                <span className="highlight-text">
                  {profile.teacherProfile.scientificLevel}
                </span>
              </p>
              <p>
                تجد هنا الحلقات القرآنية التي تقوم بتدريسها أو الإشراف عليها،
                ويمكنك تسجيل الحضور والتسميع اليومي مباشرةً.
              </p>
            </div>
          </div>

          <h3 className="section-title">📖 حلقاتك القرآنية المسجلة</h3>
          <div className="teacher-halaqas-grid">
            {profile.teacherProfile.halaqas.length === 0 ? (
              <div className="empty-state-card glass-card">
                <BookOpen size={48} className="empty-icon" />
                <p>
                  أنت غير مسجل في أي حلقة قرآنية حالياً. يرجى التواصل مع
                  الإدارة.
                </p>
              </div>
            ) : (
              profile.teacherProfile.halaqas.map((halaqa) => (
                <div
                  key={halaqa.halaqaId}
                  className="teacher-halaqa-card glass-card"
                >
                  <div className="card-header">
                    <h4>{halaqa.name}</h4>
                    <span
                      className={`status-badge ${halaqa.isActive ? "active" : "inactive"}`}
                    >
                      {halaqa.isActive ? "نشطة" : "موقوفة"}
                    </span>
                  </div>
                  <p className="description">
                    {halaqa.description || "لا يوجد وصف للحلقة"}
                  </p>
                  <div className="card-meta">
                    <div>
                      الدور:{" "}
                      <strong>
                        {halaqa.role === "MainTeacher"
                          ? "معلم أساسي"
                          : halaqa.role === "AssistantTeacher"
                            ? "معلم مساعد"
                            : "مشرف"}
                      </strong>
                    </div>
                    <div>
                      عدد الطلاب: <strong>{halaqa.studentCount} طالب</strong>
                    </div>
                  </div>
                  <div className="card-actions">
                    <Link
                      to={`/attendance?halaqaId=${halaqa.halaqaId}`}
                      className="btn-action-primary"
                    >
                      <CheckCircle size={14} /> تسجيل الحضور
                    </Link>
                    <Link
                      to={`/recitation?halaqaId=${halaqa.halaqaId}`}
                      className="btn-action-secondary"
                    >
                      <Sparkles size={14} /> تسجيل التسميع
                    </Link>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}

      {/* ── Guardian Children Selector ─────────────────────────────────────── */}
      {hasRole("Guardian") && profile?.guardianProfile && (
        <div className="guardian-selector-card glass-card">
          <div className="selector-header">
            <Users size={20} className="header-icon" />
            <h3>اختر الطالب لمتابعة أدائه:</h3>
          </div>
          <div className="children-tabs">
            {profile.guardianProfile.children.length === 0 ? (
              <p className="text-muted">
                لا يوجد أبناء مرتبطين بحسابك حالياً. يرجى التواصل مع الإدارة
                لربط أبنائك.
              </p>
            ) : (
              profile.guardianProfile.children.map((child) => (
                <button
                  key={child.studentId}
                  className={`child-tab-btn ${selectedChildId === child.studentId ? "active" : ""}`}
                  onClick={() => setSelectedChildId(child.studentId)}
                >
                  <User size={15} />
                  <span>
                    {child.firstName} {child.lastName}
                  </span>
                  <small className="rel-tag">
                    (
                    {RELATIONSHIP_LABELS[child.relationshipType] ||
                      child.relationshipType}
                    )
                  </small>
                </button>
              ))
            )}
          </div>
        </div>
      )}

      {/* ── Student & Guardian View (Detailing Circle, Attendance, Recitation) ── */}
      {(hasRole("Student") || hasRole("Guardian")) && (
        <div className="student-dashboard-details">
          {!studentData ? (
            <div className="empty-state-card glass-card">
              <Users size={48} className="empty-icon" />
              <p>لا توجد بيانات تفصيلية متوفرة لهذا الحساب حالياً.</p>
            </div>
          ) : (
            <>
              {/* Profile Card & Circle Header */}
              <div className="student-overview_header glass-card">
                <div className="avatar-lg">{studentData.level}</div>
                <div className="student-profile-info">
                  <h2>
                    {hasRole("Guardian") ? `متابعة أداء الطالب: ` : ""}
                    {profile?.firstName} {profile?.lastName}
                  </h2>
                  <p className="meta-text">
                    المستوى التعليمي:{" "}
                    <span className="badge">المستوى {studentData.level}</span> |
                    تاريخ التسجيل: {studentData.enrollmentDate?.split("T")[0]}
                  </p>
                </div>
              </div>

              {/* Halaqa Card & Stats */}
              <div className="student-stats-row">
                <div className="halaqa-card-display glass-card">
                  <h4>📖 الحلقة القرآنية الحالية</h4>
                  {studentData.halaqas.filter((h) => h.isCurrent).length ===
                  0 ? (
                    <div className="not-assigned">
                      <AlertCircle size={20} />
                      <span>غير مسجل في أي حلقة حالياً.</span>
                    </div>
                  ) : (
                    studentData.halaqas
                      .filter((h) => h.isCurrent)
                      .map((h) => (
                        <div key={h.halaqaId} className="assigned-halaqa">
                          <h5>{h.halaqaName}</h5>
                          {h.description && (
                            <p className="desc">{h.description}</p>
                          )}
                          <div className="teachers-list">
                            <small>المعلمون القائمون:</small>
                            <div className="names">
                              {h.teachers.map((name, idx) => (
                                <span key={idx} className="teacher-name-tag">
                                  {name}
                                </span>
                              ))}
                              {h.teachers.length === 0 && (
                                <span className="text-muted">
                                  لم يتم تعيين معلم بعد
                                </span>
                              )}
                            </div>
                          </div>
                          <div className="join-date">
                            تاريخ الانضمام: {h.joinDate?.split("T")[0]}
                          </div>
                        </div>
                      ))
                  )}
                </div>

                <div className="attendance-chart-card glass-card">
                  <h4>📋 ملخص الحضور والغياب</h4>
                  <div className="attendance-rate">
                    <span className="rate-value">{attSummary.rate}%</span>
                    <span className="rate-label">نسبة الحضور</span>
                  </div>
                  <div className="attendance-breakdown">
                    <div className="att-stat present">
                      <span className="count">{attSummary.present}</span>
                      <span className="label">حضور</span>
                    </div>
                    <div className="att-stat late">
                      <span className="count">{attSummary.late}</span>
                      <span className="label">تأخير</span>
                    </div>
                    <div className="att-stat absent">
                      <span className="count">{attSummary.absent}</span>
                      <span className="label">غياب</span>
                    </div>
                    <div className="att-stat excused">
                      <span className="count">{attSummary.excused}</span>
                      <span className="label">بعذر</span>
                    </div>
                  </div>
                </div>
              </div>

              {/* Recitations & Achievements Logs */}
              <div className="logs-grid">
                {/* Recitation Logs */}
                <div className="log-card glass-card">
                  <div className="log-header">
                    <h4>🎙️ سجل التسميع والحفظ الأخير</h4>
                  </div>
                  <div className="log-body">
                    {studentData.recitations.length === 0 ? (
                      <p className="empty-text">
                        لا توجد سجلات تسميع مسجلة بعد.
                      </p>
                    ) : (
                      <div className="recitation-list">
                        {studentData.recitations.slice(0, 5).map((rec) => (
                          <div key={rec.id} className="recitation-item">
                            <div className="recitation-main">
                              <span className="surah">
                                سورة {rec.surahName}
                              </span>
                              <span className="ayahs">
                                الآيات: {rec.startingAyah} - {rec.endingAyah}
                              </span>
                              <span className="type-badge">
                                {RECITATION_TYPES[rec.type] || rec.type}
                              </span>
                            </div>
                            <div className="recitation-details">
                              <span className="grade-badge">
                                التقييم: {rec.grade}/10
                              </span>
                              <small className="teacher-date">
                                بواسطة المعلم: {rec.teacherName} |{" "}
                                {rec.recitationDate?.split("T")[0]}
                              </small>
                              {rec.notes && (
                                <p className="notes">📝 {rec.notes}</p>
                              )}
                            </div>
                          </div>
                        ))}
                      </div>
                    )}
                  </div>
                </div>

                {/* Achievements Logs */}
                <div className="log-card glass-card">
                  <div className="log-header">
                    <h4>🏆 إنجازات وتكريمات الطالب</h4>
                  </div>
                  <div className="log-body">
                    {studentData.achievements.length === 0 ? (
                      <div className="no-achievements">
                        <Award size={36} className="text-muted" />
                        <p className="empty-text">
                          لا توجد إنجازات مسجلة بعد. استمر في الحفظ والتميز!
                        </p>
                      </div>
                    ) : (
                      <div className="achievement-list">
                        {studentData.achievements.map((ach) => (
                          <div key={ach.id} className="achievement-item">
                            <div className="ach-icon">
                              <Star size={16} />
                            </div>
                            <div className="ach-content">
                              <h5>{ach.title}</h5>
                              <p className="desc">{ach.description}</p>
                              <small className="date">
                                {ach.achievementDate?.split("T")[0]}
                              </small>
                            </div>
                          </div>
                        ))}
                      </div>
                    )}
                  </div>
                </div>
              </div>
            </>
          )}
        </div>
      )}
    </div>
  );
};

export default Dashboard;
