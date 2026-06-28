import { useEffect, useState, useCallback } from "react";
import type {
  RecitationDto,
  RecordRecitationCommand,
  StudentDto,
  Surah,
} from "../types";
import { RecitationType } from "../types";
import operationsService from "../services/operationsService";
import studentService from "../services/studentService";
import surahService from "../services/surahService";
import useAuthStore from "../store/authStore";
import { Plus, X, Star, BookOpen } from "lucide-react";
import "./Recitation.css";

const recitationTypeLabels: Record<RecitationType, string> = {
  [RecitationType.NewMemorization]: "حفظ جديد",
  [RecitationType.Revision]: "مراجعة",
  [RecitationType.Test]: "اختبار",
  [RecitationType.Correction]: "تصحيح",
};

const Recitation = () => {
  const { hasRole, user } = useAuthStore();
  const canWrite = hasRole("Teacher"); // only teacher can record recitation
  const [students, setStudents] = useState<StudentDto[]>([]);
  const [surahs, setSurahs] = useState<Surah[]>([]);
  const [recitations, setRecitations] = useState<RecitationDto[]>([]);

  const [selectedStudentId, setSelectedStudentId] = useState("");
  const [loading, setLoading] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [viewDate, setViewDate] = useState(
    new Date().toISOString().split("T")[0],
  );

  // Form
  const [startingSurahId, setStartingSurahId] = useState("");
  const [endingSurahId, setEndingSurahId] = useState("");
  const [recitationDate, setRecitationDate] = useState(
    new Date().toISOString().split("T")[0],
  );
  const [type, setType] = useState<RecitationType>(
    RecitationType.NewMemorization,
  );
  const [startingAyah, setStartingAyah] = useState(1);
  const [endingAyah, setEndingAyah] = useState(1);
  const [grade, setGrade] = useState(10);
  const [notes, setNotes] = useState("");

  useEffect(() => {
    Promise.all([studentService.getAll(), surahService.getAll()]).then(
      ([s, su]) => {
        setStudents(s);
        setSurahs(su);
      },
    );
  }, []);

  const loadRecitations = useCallback(async () => {
    setLoading(true);
    try {
      const data =
        await operationsService.getRecitationsByStudent(selectedStudentId);
      setRecitations(data);
    } catch {
      setRecitations([]);
    } finally {
      setLoading(false);
    }
  }, [selectedStudentId]);

  useEffect(() => {
    if (selectedStudentId) {
      const runLoad = async () => {
        await loadRecitations();
      };
      void runLoad();
    }
  }, [selectedStudentId, loadRecitations]);

  const getDateKey = (dateString: string) =>
    new Date(dateString).toLocaleDateString("en-CA");

  const filteredRecitations = recitations
    .filter((r) => getDateKey(r.recitationDate) === viewDate)
    .sort(
      (a, b) =>
        new Date(b.recitationDate).getTime() -
        new Date(a.recitationDate).getTime(),
    );

  const handleOpenModal = () => {
    setStartingSurahId("");
    setEndingSurahId("");
    setRecitationDate(new Date().toISOString().split("T")[0]);
    setType(RecitationType.NewMemorization);
    setStartingAyah(1);
    setEndingAyah(1);
    setGrade(10);
    setNotes("");
    setShowModal(true);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStudentId || !startingSurahId || !endingSurahId) return;

    const teacherId = user?.userId || "00000000-0000-0000-0000-000000000000";

    const cmd: RecordRecitationCommand = {
      studentId: selectedStudentId,
      teacherId,
      startingSurahId,
      endingSurahId,
      halaqaId: null,
      recitationDate: new Date(recitationDate).toISOString(),
      type,
      startingAyah,
      endingAyah,
      grade,
      notes: notes || undefined,
    };

    try {
      await operationsService.recordRecitation(cmd);
      setShowModal(false);
      loadRecitations();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : String(err);
      alert(message || "فشل تسجيل التسميع");
    }
  };

  const getGradeColor = (g: number) => {
    if (g >= 9) return "grade-excellent";
    if (g >= 7) return "grade-good";
    if (g >= 5) return "grade-average";
    return "grade-poor";
  };

  const selectedStartingSurah = surahs.find((s) => s.id === startingSurahId);
  const selectedEndingSurah = surahs.find((s) => s.id === endingSurahId);

  return (
    <div className="recitation-page" style={{ direction: "rtl" }}>
      <div className="page-header">
        <div>
          <h1>سجل التسميع 🎙️</h1>
          <p>تسجيل جلسات التسميع، تتبع تقدم الطلاب في الحفظ والمراجعة.</p>
        </div>
      </div>

      <div className="recitation-controls glass-card">
        <div className="filter-group">
          <label>اختر الطالب</label>
          <select
            value={selectedStudentId}
            onChange={(e) => setSelectedStudentId(e.target.value)}
          >
            <option value="">-- اختر طالباً --</option>
            {students.map((s) => (
              <option key={s.id} value={s.id}>
                {s.firstName} {s.lastName}
              </option>
            ))}
          </select>
        </div>
        {selectedStudentId && (
          <div className="filter-group">
            <label>عرض حسب اليوم</label>
            <input
              type="date"
              value={viewDate}
              onChange={(e) => setViewDate(e.target.value)}
            />
          </div>
        )}
        {selectedStudentId && canWrite && (
          <button
            className="btn btn-primary btn-icon"
            onClick={handleOpenModal}
          >
            <Plus size={16} /> تسجيل جلسة تسميع
          </button>
        )}
      </div>

      {selectedStudentId && (
        <div className="recitations-list">
          {loading ? (
            <div className="loading-inline">
              <div className="spinner-sm" />
              <p>جاري تحميل السجل...</p>
            </div>
          ) : recitations.length === 0 ? (
            <div className="empty-state glass-card">
              <BookOpen size={40} className="empty-icon" />
              <p>لا توجد جلسات تسميع مسجلة لهذا الطالب.</p>
            </div>
          ) : filteredRecitations.length === 0 ? (
            <div className="empty-state glass-card">
              <BookOpen size={40} className="empty-icon" />
              <p>
                لا توجد جلسات تسميع لهذا اليوم (
                {new Date(viewDate).toLocaleDateString("ar-EG")}).
              </p>
            </div>
          ) : (
            <>
              <div className="daily-summary glass-card">
                <p>
                  عرض جلسات التسميع ليوم{" "}
                  <strong>
                    {new Date(viewDate).toLocaleDateString("ar-EG")}
                  </strong>
                </p>
                <p>
                  عدد الجلسات: <strong>{filteredRecitations.length}</strong>
                </p>
              </div>
              {filteredRecitations.map((r) => (
                <div key={r.id} className="recitation-card glass-card">
                  <div className="rec-header">
                    <div className="rec-surah">
                      <span className="surah-badge">
                        {r.surahNumber}. {r.surahNameArabic}
                      </span>
                      <span className="surah-badge">
                        إلى {r.endingSurahNumber}. {r.endingSurahNameArabic}
                      </span>
                      <span className="ayah-range">
                        آية {r.startingAyah} — آية {r.endingAyah}
                      </span>
                    </div>
                    <span className={`grade-badge ${getGradeColor(r.grade)}`}>
                      <Star size={12} /> {r.grade} / 10
                    </span>
                  </div>
                  <div className="rec-details">
                    <span className="type-tag">
                      {recitationTypeLabels[r.type]}
                    </span>
                    <span className="rec-teacher">👨‍🏫 {r.teacherName}</span>
                    <span className="rec-date">
                      📅{" "}
                      {new Date(r.recitationDate).toLocaleDateString("ar-EG")}
                    </span>
                    {r.halaqaName && (
                      <span className="rec-halaqa">🏫 {r.halaqaName}</span>
                    )}
                  </div>
                  {r.notes && <p className="rec-notes">{r.notes}</p>}
                </div>
              ))}
            </>
          )}
        </div>
      )}

      {!selectedStudentId && (
        <div className="empty-state glass-card">
          <BookOpen size={40} className="empty-icon" />
          <p>الرجاء اختيار طالب لعرض أو تسجيل جلسات التسميع.</p>
        </div>
      )}

      {showModal && (
        <div className="modal-overlay">
          <div className="modal-content glass-card">
            <div className="modal-header">
              <h2>تسجيل جلسة تسميع جديدة</h2>
              <button className="close-btn" onClick={() => setShowModal(false)}>
                <X size={20} />
              </button>
            </div>
            <form onSubmit={handleSubmit}>
              <div className="form-row">
                <div className="form-group">
                  <label>من سورة *</label>
                  <select
                    value={startingSurahId}
                    onChange={(e) => setStartingSurahId(e.target.value)}
                    required
                  >
                    <option value="">-- اختر سورة البداية --</option>
                    {surahs.map((s) => (
                      <option key={s.id} value={s.id}>
                        {s.number}. {s.nameArabic}
                      </option>
                    ))}
                  </select>
                </div>
                <div className="form-group">
                  <label>نوع التسميع</label>
                  <select
                    value={type}
                    onChange={(e) => setType(Number(e.target.value))}
                  >
                    <option value={RecitationType.NewMemorization}>
                      حفظ جديد
                    </option>
                    <option value={RecitationType.Revision}>مراجعة</option>
                    <option value={RecitationType.Test}>اختبار</option>
                    <option value={RecitationType.Correction}>تصحيح</option>
                  </select>
                </div>
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label>من آية</label>
                  <input
                    type="number"
                    min={1}
                    max={selectedStartingSurah?.ayahCount || 286}
                    value={startingAyah}
                    onChange={(e) => setStartingAyah(Number(e.target.value))}
                  />
                </div>
                <div className="form-group">
                  <label>إلى آية</label>
                  <input
                    type="number"
                    min={startingSurahId === endingSurahId ? startingAyah : 1}
                    max={selectedEndingSurah?.ayahCount || 286}
                    value={endingAyah}
                    onChange={(e) => setEndingAyah(Number(e.target.value))}
                  />
                </div>
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label>الدرجة (من 10)</label>
                  <input
                    type="number"
                    min={0}
                    max={10}
                    step={0.5}
                    value={grade}
                    onChange={(e) => setGrade(Number(e.target.value))}
                  />
                </div>
                <div className="form-group">
                  <label>التاريخ</label>
                  <input
                    type="date"
                    value={recitationDate}
                    onChange={(e) => setRecitationDate(e.target.value)}
                  />
                </div>
              </div>
              <div className="form-group">
                <label>إلى سورة *</label>
                <select
                  value={endingSurahId}
                  onChange={(e) => setEndingSurahId(e.target.value)}
                  required
                >
                  <option value="">-- اختر سورة النهاية --</option>
                  {surahs.map((s) => (
                    <option key={s.id} value={s.id}>
                      {s.number}. {s.nameArabic}
                    </option>
                  ))}
                </select>
              </div>
              <div className="form-group">
                <label>ملاحظات</label>
                <textarea
                  value={notes}
                  onChange={(e) => setNotes(e.target.value)}
                  placeholder="ملاحظات المعلم على الجلسة..."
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
                  حفظ الجلسة
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default Recitation;
