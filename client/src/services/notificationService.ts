import api from "./api";
import type {
  NotificationDto,
  SendNotificationCommand,
  NotificationType,
} from "../types";

const notificationService = {
  send: async (data: SendNotificationCommand): Promise<NotificationDto> => {
    const res = await api.post<NotificationDto>("/notifications", data);
    return res.data;
  },

  sendBulk: async (data: {
    userIds: string[];
    title: string;
    message: string;
    type: NotificationType;
  }): Promise<NotificationDto[]> => {
    const res = await api.post<NotificationDto[]>("/notifications/bulk", data);
    return res.data;
  },

  getByUser: async (userId: string): Promise<NotificationDto[]> => {
    const res = await api.get<NotificationDto[]>(
      `/notifications/user/${userId}`,
    );
    return res.data;
  },

  getAll: async (): Promise<NotificationDto[]> => {
    const res = await api.get<NotificationDto[]>("/notifications");
    return res.data;
  },

  getUnreadCount: async (userId: string): Promise<number> => {
    const res = await api.get<{ count: number }>(
      `/notifications/user/${userId}/unread-count`,
    );
    return res.data.count;
  },

  getMyNotifications: async (): Promise<NotificationDto[]> => {
    const res = await api.get<NotificationDto[]>("/notifications/me");
    return res.data;
  },

  getMyUnreadCount: async (): Promise<number> => {
    const res = await api.get<{ count: number }>(
      "/notifications/me/unread-count",
    );
    return res.data.count;
  },

  markAsRead: async (id: string): Promise<boolean> => {
    const res = await api.patch<boolean>(`/notifications/${id}/read`);
    return res.data;
  },

  markAllAsRead: async (userId: string): Promise<boolean> => {
    const res = await api.patch<boolean>(
      `/notifications/user/${userId}/read-all`,
    );
    return res.data;
  },

  markAllAsReadAll: async (): Promise<boolean> => {
    const res = await api.patch<boolean>("/notifications/read-all");
    return res.data;
  },

  delete: async (id: string): Promise<boolean> => {
    const res = await api.delete<boolean>(`/notifications/${id}`);
    return res.data;
  },
};

export default notificationService;
