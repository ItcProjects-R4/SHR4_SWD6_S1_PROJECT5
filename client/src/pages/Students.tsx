import { useEffect, useState } from "react";
import type { StudentDto, HalaqaDto, GuardianDto } from "../types";
import { Gender, RelationshipType } from "../types";
import studentService from "../services/studentService";
import halaqaService from "../services/halaqaService";
import guardianService from "../services/guardianService";
import {
  Edit2,
  Trash2,
  BookOpen,
  X,
  Search,
  UserCheck,
  UserPlus,
  Eye,
  Phone,
  User,
  Info,
} from "lucide-react";
import useAuthStore from "../store/authStore";
import "./Students.css";

const Students = () => {
  const { hasRole } = useAuthStore();
  const canWrite = hasRole("Admin"); // only Admin can add/edit/delete students
  const [students, setStudents] = useState<StudentDto[]>([]);
  const [halaqas, setHalaqas] = useState<HalaqaDto[]>([]);
  const [guardians, setGuardians] = useState<GuardianDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [search, setSearch] = useState("");

  // Modals state
  const [showFormModal, setShowFormModal] = useState(false);
  const [showAssignModal, setShowAssignModal] = useState(false);
  const [showLinkGuardianModal, setShowLinkGuardianModal] = useState(false);
  const [showDetailsModal, setShowDetailsModal] = useState(false);

  // Selected entities
  const [editingStudent, setEditingStudent] = useState<StudentDto | null>(null);
  const [selectedStudent, setSelectedStudent] = useState<StudentDto | null>(
    null,
  );
  const [detailedStudent, setDetailedStudent] = useState<StudentDto | null>(
    null,
  );

  // Student Form fields
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [dateOfBirth, setDateOfBirth] = useState("");
  const [gender, setGender] = useState<Gender>(Gender.Male);
  const [level, setLevel] = useState(1);
  const [enrollmentDate, setEnrollmentDate] = useState(
    new Date().toISOString().split("T")[0],
  );
  const [isActiveState, setIsActiveState] = useState(true);

  // Assign Halaqa fields
  const [assignHalaqaId, setAssignHalaqaId] = useState("");
  const [assignJoinDate, setAssignJoinDate] = useState(
    new Date().toISOString().split("T")[0],
  );

  // Link Guardian fields
  const [assignGuardianId, setAssignGuardianId] = useState("");
  const [relationshipType, setRelationshipType] = useState<RelationshipType>(
    RelationshipType.Father,
  );
  const [isPrimary, setIsPrimary] = useState(true);

  useEffect(() => {
    const loadInitialData = async () => {
      try {
        setLoading(true);
        const [studentData, halaqaData, guardianData] = await Promise.all([
          studentService.getAll(),
          halaqaService.getAll(),
          guardianService.getAll(),
        ]);
        setStudents(studentData);
        setHalaqas(halaqaData);
        setGuardians(guardianData);
        setError(null);
      } catch (err: unknown) {
        const message = err instanceof Error ? err.message : String(err);
        setError(message || "خطأ في تحميل البيانات");
      } finally {
        setLoading(false);
      }
    };

    void loadInitialData();
  }, []);

  const fetchData = async () => {
    try {
      setLoading(true);
      const [studentData, halaqaData, guardianData] = await Promise.all([
        studentService.getAll(),
        halaqaService.getAll(),
        guardianService.getAll(),
      ]);
      setStudents(studentData);
      setHalaqas(halaqaData);
      setGuardians(guardianData);
      setError(null);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      setError(message || "خطأ في تحميل البيانات");
    } finally {
      setLoading(false);
    }
  };

  const openCreate = () => {
    setEditingStudent(null);
    setFirstName("");
    setLastName("");
    setDateOfBirth("");
    setGender(Gender.Male);
    setLevel(1);
    setEnrollmentDate(new Date().toISOString().split("T")[0]);
    setIsActiveState(true);
    setShowFormModal(true);
  };

  const openEdit = (s: StudentDto) => {
    setEditingStudent(s);
    setFirstName(s.firstName);
    setLastName(s.lastName);
    setDateOfBirth(s.dateOfBirth?.split("T")[0] || "");
    setGender(s.gender);
    setLevel(s.level);
    setEnrollmentDate(s.enrollmentDate?.split("T")[0] || "");
    setIsActiveState(s.isActive);
    setShowFormModal(true);
  };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editingStudent) {
        const cmd = {
          id: editingStudent.id,
          userId: editingStudent.userId,
          firstName,
          lastName,
          dateOfBirth,
          gender,
          level,
          enrollmentDate,
          isActive: isActiveState,
        };
        await studentService.update(editingStudent.id, cmd);
      } else {
        const cmd = {
          firstName,
          lastName,
          dateOfBirth,
          gender,
          level,
          enrollmentDate,
        };
        await studentService.create(cmd);
      }
      setShowFormModal(false);
      fetchData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل الحفظ");
    }
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm("هل أنت متأكد من حذف هذا الطالب؟")) return;
    try {
      await studentService.delete(id);
      fetchData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل الحذف");
    }
  };

  const handleAssign = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStudent || !assignHalaqaId) return;
    try {
      await studentService.assignHalaqa(
        selectedStudent.id,
        assignHalaqaId,
        assignJoinDate,
      );
      setShowAssignModal(false);
      fetchData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل التعيين");
    }
  };

  const handleLinkGuardian = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStudent || !assignGuardianId) return;
    try {
      await guardianService.assignStudent(
        assignGuardianId,
        selectedStudent.id,
        relationshipType,
        isPrimary,
      );
      setShowLinkGuardianModal(false);
      fetchData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل ربط ولي الأمر");
    }
  };

  const openLinkGuardian = (s: StudentDto) => {
    setSelectedStudent(s);
    setAssignGuardianId("");
    setRelationshipType(RelationshipType.Father);
    setIsPrimary(true);
    setShowLinkGuardianModal(true);
  };

  const openDetails = (s: StudentDto) => {
    setDetailedStudent(s);
    setShowDetailsModal(true);
  };

  const filtered = students.filter((s) =>
    `${s.firstName} ${s.lastName}`.toLowerCase().includes(search.toLowerCase()),
  );

  const getLevelLabel = (l: number) => `المستوى ${l}`;

  const getRelationshipLabel = (t: RelationshipType) => {
    switch (t) {
      case RelationshipType.Father:
        return "أب";
      case RelationshipType.Mother:
        return "أم";
      case RelationshipType.Brother:
        return "أخ";
      case RelationshipType.Sister:
        return "أخت";
      case RelationshipType.Uncle:
        return "عم / خال";
      case RelationshipType.Aunt:
        return "عمة / خالة";
      default:
        return "آخر";
    }
  };

  const getPrimaryGuardian = (s: StudentDto) => {
    if (!s.guardians || s.guardians.length === 0) return null;
    const primary = s.guardians.find((g) => g.isPrimary);
    return primary || s.guardians[0];
  };

  const getCurrentHalaqa = (s: StudentDto) => {
    if (!s.halaqas || s.halaqas.length === 0) return null;
    return s.halaqas.find((h) => h.isCurrent) || s.halaqas[0];
  };

  if (loading)
    return (
      <div className="loading-container">
        <div className="spinner" />
        <p>جاري تحميل بيانات الطلاب...</p>
      </div>
    );

  return (
    <div className="students-page" style={{ direction: "rtl" }}>
      <div className="page-header">
        <div>
          <h1>إدارة الطلاب 👨‍🎓</h1>
          <p>
            تسجيل وإدارة بيانات الطلاب، وتحديد مستوياتهم وحلقاتهم وربطهم بأولياء
            أمورهم.
          </p>
        </div>
      </div>

      {error && <div className="error-message">{error}</div>}

      <div className="search-bar">
        <Search size={16} className="search-icon" />
        <input
          type="text"
          placeholder="ابحث باسم الطالب..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      <div className="students-table-wrapper">
        <table className="data-table">
          <thead>
            <tr>
              <th>الاسم الكامل</th>
              <th>الجنس</th>
              <th>المستوى</th>
              <th>الحلقة الحالية</th>
              <th>ولي الأمر (الأساسي)</th>
              <th>تاريخ التسجيل</th>
              <th>الحالة</th>
              <th>الإجراءات</th>
            </tr>
          </thead>
          <tbody>
            {filtered.length === 0 ? (
              <tr>
                <td colSpan={8} className="empty-cell">
                  لا يوجد طلاب مسجلون.
                </td>
              </tr>
            ) : (
              filtered.map((s) => {
                const guardianInfo = getPrimaryGuardian(s);
                const currentHalaqaInfo = getCurrentHalaqa(s);
                return (
                  <tr key={s.id}>
                    <td>
                      <button
                        className="student-name-btn"
                        onClick={() => openDetails(s)}
                        title="عرض التفاصيل"
                      >
                        <div className="student-name-cell">
                          <div className="avatar">{s.firstName.charAt(0)}</div>
                          <span className="student-name-text">
                            {s.firstName} {s.lastName}
                          </span>
                        </div>
                      </button>
                    </td>
                    <td>{s.gender === Gender.Male ? "ذكر" : "أنثى"}</td>
                    <td>
                      <span className="level-badge">
                        {getLevelLabel(s.level)}
                      </span>
                    </td>
                    <td>
                      {currentHalaqaInfo ? (
                        <span className="halaqa-badge">
                          {currentHalaqaInfo.halaqaName}
                        </span>
                      ) : (
                        <span className="text-muted">غير محدد</span>
                      )}
                    </td>
                    <td>
                      {guardianInfo ? (
                        <div className="guardian-cell">
                          <span className="guardian-name">
                            {guardianInfo.guardianName}
                          </span>
                          <span className="relationship-tag">
                            {getRelationshipLabel(
                              guardianInfo.relationshipType,
                            )}
                          </span>
                        </div>
                      ) : (
                        <span className="text-muted">لا يوجد</span>
                      )}
                    </td>
                    <td>{s.enrollmentDate?.split("T")[0] || "—"}</td>
                    <td>
                      <span
                        className={`status-pill ${s.isActive ? "active" : "inactive"}`}
                      >
                        {s.isActive ? "نشط" : "غير نشط"}
                      </span>
                    </td>
                    <td>
                      <div className="row-actions">
                        <button
                          className="action-btn view"
                          onClick={() => openDetails(s)}
                          title="عرض التفاصيل"
                        >
                          <Eye size={15} />
                        </button>
                        {canWrite && (
                          <button
                            className="action-btn edit"
                            onClick={() => openEdit(s)}
                            title="تعديل"
                          >
                            <Edit2 size={15} />
                          </button>
                        )}
                        {canWrite && (
                          <button
                            className="action-btn assign"
                            onClick={() => {
                              setSelectedStudent(s);
                              setAssignHalaqaId("");
                              setShowAssignModal(true);
                            }}
                            title="تعيين لحلقة"
                          >
                            <BookOpen size={15} />
                          </button>
                        )}
                        {canWrite && (
                          <button
                            className="action-btn link-guardian"
                            onClick={() => openLinkGuardian(s)}
                            title="ربط بولي أمر"
                          >
                            <UserPlus size={15} />
                          </button>
                        )}
                        {canWrite && (
                          <button
                            className="action-btn delete"
                            onClick={() => handleDelete(s.id)}
                            title="حذف"
                          >
                            <Trash2 size={15} />
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                );
              })
            )}
          </tbody>
        </table>
      </div>

      {/* Form Modal */}
      {showFormModal && (
        <div className="modal-overlay">
          <div className="modal-content glass-card">
            <div className="modal-header">
              <h2>
                {editingStudent ? "تعديل بيانات طالب" : "تسجيل طالب جديد"}
              </h2>
              <button
                className="close-btn"
                onClick={() => setShowFormModal(false)}
              >
                <X size={20} />
              </button>
            </div>
            <form onSubmit={handleSave}>
              <div className="form-row">
                <div className="form-group">
                  <label>الاسم الأول *</label>
                  <input
                    type="text"
                    value={firstName}
                    onChange={(e) => setFirstName(e.target.value)}
                    required
                  />
                </div>
                <div className="form-group">
                  <label>الاسم الأخير *</label>
                  <input
                    type="text"
                    value={lastName}
                    onChange={(e) => setLastName(e.target.value)}
                    required
                  />
                </div>
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label>تاريخ الميلاد *</label>
                  <input
                    type="date"
                    value={dateOfBirth}
                    onChange={(e) => setDateOfBirth(e.target.value)}
                    required
                  />
                </div>
                <div className="form-group">
                  <label>الجنس</label>
                  <select
                    value={gender}
                    onChange={(e) => setGender(Number(e.target.value))}
                  >
                    <option value={Gender.Male}>ذكر</option>
                    <option value={Gender.Female}>أنثى</option>
                  </select>
                </div>
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label>المستوى الدراسي</label>
                  <input
                    type="number"
                    min={1}
                    max={10}
                    value={level}
                    onChange={(e) => setLevel(Number(e.target.value))}
                  />
                </div>
                <div className="form-group">
                  <label>تاريخ التسجيل *</label>
                  <input
                    type="date"
                    value={enrollmentDate}
                    onChange={(e) => setEnrollmentDate(e.target.value)}
                    required
                  />
                </div>
              </div>
              <div className="form-row" style={{ marginTop: "0.5rem" }}>
                <div
                  className="form-group checkbox-group"
                  style={{
                    flexDirection: "row",
                    alignItems: "center",
                    gap: "8px",
                  }}
                >
                  <input
                    type="checkbox"
                    id="isActiveState"
                    checked={isActiveState}
                    onChange={(e) => setIsActiveState(e.target.checked)}
                    style={{ width: "auto", margin: 0 }}
                  />
                  <label
                    htmlFor="isActiveState"
                    style={{ margin: 0, cursor: "pointer" }}
                  >
                    طالب نشط ومفعل في النظام
                  </label>
                </div>
              </div>
              <div className="modal-actions">
                <button
                  type="button"
                  className="btn btn-secondary"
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

      {/* Assign Halaqa Modal */}
      {showAssignModal && selectedStudent && (
        <div className="modal-overlay">
          <div className="modal-content glass-card">
            <div className="modal-header">
              <h2>
                تعيين حلقة للطالب: {selectedStudent.firstName}{" "}
                {selectedStudent.lastName}
              </h2>
              <button
                className="close-btn"
                onClick={() => setShowAssignModal(false)}
              >
                <X size={20} />
              </button>
            </div>
            <form onSubmit={handleAssign}>
              <div className="form-group">
                <label>اختر الحلقة *</label>
                <select
                  value={assignHalaqaId}
                  onChange={(e) => setAssignHalaqaId(e.target.value)}
                  required
                >
                  <option value="">-- اختر الحلقة --</option>
                  {halaqas
                    .filter((h) => h.isActive)
                    .map((h) => (
                      <option key={h.id} value={h.id}>
                        {h.name}
                      </option>
                    ))}
                </select>
              </div>
              <div className="form-group">
                <label>تاريخ الانضمام</label>
                <input
                  type="date"
                  value={assignJoinDate}
                  onChange={(e) => setAssignJoinDate(e.target.value)}
                  required
                />
              </div>
              <div className="modal-actions">
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={() => setShowAssignModal(false)}
                >
                  إلغاء
                </button>
                <button type="submit" className="btn btn-primary">
                  <UserCheck size={16} /> تعيين
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Link Guardian Modal */}
      {showLinkGuardianModal && selectedStudent && (
        <div className="modal-overlay">
          <div className="modal-content glass-card">
            <div className="modal-header">
              <h2>
                ربط ولي أمر بالطالب: {selectedStudent.firstName}{" "}
                {selectedStudent.lastName}
              </h2>
              <button
                className="close-btn"
                onClick={() => setShowLinkGuardianModal(false)}
              >
                <X size={20} />
              </button>
            </div>
            <form onSubmit={handleLinkGuardian}>
              <div className="form-group">
                <label>اختر ولي الأمر *</label>
                <select
                  value={assignGuardianId}
                  onChange={(e) => setAssignGuardianId(e.target.value)}
                  required
                >
                  <option value="">-- اختر ولي الأمر --</option>
                  {guardians.map((g) => (
                    <option key={g.id} value={g.id}>
                      {g.firstName} {g.lastName}
                    </option>
                  ))}
                </select>
              </div>

              <div className="form-row">
                <div className="form-group">
                  <label>صلة القرابة</label>
                  <select
                    value={relationshipType}
                    onChange={(e) =>
                      setRelationshipType(Number(e.target.value))
                    }
                  >
                    <option value={RelationshipType.Father}>أب</option>
                    <option value={RelationshipType.Mother}>أم</option>
                    <option value={RelationshipType.Brother}>أخ</option>
                    <option value={RelationshipType.Sister}>أخت</option>
                    <option value={RelationshipType.Uncle}>عم / خال</option>
                    <option value={RelationshipType.Aunt}>عمة / خالة</option>
                    <option value={RelationshipType.Other}>آخر</option>
                  </select>
                </div>
                <div
                  className="form-group checkbox-group"
                  style={{ justifyContent: "center" }}
                >
                  <label>
                    <input
                      type="checkbox"
                      checked={isPrimary}
                      onChange={(e) => setIsPrimary(e.target.checked)}
                    />
                    ولي الأمر الأساسي للتواصل
                  </label>
                </div>
              </div>

              <div className="modal-actions">
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={() => setShowLinkGuardianModal(false)}
                >
                  إلغاء
                </button>
                <button type="submit" className="btn btn-primary">
                  <UserPlus size={16} /> ربط ولي الأمر
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Student Details Modal */}
      {showDetailsModal && detailedStudent && (
        <div className="modal-overlay">
          <div className="modal-content glass-card student-details-modal">
            <div className="modal-header">
              <h2>
                بطاقة تفاصيل الطالب: {detailedStudent.firstName}{" "}
                {detailedStudent.lastName}
              </h2>
              <button
                className="close-btn"
                onClick={() => setShowDetailsModal(false)}
              >
                <X size={20} />
              </button>
            </div>

            <div className="details-grid">
              {/* Personal Info Card */}
              <div className="details-section personal-info">
                <h3>
                  <Info size={16} /> البيانات الشخصية
                </h3>
                <div className="info-list">
                  <div className="info-item">
                    <span className="label">الاسم بالكامل:</span>
                    <span className="value">
                      {detailedStudent.firstName} {detailedStudent.lastName}
                    </span>
                  </div>
                  <div className="info-item">
                    <span className="label">الجنس:</span>
                    <span className="value">
                      {detailedStudent.gender === Gender.Male ? "ذكر" : "أنثى"}
                    </span>
                  </div>
                  <div className="info-item">
                    <span className="label">تاريخ الميلاد:</span>
                    <span className="value">
                      {detailedStudent.dateOfBirth?.split("T")[0] || "—"}
                    </span>
                  </div>
                  <div className="info-item">
                    <span className="label">المستوى التعليمي:</span>
                    <span className="value">
                      <span className="level-badge">
                        {getLevelLabel(detailedStudent.level)}
                      </span>
                    </span>
                  </div>
                  <div className="info-item">
                    <span className="label">تاريخ التسجيل بالمركز:</span>
                    <span className="value">
                      {detailedStudent.enrollmentDate?.split("T")[0] || "—"}
                    </span>
                  </div>
                  <div className="info-item">
                    <span className="label">الحالة:</span>
                    <span
                      className={`status-pill ${detailedStudent.isActive ? "active" : "inactive"}`}
                    >
                      {detailedStudent.isActive ? "نشط" : "غير نشط"}
                    </span>
                  </div>
                </div>
              </div>

              {/* Guardians Card */}
              <div className="details-section guardians-info">
                <div className="section-title-row">
                  <h3>
                    <User size={16} /> أولياء الأمور وجهات الاتصال
                  </h3>
                  {canWrite && (
                    <button
                      className="btn btn-secondary btn-small"
                      onClick={() => {
                        setShowDetailsModal(false);
                        openLinkGuardian(detailedStudent);
                      }}
                    >
                      <UserPlus size={14} /> ربط ولي أمر
                    </button>
                  )}
                </div>
                <div className="guardians-list">
                  {!detailedStudent.guardians ||
                  detailedStudent.guardians.length === 0 ? (
                    <p className="empty-text">
                      لا يوجد أولياء أمور مرتبطين بهذا الطالب حالياً.
                    </p>
                  ) : (
                    detailedStudent.guardians.map((g) => (
                      <div
                        key={g.guardianId}
                        className={`guardian-card ${g.isPrimary ? "primary-link" : ""}`}
                      >
                        <div className="guardian-header">
                          <span className="name">{g.guardianName}</span>
                          <span className="relationship-tag">
                            {getRelationshipLabel(g.relationshipType)}
                          </span>
                          {g.isPrimary && (
                            <span className="primary-badge">أساسي</span>
                          )}
                        </div>
                        {g.phoneNumbers && g.phoneNumbers.length > 0 ? (
                          <div className="phone-badges">
                            {g.phoneNumbers.map((phone, idx) => (
                              <a
                                key={idx}
                                href={`tel:${phone}`}
                                className="phone-badge"
                                title="اتصل بولي الأمر"
                              >
                                <Phone size={12} /> {phone}
                              </a>
                            ))}
                          </div>
                        ) : (
                          <span className="text-muted text-xs">
                            لا يوجد أرقام مسجلة
                          </span>
                        )}
                      </div>
                    ))
                  )}
                </div>
              </div>

              {/* Halaqas Card */}
              <div className="details-section halaqas-info">
                <h3>
                  <BookOpen size={16} /> سجل الحلقات القرآنية
                </h3>
                <div className="halaqas-list">
                  {!detailedStudent.halaqas ||
                  detailedStudent.halaqas.length === 0 ? (
                    <p className="empty-text">
                      الطالب غير مسجل في أي حلقة حالياً.
                    </p>
                  ) : (
                    detailedStudent.halaqas.map((h) => (
                      <div
                        key={h.halaqaId}
                        className={`halaqa-history-item ${h.isCurrent ? "current" : "previous"}`}
                      >
                        <div className="halaqa-header">
                          <span className="name">{h.halaqaName}</span>
                          <span
                            className={`status-pill ${h.isCurrent ? "active" : "inactive"}`}
                          >
                            {h.isCurrent ? "نشط" : "سابق"}
                          </span>
                        </div>
                        <div className="dates">
                          <span>
                            تاريخ الانضمام: {h.joinDate?.split("T")[0]}
                          </span>
                          {h.leaveDate && (
                            <span>
                              تاريخ المغادرة: {h.leaveDate?.split("T")[0]}
                            </span>
                          )}
                        </div>
                      </div>
                    ))
                  )}
                </div>
              </div>
            </div>

            <div className="modal-actions" style={{ marginTop: "1.5rem" }}>
              <button
                type="button"
                className="btn btn-secondary"
                onClick={() => setShowDetailsModal(false)}
              >
                إغلاق
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default Students;
