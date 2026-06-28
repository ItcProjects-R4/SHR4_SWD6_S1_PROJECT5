import axios from 'axios';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5018/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  withCredentials: true, // Important for cookies - allows sending/receiving cookies
});

// Flag to prevent multiple simultaneous redirects
let isRedirectingToLogin = false;

// Response Interceptor: Handle 401 Unauthorized globally
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401 && !isRedirectingToLogin) {
      isRedirectingToLogin = true;
      // Clear auth state from localStorage before redirecting
      // to avoid redirect loop (ProtectedRoute would redirect back to dashboard)
      localStorage.removeItem('halaqa_user');
      window.location.replace('/login');
    }
    const message =
      error.response?.data?.message || 'حدث خطأ ما، يرجى المحاولة مرة أخرى.';
    return Promise.reject(new Error(message));
  }
);

export default api;
