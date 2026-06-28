import api from './api';
import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  VerifyEmailRequest,
  ForgotPasswordRequest,
  ResetPasswordRequest,
} from '../types';

const authService = {
  register: async (data: RegisterRequest): Promise<AuthResponse> => {
    const res = await api.post<AuthResponse>('/auth/register', data);
    return res.data;
  },

  login: async (data: LoginRequest): Promise<AuthResponse> => {
    const res = await api.post<AuthResponse>('/auth/login', data);
    return res.data;
  },

  verifyEmail: async (data: VerifyEmailRequest): Promise<AuthResponse> => {
    const res = await api.post<AuthResponse>('/auth/verify-email', data);
    return res.data;
  },

  resendOtp: async (email: string): Promise<boolean> => {
    const res = await api.post<boolean>('/auth/resend-otp', { email });
    return res.data;
  },

  forgotPassword: async (data: ForgotPasswordRequest): Promise<boolean> => {
    const res = await api.post<boolean>('/auth/forgot-password', data);
    return res.data;
  },

  resetPassword: async (data: ResetPasswordRequest): Promise<boolean> => {
    const res = await api.post<boolean>('/auth/reset-password', data);
    return res.data;
  },

  logout: async (): Promise<{ message: string }> => {
    const res = await api.post<{ message: string }>('/auth/logout');
    return res.data;
  },
};

export default authService;
