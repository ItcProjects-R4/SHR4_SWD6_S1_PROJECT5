import api from './api';
import type { TeacherDto } from '../types';

const teacherService = {
  getAll: async (): Promise<TeacherDto[]> => {
    const res = await api.get<TeacherDto[]>('/teachers');
    return res.data;
  },

  getById: async (id: string): Promise<TeacherDto> => {
    const res = await api.get<TeacherDto>(`/teachers/${id}`);
    return res.data;
  },

  create: async (data: Partial<TeacherDto>): Promise<TeacherDto> => {
    const res = await api.post<TeacherDto>('/teachers', data);
    return res.data;
  },

  update: async (id: string, data: Partial<TeacherDto>): Promise<TeacherDto> => {
    const res = await api.put<TeacherDto>(`/teachers/${id}`, data);
    return res.data;
  },

  delete: async (id: string): Promise<boolean> => {
    const res = await api.delete<boolean>(`/teachers/${id}`);
    return res.data;
  },
};

export default teacherService;
