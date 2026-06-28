import { useEffect, useState } from "react";
import type {
  StudentAchievementDto,
  StudentDto,
  StudentHalaqaDto,
  CreateAchievementCommand,
  UpdateAchievementCommand,
} from "../types";
import { AchievementType } from "../types";
import achievementService from "../services/achievementService";
import studentService from "../services/studentService";
import { Plus, Edit2, Trash2, X, Award, Trophy } from "lucide-react";
import useAuthStore from "../store/authStore";
import "./Achievements.css";

const achievementLabels: Record<AchievementType, string> = {
  [AchievementType.SurahCompletion]: "ختم سورة",
  [AchievementType.JuzCompletion]: "ختم جزء",
  [AchievementType.FullQuranCompletion]: "ختم القرآن الكريم",
  [AchievementType.ActivityExcellence]: "تميز في نشاط",
  [AchievementType.AttendanceExcellence]: "تميز في الحضور",
  [AchievementType.RecitationExcellence]: "تميز في التسميع",
  [AchievementType.CommitteeLeadership]: "قيادة لجنة",
  [AchievementType.Other]: "إنجاز آخر",
};

const achievementColors: Record<AchievementType, string> = {
  [AchievementType.SurahCompletion]: "#818cf8",
  [AchievementType.JuzCompletion]: "#60a5fa",
  [AchievementType.FullQuranCompletion]: "#f59e0b",
  [AchievementType.ActivityExcellence]: "#34d399",
  [AchievementType.AttendanceExcellence]: "#a78bfa",
  [AchievementType.RecitationExcellence]: "#f472b6",
  [AchievementType.CommitteeLeadership]: "#fbbf24",
  [AchievementType.Other]: "#94a3b8",
};

