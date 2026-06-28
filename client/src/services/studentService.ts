import api from './api';
import type { StudentDto, CreateStudentCommand, UpdateStudentCommand } from '../types';

const studentService = {
  getAll: async (): Promise<StudentDto[]> => {
    const res = await api.get<StudentDto[]>('/students');
    return res.data;
  },

  getById: async (id: string): Promise<StudentDto> => {
    const res = await api.get<StudentDto>(`/students/${id}`);
    return res.data;
  },

  create: async (data: CreateStudentCommand): Promise<StudentDto> => {
    const res = await api.post<StudentDto>('/students', data);
    return res.data;
  },

  update: async (id: string, data: UpdateStudentCommand): Promise<StudentDto> => {
    const res = await api.put<StudentDto>(`/students/${id}`, data);
    return res.data;
  },

  delete: async (id: string): Promise<boolean> => {
    const res = await api.delete<boolean>(`/students/${id}`);
    return res.data;
  },

  assignHalaqa: async (id: string, halaqaId: string, joinDate: string): Promise<boolean> => {
    const res = await api.post<boolean>(`/students/${id}/halaqas`, {
      halaqaId,
      joinDate,
    });
    return res.data;
  },

  removeHalaqa: async (id: string, halaqaId: string, leaveDate: string): Promise<boolean> => {
    const res = await api.delete<boolean>(`/students/${id}/halaqas/${halaqaId}`, {
      params: { leaveDate },
    });
    return res.data;
  },
};

export default studentService;
