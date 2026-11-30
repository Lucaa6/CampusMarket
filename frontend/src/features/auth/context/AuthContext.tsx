import { createContext, useContext, useState, type ReactNode } from 'react';
import { authApi } from '../api/authApi';
import type { AuthUser, LoginRequest, RegisterRequest } from '../types/auth.types';
import { AUTH_TOKEN_KEY, httpRequest } from '../../../shared/api/httpClient';

const AUTH_USER_KEY = 'campusmarket_user';

interface AuthContextValue {
    user: AuthUser | null;
    token: string | null;
    isAuthenticated: boolean;
    login: (data: LoginRequest) => Promise<void>;
    register: (data: RegisterRequest) => Promise<void>;
    logout: () => void;
    updateCurrentUser: (patch: Partial<AuthUser>) => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

function parseJwtPayload(token: string): Record<string, string> {
    try {
        const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
        return JSON.parse(atob(base64)) as Record<string, string>;
    } catch {
        return {};
    }
}

export function AuthProvider({ children }: { children: ReactNode }) {
    const [token, setToken] = useState<string | null>(() =>
        localStorage.getItem(AUTH_TOKEN_KEY)
    );
    const [user, setUser] = useState<AuthUser | null>(() => {
        const raw = localStorage.getItem(AUTH_USER_KEY);
        return raw ? (JSON.parse(raw) as AuthUser) : null;
    });

    const login = async (data: LoginRequest) => {
        const res = await authApi.login(data);

        if (!res?.token) {
            throw new Error('Email sau parolă incorectă.');
        }

        const claims = parseJwtPayload(res.token);

        const id =
            res.memberId ||
            claims['sub'] ||
            claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ||
            '';

        const email =
            res.email ||
            claims['email'] ||
            claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] ||
            data.email;

        const rawName =
            res.firstName ||
            claims['given_name'] ||
            claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname'];

        let firstName = rawName && !rawName.includes('@') ? rawName : undefined;

        localStorage.setItem(AUTH_TOKEN_KEY, res.token);

        if (!firstName) {
            try {
                const membersRes = await httpRequest<
                    | Array<{ id: string; email: string; firstName?: string }>
                    | { items?: Array<{ id: string; email: string; firstName?: string }> }
                >('/members');

                const members = Array.isArray(membersRes)
                    ? membersRes
                    : (membersRes?.items ?? []);

                const current = members.find(
                    (m) =>
                        (id && m.id === id) ||
                        m.email.toLowerCase() === email.toLowerCase()
                );
                if (current?.firstName) {
                    firstName = current.firstName;
                }
            } catch {
                // fallback pe email dacă /members eșuează
            }
        }

        const authUser: AuthUser = { id, email, firstName };

        localStorage.setItem(AUTH_USER_KEY, JSON.stringify(authUser));
        setToken(res.token);
        setUser(authUser);
    };

    const register = async (data: RegisterRequest) => {
        await authApi.register(data);
    };

    const logout = () => {
        localStorage.removeItem(AUTH_TOKEN_KEY);
        localStorage.removeItem(AUTH_USER_KEY);
        setToken(null);
        setUser(null);
    };

    const updateCurrentUser = (patch: Partial<AuthUser>) => {
        setUser((prev) => {
            if (!prev) return prev;
            const next = { ...prev, ...patch };
            localStorage.setItem(AUTH_USER_KEY, JSON.stringify(next));
            return next;
        });
    };

    return (
        <AuthContext.Provider
            value={{ user, token, isAuthenticated: !!token, login, register, logout, updateCurrentUser }}
        >
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const ctx = useContext(AuthContext);
    if (!ctx) throw new Error('useAuth trebuie folosit în interiorul AuthProvider');
    return ctx;
}