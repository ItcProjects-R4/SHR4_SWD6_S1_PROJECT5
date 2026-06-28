import { useEffect, useState, useCallback } from "react";
import type {
  AttendanceDto,
  HalaqaDto,
  StudentAttendanceInput,
} from "../types";
import { AttendanceStatus } from "../types";
import operationsService from "../services/operationsService";
import halaqaService from "../services/halaqaService";
import useAuthStore from "../store/authStore";
import {
  ClipboardList,
  CheckCircle,
  X,
  Clock,
  ShieldX,
  RefreshCw,
} from "lucide-react";
import "./Attendance.css";

const statusLabels: Record<AttendanceStatus, string> = {
  [AttendanceStatus.Present]: "حاضر",
  [AttendanceStatus.Absent]: "غائب",
  [AttendanceStatus.Late]: "متأخر",
  [AttendanceStatus.Excused]: "معذور",
};

const statusIcons: Record<AttendanceStatus, React.ReactNode> = {
  [AttendanceStatus.Present]: <CheckCircle size={15} />,
  [AttendanceStatus.Absent]: <X size={15} />,
  [AttendanceStatus.Late]: <Clock size={15} />,
  [AttendanceStatus.Excused]: <ShieldX size={15} />,
};

const Attendance = () => {
  const { hasRole } = useAuthStore();
  const isTeacher = hasRole("Teacher");
  const canWrite = isTeacher; // only teacher can record attendance
  const [halaqas, setHalaqas] = useState<HalaqaDto[]>([]);
  const [selectedHalaqaId, setSelectedHalaqaId] = useState("");
  const [selectedDate, setSelectedDate] = useState(
    new Date().toISOString().split("T")[0],
  );
  const [attendance, setAttendance] = useState<AttendanceDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  // Draft edits for students not yet submitted
  const [draftStatus, setDraftStatus] = useState<
    Record<string, AttendanceStatus>
  >({});
  const [draftNotes, setDraftNotes] = useState<Record<string, string>>({});

  const loadAttendance = useCallback(async () => {
    setLoading(true);
    try {
      const data = await operationsService.getAttendance(
        selectedHalaqaId,
        selectedDate,
      );
      setAttendance(data);

      // Pre-fill drafts from existing records
      const statusMap: Record<string, AttendanceStatus> = {};
      const notesMap: Record<string, string> = {};
      data.forEach((a) => {
        statusMap[a.studentId] = a.status;
        notesMap[a.studentId] = a.notes || "";
      });
      setDraftStatus(statusMap);
      setDraftNotes(notesMap);
    } catch {
      setAttendance([]);
    } finally {
      setLoading(false);
    }
  }, [selectedHalaqaId, selectedDate]);

  useEffect(() => {
    halaqaService.getAll().then(setHalaqas).catch(console.error);
  }, []);

  useEffect(() => {
    if (selectedHalaqaId && selectedDate) {
      const runLoad = async () => {
        await loadAttendance();
      };
      void runLoad();
    }
  }, [selectedHalaqaId, selectedDate, loadAttendance]);

  const selectedHalaqa = halaqas.find((h) => h.id === selectedHalaqaId);
  const currentStudents =
    selectedHalaqa?.students.filter((s) => s.isCurrent) ?? [];

  const getStudentAttendanceStatus = (
    studentId: string,
  ): AttendanceStatus | undefined => {
    const existingStatus = draftStatus[studentId];
    if (existingStatus !== undefined) {
      return existingStatus;
    }

    return canWrite ? AttendanceStatus.Present : undefined;
  };

  const handleSubmitAttendance = async () => {
    if (!selectedHalaqaId || currentStudents.length === 0) return;

    // Find teacher linked to this user — we use the first active teacher for now
    // In a real system we'd query the teacher profile from user ID
    const studentInputs: StudentAttendanceInput[] = currentStudents.map(
      (s) => ({
        studentId: s.studentId,
        status: draftStatus[s.studentId] ?? AttendanceStatus.Present,
        notes: draftNotes[s.studentId] || undefined,
      }),
    );

    // Use first teacher from halaqa or a placeholder GUID for now
    const teacherRecord = selectedHalaqa?.teachers.find((t) => t.isActive);
    if (!teacherRecord) {
      alert("لا يوجد معلم مسجل لهذه الحلقة. يرجى تعيين معلم أولاً.");
      return;
    }

    setSubmitting(true);
    try {
      await operationsService.recordAttendance({
        halaqaId: selectedHalaqaId,
        attendanceDate: selectedDate,
        recordedByTeacherId: teacherRecord.teacherId,
        students: studentInputs,
      });
      await loadAttendance();
      alert("تم تسجيل الحضور بنجاح!");
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل تسجيل الحضور");
    } finally {
      setSubmitting(false);
    }
  };

  const presentCount = canWrite
    ? currentStudents.filter(
        (s) =>
          (getStudentAttendanceStatus(s.studentId) ??
            AttendanceStatus.Present) === AttendanceStatus.Present,
      ).length
    : attendance.filter((a) => a.status === AttendanceStatus.Present).length;
  const absentCount = canWrite
    ? currentStudents.filter(
        (s) =>
          (getStudentAttendanceStatus(s.studentId) ??
            AttendanceStatus.Present) === AttendanceStatus.Absent,
      ).length
    : attendance.filter((a) => a.status === AttendanceStatus.Absent).length;
  const lateCount = canWrite
    ? currentStudents.filter(
        (s) =>
          (getStudentAttendanceStatus(s.studentId) ??
            AttendanceStatus.Present) === AttendanceStatus.Late,
      ).length
    : attendance.filter((a) => a.status === AttendanceStatus.Late).length;

  return (
    <div className="attendance-page" style={{ direction: "rtl" }}>
      <div className="page-header">
        <div>
          <h1>سجل الحضور 📋</h1>
          <p>تسجيل حضور وغياب الطلاب يومياً لكل حلقة قرآنية.</p>
        </div>
      </div>

      <div className="attendance-filter glass-card">
        <div className="filter-group">
          <label>الحلقة</label>
          <select
            value={selectedHalaqaId}
            onChange={(e) => setSelectedHalaqaId(e.target.value)}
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
        <div className="filter-group">
          <label>التاريخ</label>
          <input
            type="date"
            value={selectedDate}
            onChange={(e) => setSelectedDate(e.target.value)}
          />
        </div>
        <button
          className="btn btn-outline btn-icon"
          onClick={loadAttendance}
          disabled={!selectedHalaqaId}
        >
          <RefreshCw size={15} /> تحديث
        </button>
      </div>

      {selectedHalaqaId && currentStudents.length > 0 && (
        <>
          <div className="attendance-stats">
            <div className="stat-chip present">
              <CheckCircle size={14} /> حاضر: {presentCount}
            </div>
            <div className="stat-chip absent">
              <X size={14} /> غائب: {absentCount}
            </div>
            <div className="stat-chip late">
              <Clock size={14} /> متأخر: {lateCount}
            </div>
          </div>

          <div className="attendance-table-wrapper">
            {loading ? (
              <div className="loading-inline">
                <div className="spinner-sm" />
                <p>جاري التحميل...</p>
              </div>
            ) : (
              <table className="data-table">
                <thead>
                  <tr>
                    <th>اسم الطالب</th>
                    <th>الحالة</th>
                    {canWrite && <th>ملاحظات</th>}
                  </tr>
                </thead>
                <tbody>
                  {currentStudents.map((s) => {
                    const status = getStudentAttendanceStatus(s.studentId);
                    return (
                      <tr key={s.studentId}>
                        <td>
                          <div className="student-name-cell">
                            <div className="avatar">
                              {s.studentName.charAt(0)}
                            </div>
                            <span>{s.studentName}</span>
                          </div>
                        </td>
                        <td>
                          {canWrite ? (
                            <div className="status-buttons">
                              {(
                                [
                                  AttendanceStatus.Present,
                                  AttendanceStatus.Absent,
                                  AttendanceStatus.Late,
                                  AttendanceStatus.Excused,
                                ] as AttendanceStatus[]
                              ).map((st) => (
                                <button
                                  key={st}
                                  className={`status-btn status-${st} ${status === st ? "selected" : ""}`}
                                  onClick={() =>
                                    setDraftStatus((prev) => ({
                                      ...prev,
                                      [s.studentId]: st,
                                    }))
                                  }
                                >
                                  {statusIcons[st]}
                                  {statusLabels[st]}
                                </button>
                              ))}
                            </div>
                          ) : status !== undefined ? (
                            <span className={`status-pill status-${status}`}>
                              {statusIcons[status]} {statusLabels[status]}
                            </span>
                          ) : (
                            <span className="status-pill status-unrecorded">
                              غير مسجل
                            </span>
                          )}
                        </td>
                        {canWrite && (
                          <td>
                            <input
                              className="notes-input"
                              type="text"
                              placeholder="ملاحظة (اختياري)"
                              value={draftNotes[s.studentId] || ""}
                              onChange={(e) =>
                                setDraftNotes((prev) => ({
                                  ...prev,
                                  [s.studentId]: e.target.value,
                                }))
                              }
                            />
                          </td>
                        )}
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            )}
          </div>

          {canWrite && (
            <div className="submit-row">
              <button
                className="btn btn-primary btn-icon"
                onClick={handleSubmitAttendance}
                disabled={submitting}
              >
                <ClipboardList size={17} />
                {submitting ? "جاري الحفظ..." : "حفظ سجل الحضور"}
              </button>
            </div>
          )}
        </>
      )}

      {selectedHalaqaId && currentStudents.length === 0 && !loading && (
        <div className="empty-state glass-card">
          <p>لا يوجد طلاب مسجلون حالياً في هذه الحلقة.</p>
        </div>
      )}

      {!selectedHalaqaId && (
        <div className="empty-state glass-card">
          <ClipboardList size={40} className="empty-icon" />
          <p>الرجاء اختيار حلقة وتاريخ لعرض سجل الحضور أو تسجيله.</p>
        </div>
      )}
    </div>
  );
};

export default Attendance;
