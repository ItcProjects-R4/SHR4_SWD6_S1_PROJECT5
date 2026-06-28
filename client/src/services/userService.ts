import api from './api';
import type { UserAdminDto, UserProfileDto } from '../types';

export interface CreateUserPayload {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  password?: string;
  role: 'Teacher' | 'Student' | 'Guardian' | 'Admin';
}

const userService = {
  getAll: async (): Promise<UserAdminDto[]> => {
    const res = await api.get<UserAdminDto[]>('/users');
    return res.data;
  },

  createUser: async (data: CreateUserPayload): Promise<UserAdminDto> => {
    const res = await api.post<UserAdminDto>('/users/create', data);
    return res.data;
  },

  toggleStatus: async (id: string): Promise<boolean> => {
    const res = await api.put<boolean>(`/users/${id}/toggle-status`);
    return res.data;
  },

  updateRoles: async (id: string, roleNames: string[]): Promise<boolean> => {
    const res = await api.put<boolean>(`/users/${id}/roles`, roleNames);
    return res.data;
  },

  delete: async (id: string): Promise<boolean> => {
    const res = await api.delete<boolean>(`/users/${id}`);
    return res.data;
  },

  getProfile: async (): Promise<UserProfileDto> => {
    const res = await api.get<UserProfileDto>('/users/profile');
    return res.data;
  },
};

export default userService;
