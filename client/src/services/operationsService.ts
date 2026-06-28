import api from './api';
import type {
  AttendanceDto,
  RecordAttendanceCommand,
  RecitationDto,
  RecordRecitationCommand,
  PreparationDto,
  RecordPreparationCommand,
} from '../types';

const operationsService = {
  recordAttendance: async (data: RecordAttendanceCommand): Promise<boolean> => {
    const res = await api.post<boolean>('/operations/attendance', data);
    return res.data;
  },

  getAttendance: async (halaqaId: string, date: string): Promise<AttendanceDto[]> => {
    const res = await api.get<AttendanceDto[]>('/operations/attendance', {
      params: { halaqaId, date },
    });
    return res.data;
  },

  recordRecitation: async (data: RecordRecitationCommand): Promise<RecitationDto> => {
    const res = await api.post<RecitationDto>('/operations/recitations', data);
    return res.data;
  },

  getRecitationsByStudent: async (studentId: string): Promise<RecitationDto[]> => {
    const res = await api.get<RecitationDto[]>(`/operations/recitations/student/${studentId}`);
    return res.data;
  },

  recordPreparation: async (data: RecordPreparationCommand): Promise<PreparationDto> => {
    const res = await api.post<PreparationDto>('/operations/preparations', data);
    return res.data;
  },

  getPreparationsByStudent: async (studentId: string): Promise<PreparationDto[]> => {
    const res = await api.get<PreparationDto[]>(`/operations/preparations/student/${studentId}`);
    return res.data;
  },
};

export default operationsService;
