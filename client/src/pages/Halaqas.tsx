import { useEffect, useState } from "react";
import type {
  HalaqaDto,
  TeacherDto,
  CreateHalaqaCommand,
  UpdateHalaqaCommand,
} from "../types";
import { GenderType, HalaqaTeacherRole } from "../types";
import halaqaService from "../services/halaqaService";
import useAuthStore from "../store/authStore";
import teacherService from "../services/teacherService";
import {
  Plus,
  Edit2,
  Trash2,
  UserPlus,
  UserMinus,
  Shield,
  X,
  BookOpen,
} from "lucide-react";
import "./Halaqas.css";

const Halaqas = () => {
  const [halaqas, setHalaqas] = useState<HalaqaDto[]>([]);
  const [teachers, setTeachers] = useState<TeacherDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [showFormModal, setShowFormModal] = useState(false);
  const [showAssignModal, setShowAssignModal] = useState(false);
  const [selectedHalaqa, setSelectedHalaqa] = useState<HalaqaDto | null>(null);
  const [editingHalaqa, setEditingHalaqa] = useState<HalaqaDto | null>(null);

  const { hasRole } = useAuthStore();
  const canCreate = hasRole("Admin");

  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [genderType, setGenderType] = useState<GenderType>(GenderType.Mixed);
  const [capacity, setCapacity] = useState<number>(30);
  const [isActive, setIsActive] = useState(true);

  const [assignTeacherId, setAssignTeacherId] = useState("");
  const [assignRole, setAssignRole] = useState<HalaqaTeacherRole>(
    HalaqaTeacherRole.MainTeacher,
  );
  const [assignStartDate, setAssignStartDate] = useState(
    new Date().toISOString().split("T")[0],
  );

  const fetchData = async () => {
    try {
      setLoading(true);
      const [halaqaData, teacherData] = await Promise.all([
        halaqaService.getAll(),
        teacherService.getAll(),
      ]);
      setHalaqas(halaqaData);
      setTeachers(teacherData);
      setError(null);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      setError(message || "حدث خطأ أثناء تحميل البيانات.");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    const loadInitialData = async () => {
      try {
        setLoading(true);
        const [halaqaData, teacherData] = await Promise.all([
          halaqaService.getAll(),
          teacherService.getAll(),
        ]);
        setHalaqas(halaqaData);
        setTeachers(teacherData);
        setError(null);
      } catch (err: unknown) {
        const message = err instanceof Error ? err.message : String(err);
        setError(message || "حدث خطأ أثناء تحميل البيانات.");
      } finally {
        setLoading(false);
      }
    };

    void loadInitialData();
  }, []);

  const handleOpenCreate = () => {
    setEditingHalaqa(null);
    setName("");
    setDescription("");
    setGenderType(GenderType.Mixed);
    setCapacity(30);
    setIsActive(true);
    setShowFormModal(true);
  };

  const handleOpenEdit = (halaqa: HalaqaDto) => {
    setEditingHalaqa(halaqa);
    setName(halaqa.name);
    setDescription(halaqa.description || "");
    setGenderType(halaqa.genderType);
    setCapacity(halaqa.capacity || 30);
    setIsActive(halaqa.isActive);
    setShowFormModal(true);
  };

  const handleSaveHalaqa = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!name.trim()) return;
    try {
      if (editingHalaqa) {
        const command: UpdateHalaqaCommand = {
          id: editingHalaqa.id,
          name,
          description,
          genderType,
          capacity,
          isActive,
        };
        await halaqaService.update(editingHalaqa.id, command);
      } else {
        const command: CreateHalaqaCommand = {
          name,
          description,
          genderType,
          capacity,
          isActive,
        };
        await halaqaService.create(command);
      }
      setShowFormModal(false);
      fetchData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل حفظ الحلقة");
    }
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm("هل أنت متأكد من حذف هذه الحلقة؟")) return;
    try {
      await halaqaService.delete(id);
      fetchData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل الحذف");
    }
  };

  const handleOpenAssign = (halaqa: HalaqaDto) => {
    setSelectedHalaqa(halaqa);
    setAssignTeacherId("");
    setAssignRole(HalaqaTeacherRole.MainTeacher);
    setAssignStartDate(new Date().toISOString().split("T")[0]);
    setShowAssignModal(true);
  };

  const handleAssignTeacher = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedHalaqa || !assignTeacherId) return;
    try {
      await halaqaService.assignTeacher(
        selectedHalaqa.id,
        assignTeacherId,
        assignRole,
        assignStartDate,
      );
      setShowAssignModal(false);
      fetchData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل تعيين المعلم");
    }
  };

  const handleRemoveTeacher = async (halaqaId: string, teacherId: string) => {
    if (!window.confirm("هل أنت متأكد من إزالة هذا المعلم من الحلقة؟")) return;
    const leaveDate = new Date().toISOString().split("T")[0];
    try {
      await halaqaService.removeTeacher(halaqaId, teacherId, leaveDate);
      fetchData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل إزالة المعلم");
    }
  };

  const getGenderText = (t: GenderType) =>
    t === GenderType.Male ? "بنين" : t === GenderType.Female ? "بنات" : "مشترك";

  const getRoleText = (r: HalaqaTeacherRole) =>
    r === HalaqaTeacherRole.MainTeacher
      ? "معلم أساسي"
      : r === HalaqaTeacherRole.AssistantTeacher
        ? "معلم مساعد"
        : "مشرف";

  if (loading)
    return (
      <div className="loading-container">
        <div className="spinner" />
        <p>جاري تحميل الحلقات القرآنية...</p>
      </div>
    );

  return (
    <div className="halaqas-page" style={{ direction: "rtl" }}>
      <div className="page-header">
        <div>
          <h1>الحلقات القرآنية 📖</h1>
          <p>
            إدارة وتوجيه الحلقات الدراسية وحساب المعلمين والطلاب المسجلين بها.
          </p>
        </div>
        {canCreate && (
          <button
            className="btn btn-primary btn-icon"
            onClick={handleOpenCreate}
          >
            <Plus size={18} /> إضافة حلقة جديدة
          </button>
        )}
      </div>

      {error && <div className="error-message">{error}</div>}

      <div className="halaqa-grid">
        {halaqas.length === 0 && (
          <p style={{ color: "var(--text-muted)", gridColumn: "1/-1" }}>
            لا توجد حلقات مسجلة. أضف حلقة جديدة للبدء.
          </p>
        )}
        {halaqas.map((halaqa) => (
          <div key={halaqa.id} className="halaqa-card glass-card">
            <div className="card-header">
              <div className="card-title-group">
                <BookOpen className="card-icon" size={20} />
                <h3>{halaqa.name}</h3>
              </div>
              <div className="card-actions">
                <button
                  className="action-btn edit"
                  onClick={() => handleOpenEdit(halaqa)}
                >
                  <Edit2 size={16} />
                </button>
                <button
                  className="action-btn delete"
                  onClick={() => handleDelete(halaqa.id)}
                >
                  <Trash2 size={16} />
                </button>
              </div>
            </div>

            <p className="card-desc">{halaqa.description || "لا يوجد وصف."}</p>

            <div className="card-badges">
              <span className={`badge badge-gender badge-${halaqa.genderType}`}>
                {getGenderText(halaqa.genderType)}
              </span>
              <span className="badge badge-capacity">
                {halaqa.students.filter((s) => s.isCurrent).length} /{" "}
                {halaqa.capacity || "∞"} طالب
              </span>
              <span
                className={`badge badge-status ${halaqa.isActive ? "active" : "inactive"}`}
              >
                {halaqa.isActive ? "نشط" : "غير نشط"}
              </span>
            </div>

            <div className="card-section">
              <div className="section-title">
                <h4>
                  المعلمون ({halaqa.teachers.filter((t) => t.isActive).length})
                </h4>
                <button
                  className="btn-text"
                  onClick={() => handleOpenAssign(halaqa)}
                >
                  <UserPlus size={14} /> تعيين
                </button>
              </div>
              <div className="teachers-list">
                {halaqa.teachers.filter((t) => t.isActive).length > 0 ? (
                  halaqa.teachers
                    .filter((t) => t.isActive)
                    .map((t) => (
                      <div key={t.teacherId} className="teacher-item">
                        <div className="teacher-info">
                          <Shield size={14} className="role-icon" />
                          <span>{t.teacherName}</span>
                          <small className="teacher-role">
                            {getRoleText(t.role)}
                          </small>
                        </div>
                        <button
                          className="remove-btn"
                          onClick={() =>
                            handleRemoveTeacher(halaqa.id, t.teacherId)
                          }
                        >
                          <UserMinus size={14} />
                        </button>
                      </div>
                    ))
                ) : (
                  <p className="empty-text">لا يوجد معلّم معين حالياً.</p>
                )}
              </div>
            </div>

            <div className="card-section">
              <div className="section-title">
                <h4>
                  الطلاب الحاليون (
                  {halaqa.students.filter((s) => s.isCurrent).length})
                </h4>
              </div>
              <div className="students-preview">
                {halaqa.students.filter((s) => s.isCurrent).length > 0 ? (
                  <div className="student-avatars">
                    {halaqa.students
                      .filter((s) => s.isCurrent)
                      .slice(0, 5)
                      .map((s) => (
                        <div
                          key={s.studentId}
                          className="student-avatar"
                          title={s.studentName}
                        >
                          {s.studentName.charAt(0)}
                        </div>
                      ))}
                    {halaqa.students.filter((s) => s.isCurrent).length > 5 && (
                      <div className="student-avatar-more">
                        +{halaqa.students.filter((s) => s.isCurrent).length - 5}
                      </div>
                    )}
                  </div>
                ) : (
                  <p className="empty-text">لا يوجد طلاب مسجلين.</p>
                )}
              </div>
            </div>
          </div>
        ))}
      </div>

      {showFormModal && (
        <div className="modal-overlay">
          <div className="modal-content glass-card">
            <div className="modal-header">
              <h2>
                {editingHalaqa ? "تعديل حلقة قرآنية" : "إضافة حلقة جديدة"}
              </h2>
              <button
                className="close-btn"
                onClick={() => setShowFormModal(false)}
              >
                <X size={20} />
              </button>
            </div>
            <form onSubmit={handleSaveHalaqa}>
              <div className="form-group">
                <label>اسم الحلقة *</label>
                <input
                  type="text"
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                  placeholder="مثال: حلقة عاصم الكوفي"
                  required
                />
              </div>
              <div className="form-group">
                <label>الوصف</label>
                <textarea
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                  placeholder="وصف موجز للحلقة..."
                />
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label>نوع الجنس</label>
                  <select
                    value={genderType}
                    onChange={(e) => setGenderType(Number(e.target.value))}
                  >
                    <option value={GenderType.Mixed}>مشترك</option>
                    <option value={GenderType.Male}>بنين</option>
                    <option value={GenderType.Female}>بنات</option>
                  </select>
                </div>
                <div className="form-group">
                  <label>الاستيعاب الأقصى</label>
                  <input
                    type="number"
                    value={capacity}
                    onChange={(e) => setCapacity(Number(e.target.value))}
                    min={1}
                  />
                </div>
              </div>
              <div className="form-group checkbox-group">
                <label>
                  <input
                    type="checkbox"
                    checked={isActive}
                    onChange={(e) => setIsActive(e.target.checked)}
                  />
                  الحلقة نشطة ومتاحة للتسجيل
                </label>
              </div>
              <div className="modal-actions">
                <button
                  type="button"
                  className="btn btn-outline"
                  onClick={() => setShowFormModal(false)}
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

      {showAssignModal && selectedHalaqa && (
        <div className="modal-overlay">
          <div className="modal-content glass-card">
            <div className="modal-header">
              <h2>تعيين معلم لـ ({selectedHalaqa.name})</h2>
              <button
                className="close-btn"
                onClick={() => setShowAssignModal(false)}
              >
                <X size={20} />
              </button>
            </div>
            <form onSubmit={handleAssignTeacher}>
              <div className="form-group">
                <label>اختر المعلم *</label>
                <select
                  value={assignTeacherId}
                  onChange={(e) => setAssignTeacherId(e.target.value)}
                  required
                >
                  <option value="">-- اختر المعلم --</option>
                  {teachers.map((t) => (
                    <option key={t.id} value={t.id}>
                      {t.firstName} {t.lastName}
                    </option>
                  ))}
                </select>
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label>الدور الوظيفي</label>
                  <select
                    value={assignRole}
                    onChange={(e) => setAssignRole(Number(e.target.value))}
                  >
                    <option value={HalaqaTeacherRole.MainTeacher}>
                      معلم أساسي
                    </option>
                    <option value={HalaqaTeacherRole.AssistantTeacher}>
                      معلم مساعد
                    </option>
                    <option value={HalaqaTeacherRole.Supervisor}>مشرف</option>
                  </select>
                </div>
                <div className="form-group">
                  <label>تاريخ البدء</label>
                  <input
                    type="date"
                    value={assignStartDate}
                    onChange={(e) => setAssignStartDate(e.target.value)}
                    required
                  />
                </div>
              </div>
              <div className="modal-actions">
                <button
                  type="button"
                  className="btn btn-outline"
                  onClick={() => setShowAssignModal(false)}
                >
                  إلغاء
                </button>
                <button type="submit" className="btn btn-primary">
                  إسناد
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default Halaqas;
