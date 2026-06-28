import api from './api';
import type { StudentAchievementDto, CreateAchievementCommand, UpdateAchievementCommand } from '../types';

const achievementService = {
  getAll: async (): Promise<StudentAchievementDto[]> => {
    const res = await api.get<StudentAchievementDto[]>('/achievements');
    return res.data;
  },

  getById: async (id: string): Promise<StudentAchievementDto> => {
    const res = await api.get<StudentAchievementDto>(`/achievements/${id}`);
    return res.data;
  },

  getByStudent: async (studentId: string): Promise<StudentAchievementDto[]> => {
    const res = await api.get<StudentAchievementDto[]>(`/achievements/student/${studentId}`);
    return res.data;
  },

  create: async (data: CreateAchievementCommand): Promise<StudentAchievementDto> => {
    const res = await api.post<StudentAchievementDto>('/achievements', data);
    return res.data;
  },

  update: async (id: string, data: UpdateAchievementCommand): Promise<StudentAchievementDto> => {
    const res = await api.put<StudentAchievementDto>(`/achievements/${id}`, data);
    return res.data;
  },

  delete: async (id: string): Promise<boolean> => {
    const res = await api.delete<boolean>(`/achievements/${id}`);
    return res.data;
  },
};

export default achievementService;
