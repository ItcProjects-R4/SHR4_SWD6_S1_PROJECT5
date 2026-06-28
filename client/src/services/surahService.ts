import api from './api';
import type { Surah } from '../types';

const surahService = {
  getAll: async (): Promise<Surah[]> => {
    const res = await api.get<Surah[]>('/surahs');
    return res.data;
  },
};

export default surahService;
