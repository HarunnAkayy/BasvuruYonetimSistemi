import { createContext, useContext, useState, useCallback, type ReactNode } from 'react';
import { authApi } from '../api/authApi';
import type { LoginRequest } from '../types';

interface AuthContextType {
  isAuthenticated: boolean;
  userName: string | null;
  fullName: string | null;
  role: string | null;
  login: (request: LoginRequest) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [userName, setUserName] = useState<string | null>(localStorage.getItem('userName'));
  const [fullName, setFullName] = useState<string | null>(localStorage.getItem('fullName'));
  const [role, setRole] = useState<string | null>(localStorage.getItem('role'));

  const login = useCallback(async (request: LoginRequest) => {
    const response = await authApi.login(request);
    if (!response.success) throw new Error(response.message);

    const { accessToken, refreshToken, userName: un, fullName: fn, role: r } = response.data;
    localStorage.setItem('accessToken', accessToken);
    localStorage.setItem('refreshToken', refreshToken);
    localStorage.setItem('userName', un);
    localStorage.setItem('fullName', fn);
    localStorage.setItem('role', r);
    setUserName(un);
    setFullName(fn);
    setRole(r);
  }, []);

  const logout = useCallback(() => {
    localStorage.clear();
    setUserName(null);
    setFullName(null);
    setRole(null);
  }, []);

  return (
    <AuthContext.Provider value={{ isAuthenticated: !!userName, userName, fullName, role, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used within AuthProvider');
  return context;
}
