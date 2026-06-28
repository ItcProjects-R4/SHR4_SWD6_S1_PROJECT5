import { useEffect, useState, useCallback } from "react";
import type { NotificationDto } from "../types";
import { NotificationType } from "../types";
import notificationService from "../services/notificationService";
import useAuthStore from "../store/authStore";
import {
  Bell,
  Check,
  CheckCheck,
  Trash2,
  Info,
  AlertTriangle,
  Star,
  Calendar,
  Trophy,
  Users,
} from "lucide-react";
import "./Notifications.css";

const typeLabels: Record<NotificationType, string> = {
  [NotificationType.General]: "عام",
  [NotificationType.AbsenceAlert]: "تنبيه غياب",
  [NotificationType.RecitationExcellent]: "تسميع ممتاز",
  [NotificationType.ActivityInvitation]: "دعوة لنشاط",
  [NotificationType.AchievementAwarded]: "إنجاز جديد",
  [NotificationType.CommitteeMembership]: "عضوية لجنة",
  [NotificationType.Reminder]: "تذكير",
};

const typeIcons: Record<NotificationType, React.ReactNode> = {
  [NotificationType.General]: <Info size={16} />,
  [NotificationType.AbsenceAlert]: <AlertTriangle size={16} />,
  [NotificationType.RecitationExcellent]: <Star size={16} />,
  [NotificationType.ActivityInvitation]: <Calendar size={16} />,
  [NotificationType.AchievementAwarded]: <Trophy size={16} />,
  [NotificationType.CommitteeMembership]: <Users size={16} />,
  [NotificationType.Reminder]: <Bell size={16} />,
};

const typeColors: Record<NotificationType, string> = {
  [NotificationType.General]: "#94a3b8",
  [NotificationType.AbsenceAlert]: "#f87171",
  [NotificationType.RecitationExcellent]: "#34d399",
  [NotificationType.ActivityInvitation]: "#60a5fa",
  [NotificationType.AchievementAwarded]: "#fbbf24",
  [NotificationType.CommitteeMembership]: "#818cf8",
  [NotificationType.Reminder]: "#a78bfa",
};

const Notifications = () => {
  const { user } = useAuthStore();
  const [notifications, setNotifications] = useState<NotificationDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [filter, setFilter] = useState<"all" | "unread">("all");

  const fetchNotifications = useCallback(async () => {
    if (!user?.userId) return;
    setLoading(true);
    try {
      const data = await notificationService.getMyNotifications();
      setNotifications(data);
    } catch {
      setNotifications([]);
    } finally {
      setLoading(false);
    }
  }, [user?.userId]);

  useEffect(() => {
    const loadNotifications = async () => {
      await fetchNotifications();
    };

    void loadNotifications();
  }, [fetchNotifications]);

  const handleMarkRead = async (id: string) => {
    await notificationService.markAsRead(id);
    setNotifications((prev) =>
      prev.map((n) => (n.id === id ? { ...n, isRead: true } : n)),
    );
  };

  const handleMarkAllRead = async () => {
    if (!user?.userId) return;
    await notificationService.markAllAsRead(user.userId);
    setNotifications((prev) => prev.map((n) => ({ ...n, isRead: true })));
  };

  const handleDelete = async (id: string) => {
    await notificationService.delete(id);
    setNotifications((prev) => prev.filter((n) => n.id !== id));
  };

  const displayed =
    filter === "unread"
      ? notifications.filter((n) => !n.isRead)
      : notifications;
  const unreadCount = notifications.filter((n) => !n.isRead).length;

  if (loading)
    return (
      <div className="loading-container">
        <div className="spinner" />
        <p>جاري تحميل الإشعارات...</p>
      </div>
    );

  return (
    <div className="notifications-page" style={{ direction: "rtl" }}>
      <div className="page-header">
        <div>
          <h1>الإشعارات 🔔</h1>
          <p>جميع التنبيهات والإشعارات المرسلة إليك.</p>
        </div>
        {unreadCount > 0 && (
          <button
            className="btn btn-outline btn-icon"
            onClick={handleMarkAllRead}
          >
            <CheckCheck size={16} /> تحديد الكل كمقروء
          </button>
        )}
      </div>

      <div className="notif-tabs">
        <button
          className={`tab-btn ${filter === "all" ? "active" : ""}`}
          onClick={() => setFilter("all")}
        >
          الكل ({notifications.length})
        </button>
        <button
          className={`tab-btn ${filter === "unread" ? "active" : ""}`}
          onClick={() => setFilter("unread")}
        >
          غير مقروءة{" "}
          {unreadCount > 0 && (
            <span className="unread-badge">{unreadCount}</span>
          )}
        </button>
      </div>

      <div className="notif-list">
        {displayed.length === 0 ? (
          <div className="empty-state glass-card">
            <Bell size={40} className="empty-icon" />
            <p>
              {filter === "unread"
                ? "لا توجد إشعارات غير مقروءة."
                : "لا توجد إشعارات حتى الآن."}
            </p>
          </div>
        ) : (
          displayed.map((n) => (
            <div
              key={n.id}
              className={`notif-item glass-card ${!n.isRead ? "unread" : ""}`}
              style={
                { "--notif-color": typeColors[n.type] } as React.CSSProperties
              }
            >
              <div
                className="notif-icon"
                style={{
                  background: `${typeColors[n.type]}15`,
                  color: typeColors[n.type],
                }}
              >
                {typeIcons[n.type]}
              </div>
              <div className="notif-body">
                <div className="notif-header-row">
                  <strong className="notif-title">{n.title}</strong>
                  <span
                    className="notif-type-tag"
                    style={{
                      background: `${typeColors[n.type]}15`,
                      color: typeColors[n.type],
                    }}
                  >
                    {typeLabels[n.type]}
                  </span>
                </div>
                <p className="notif-message">{n.message}</p>
                <span className="notif-date">
                  {new Date(n.createdAt).toLocaleString("ar-EG")}
                </span>
              </div>
              <div className="notif-actions">
                {!n.isRead && (
                  <button
                    className="notif-action-btn read"
                    onClick={() => handleMarkRead(n.id)}
                    title="تحديد كمقروء"
                  >
                    <Check size={15} />
                  </button>
                )}
                <button
                  className="notif-action-btn delete"
                  onClick={() => handleDelete(n.id)}
                  title="حذف"
                >
                  <Trash2 size={15} />
                </button>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
};

export default Notifications;