const Achievements = () => {
  const { hasRole, user } = useAuthStore();
  const isTeacher = hasRole("Teacher");
  const isAdmin = hasRole("Admin");
  const isStudent = hasRole("Student");
  const canWrite = isTeacher; // only teacher can add/edit/delete

  const [achievements, setAchievements] = useState<StudentAchievementDto[]>([]);
  const [students, setStudents] = useState<StudentDto[]>([]);
  const [selectedHalaqaId, setSelectedHalaqaId] = useState("");
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingAch, setEditingAch] = useState<StudentAchievementDto | null>(
    null,
  );
  const [filterStudent, setFilterStudent] = useState("");

  // Form
  const [studentId, setStudentId] = useState("");
  const [achievementType, setAchievementType] = useState<AchievementType>(
    AchievementType.SurahCompletion,
  );
  const [description, setDescription] = useState("");
  const [dateAwarded, setDateAwarded] = useState(
    new Date().toISOString().split("T")[0],
  );
  const [notes, setNotes] = useState("");

  async function fetchAll() {
    setLoading(true);
    try {
      const data = await achievementService.getAll();
      setAchievements(data);
    } catch {
      setAchievements([]);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    const loadInitialData = async () => {
      setLoading(true);
      try {
        if (isStudent && user) {
          const data = await achievementService.getByStudent(user.userId);
          setAchievements(data);
        } else {
          const data = await achievementService.getAll();
          setAchievements(data);
        }
      } catch {
        setAchievements([]);
      } finally {
        setLoading(false);
      }
    };

    void loadInitialData();

    if (isTeacher || isAdmin) {
      studentService.getAll().then(setStudents).catch(console.error);
    }
  }, [isTeacher, isAdmin]);

  const openCreate = () => {
    setEditingAch(null);
    setStudentId("");
    setAchievementType(AchievementType.SurahCompletion);
    setDescription("");
    setDateAwarded(new Date().toISOString().split("T")[0]);
    setNotes("");
    setShowModal(true);
  };

  const openEdit = (a: StudentAchievementDto) => {
    setEditingAch(a);
    setStudentId(a.studentId);
    setAchievementType(a.achievementType);
    setDescription(a.description);
    setDateAwarded(a.dateAwarded?.split("T")[0] || "");
    setNotes(a.notes || "");
    setShowModal(true);
  };

  const currentHalaqas = Array.from(
    students
      .flatMap((s) => s.halaqas.filter((h) => h.isCurrent))
      .reduce(
        (map, h) => map.set(h.halaqaId, h),
        new Map<string, StudentHalaqaDto>(),
      )
      .values(),
  );

  const getStudentCurrentHalaqa = (studentId: string) => {
    const student = students.find((s) => s.id === studentId);
    return student?.halaqas.find((h) => h.isCurrent);
  };

  const studentsInSelectedHalaqa = selectedHalaqaId
    ? students.filter((s) =>
        s.halaqas.some((h) => h.halaqaId === selectedHalaqaId && h.isCurrent),
      )
    : students;

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editingAch) {
        const cmd: UpdateAchievementCommand = {
          id: editingAch.id,
          studentId,
          achievementType,
          description,
          dateAwarded,
          notes: notes || undefined,
        };
        await achievementService.update(editingAch.id, cmd);
      } else {
        const cmd: CreateAchievementCommand = {
          studentId,
          achievementType,
          description,
          dateAwarded,
          notes: notes || undefined,
        };
        await achievementService.create(cmd);
      }
      setShowModal(false);
      fetchAll();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل الحفظ");
    }
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm("هل أنت متأكد من حذف هذا الإنجاز؟")) return;
    try {
      await achievementService.delete(id);
      fetchAll();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل الحذف");
    }
  };

  const filtered = achievements
    .filter((a) => !filterStudent || a.studentId === filterStudent)
    .filter((a) => {
      if (!selectedHalaqaId) return true;
      const student = students.find((s) => s.id === a.studentId);
      return student?.halaqas.some(
        (h) => h.halaqaId === selectedHalaqaId && h.isCurrent,
      );
    });

  if (loading)
    return (
      <div className="loading-container">
        <div className="spinner" />
        <p>جاري تحميل الإنجازات...</p>
      </div>
    );

  return (
    <div className="achievements-page" style={{ direction: "rtl" }}>
      <div className="page-header">
        <div>
          <h1>لوحة الإنجازات 🏆</h1>
          <p>تكريم الطلاب المتميزين وتسجيل إنجازاتهم القرآنية والأكاديمية.</p>
        </div>
        {canWrite && (
          <button className="btn btn-primary btn-icon" onClick={openCreate}>
            <Plus size={18} /> إضافة إنجاز
          </button>
        )}
      </div>

      {!isStudent && (
        <div className="ach-filter glass-card">
          <div className="filter-group">
            <label>تصفية حسب الحلقة</label>
            <select
              value={selectedHalaqaId}
              onChange={(e) => {
                setSelectedHalaqaId(e.target.value);
                setFilterStudent("");
              }}
            >
              <option value="">-- كل الحلقات --</option>
              {currentHalaqas.map((h) => (
                <option key={h.halaqaId} value={h.halaqaId}>
                  {h.halaqaName}
                </option>
              ))}
            </select>
          </div>
          <div className="filter-group">
            <label>تصفية حسب الطالب</label>
            <select
              value={filterStudent}
              onChange={(e) => setFilterStudent(e.target.value)}
            >
              <option value="">-- جميع الطلاب --</option>
              {studentsInSelectedHalaqa.map((s) => (
                <option key={s.id} value={s.id}>
                  {s.firstName} {s.lastName}
                </option>
              ))}
            </select>
          </div>
          <div className="ach-count">
            <Trophy size={16} /> {filtered.length} إنجاز
          </div>
        </div>
      )}

      {filtered.length === 0 ? (
        <div className="empty-state glass-card">
          <Award size={40} className="empty-icon" />
          <p>لا توجد إنجازات مسجلة حتى الآن.</p>
        </div>
      ) : (
        <div className="ach-grid">
          {filtered.map((a) => (
            <div
              key={a.id}
              className="ach-card glass-card"
              style={
                {
                  "--ach-color": achievementColors[a.achievementType],
                } as React.CSSProperties
              }
            >
              <div
                className="ach-type-badge"
                style={{
                  background: `${achievementColors[a.achievementType]}18`,
                  color: achievementColors[a.achievementType],
                }}
              >
                <Trophy size={14} /> {achievementLabels[a.achievementType]}
              </div>
              <p className="ach-description">{a.description}</p>
              <div className="ach-meta">
                <div className="ach-student">
                  <div className="avatar-sm">{a.studentName.charAt(0)}</div>
                  <span>{a.studentName}</span>
                </div>
                {getStudentCurrentHalaqa(a.studentId) && (
                  <span className="ach-halaqa">
                    {getStudentCurrentHalaqa(a.studentId)?.halaqaName}
                  </span>
                )}
                <span className="ach-date">
                  📅 {new Date(a.dateAwarded).toLocaleDateString("ar-EG")}
                </span>
              </div>
              {a.notes && <p className="ach-notes">{a.notes}</p>}
              {canWrite && (
                <div className="ach-actions">
                  <button
                    className="action-btn edit"
                    onClick={() => openEdit(a)}
                  >
                    <Edit2 size={14} />
                  </button>
                  <button
                    className="action-btn delete"
                    onClick={() => handleDelete(a.id)}
                  >
                    <Trash2 size={14} />
                  </button>
                </div>
              )}
            </div>
          ))}
        </div>
      )}

      {showModal && (
        <div className="modal-overlay">
          <div className="modal-content glass-card">
            <div className="modal-header">
              <h2>{editingAch ? "تعديل إنجاز" : "تسجيل إنجاز جديد"}</h2>
              <button className="close-btn" onClick={() => setShowModal(false)}>
                <X size={20} />
              </button>
            </div>
            <form onSubmit={handleSave}>
              <div className="form-group">
                <label>الطالب *</label>
                <select
                  value={studentId}
                  onChange={(e) => setStudentId(e.target.value)}
                  required
                >
                  <option value="">-- اختر الطالب --</option>
                  {students.map((s) => (
                    <option key={s.id} value={s.id}>
                      {s.firstName} {s.lastName}
                    </option>
                  ))}
                </select>
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label>نوع الإنجاز *</label>
                  <select
                    value={achievementType}
                    onChange={(e) => setAchievementType(Number(e.target.value))}
                  >
                    {Object.entries(achievementLabels).map(([k, v]) => (
                      <option key={k} value={Number(k)}>
                        {v}
                      </option>
                    ))}
                  </select>
                </div>
                <div className="form-group">
                  <label>تاريخ المنح *</label>
                  <input
                    type="date"
                    value={dateAwarded}
                    onChange={(e) => setDateAwarded(e.target.value)}
                    required
                  />
                </div>
              </div>
              <div className="form-group">
                <label>وصف الإنجاز *</label>
                <input
                  type="text"
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                  placeholder="مثال: أتم حفظ سورة البقرة كاملة"
                  required
                />
              </div>
              <div className="form-group">
                <label>ملاحظات</label>
                <textarea
                  value={notes}
                  onChange={(e) => setNotes(e.target.value)}
                  placeholder="ملاحظات إضافية..."
                />
              </div>
              <div className="modal-actions">
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={() => setShowModal(false)}
                >
                  إلغاء
                </button>
                <button type="submit" className="btn btn-primary">
                  حفظ
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default Achievements;
