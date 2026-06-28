import api from './api';
import type { GuardianDto, RelationshipType } from '../types';

const guardianService = {
  getAll: async (): Promise<GuardianDto[]> => {
    const res = await api.get<GuardianDto[]>('/guardians');
    return res.data;
  },

  getById: async (id: string): Promise<GuardianDto> => {
    const res = await api.get<GuardianDto>(`/guardians/${id}`);
    return res.data;
  },

  create: async (data: { firstName: string; lastName: string; dateOfBirth: string; phoneNumbers?: string[] }): Promise<GuardianDto> => {
    const res = await api.post<GuardianDto>('/guardians', data);
    return res.data;
  },

  assignStudent: async (
    guardianId: string,
    studentId: string,
    relationshipType: RelationshipType,
    isPrimary: boolean
  ): Promise<boolean> => {
    const res = await api.post<boolean>(`/guardians/${guardianId}/students`, {
      studentId,
      relationshipType,
      isPrimary,
    });
    return res.data;
  },
};

export default guardianService;
