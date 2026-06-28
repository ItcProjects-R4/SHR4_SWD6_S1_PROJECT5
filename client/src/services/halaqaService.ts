import api from './api';
import type { HalaqaDto, CreateHalaqaCommand, UpdateHalaqaCommand, HalaqaTeacherRole } from '../types';

const halaqaService = {
  getAll: async (): Promise<HalaqaDto[]> => {
    const res = await api.get<HalaqaDto[]>('/halaqas');
    return res.data;
  },

  getById: async (id: string): Promise<HalaqaDto> => {
    const res = await api.get<HalaqaDto>(`/halaqas/${id}`);
    return res.data;
  },

  create: async (data: CreateHalaqaCommand): Promise<HalaqaDto> => {
    const res = await api.post<HalaqaDto>('/halaqas', data);
    return res.data;
  },

  update: async (id: string, data: UpdateHalaqaCommand): Promise<HalaqaDto> => {
    const res = await api.put<HalaqaDto>(`/halaqas/${id}`, data);
    return res.data;
  },

  delete: async (id: string): Promise<boolean> => {
    const res = await api.delete<boolean>(`/halaqas/${id}`);
    return res.data;
  },

  assignTeacher: async (id: string, teacherId: string, role: HalaqaTeacherRole, startDate: string): Promise<boolean> => {
    const res = await api.post<boolean>(`/halaqas/${id}/teachers`, {
      teacherId,
      role,
      startDate,
    });
    return res.data;
  },

  removeTeacher: async (id: string, teacherId: string, leaveDate: string): Promise<boolean> => {
    const res = await api.delete<boolean>(`/halaqas/${id}/teachers/${teacherId}`, {
      params: { leaveDate },
    });
    return res.data;
  },
};

export default halaqaService;
