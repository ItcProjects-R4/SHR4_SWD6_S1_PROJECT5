import { create } from 'zustand';
import type { CurrentUser, UserRole } from '../types';

interface AuthState {
  user: CurrentUser | null;
  pendingEmail: string | null; // email waiting for OTP verification
  isAuthenticated: boolean;

  setAuth: (user: CurrentUser) => void;
  setPendingEmail: (email: string) => void;
  clearPendingEmail: () => void;
  logout: () => void;
  hasRole: (role: UserRole) => boolean;
}

// Rehydrate from localStorage on store init (user info only, token is in httpOnly cookie)
const storedUser = localStorage.getItem('halaqa_user');

const parseStoredUser = (): CurrentUser | null => {
  try {
    return storedUser ? JSON.parse(storedUser) : null;
  } catch {
    return null;
  }
};

const useAuthStore = create<AuthState>((set, get) => ({
  user: parseStoredUser(),
  pendingEmail: null,
  isAuthenticated: !!storedUser,

  setAuth: (user) => {
    localStorage.setItem('halaqa_user', JSON.stringify(user));
    set({ user, isAuthenticated: true });
  },

  setPendingEmail: (email) => {
    set({ pendingEmail: email });
  },

  clearPendingEmail: () => {
    set({ pendingEmail: null });
  },

  logout: () => {
    localStorage.removeItem('halaqa_user');
    set({ user: null, isAuthenticated: false, pendingEmail: null });
  },

  hasRole: (role: UserRole) => {
    return get().user?.roles.includes(role) ?? false;
  },
}));

export default useAuthStore;
