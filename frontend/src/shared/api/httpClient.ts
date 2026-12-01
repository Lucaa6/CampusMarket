import { ApiError, type ProblemDetails } from './problemDetails';

const BASE_URL = import.meta.env.VITE_API_BASE_URL as string;
export const AUTH_TOKEN_KEY = 'campusmarket_token';
export const AUTH_USER_KEY = 'campusmarket_user';

interface RequestOptions extends Omit<RequestInit, 'body'> {
    body?: unknown;
}

export async function httpRequest<T>(
    endpoint: string,
    options: RequestOptions = {}
): Promise<T> {
    const token = localStorage.getItem(AUTH_TOKEN_KEY);

    const headers: Record<string, string> = {
        'Content-Type': 'application/json',
        ...(options.headers as Record<string, string>),
    };

    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }

    const response = await fetch(`${BASE_URL}${endpoint}`, {
        ...options,
        headers,
        body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
    });

    if (!response.ok) {
        const rawText = await response.text().catch(() => '');
        let problem: ProblemDetails | undefined;
        try {
            problem = rawText ? (JSON.parse(rawText) as ProblemDetails) : undefined;
        } catch {
            // răspunsul nu e JSON, îl trimitem ca rawText
        }

        // Un 401 pe un request autentificat (nu pe login) înseamnă că sesiunea a
        // expirat sau tokenul nu mai e valid — nu credențiale greșite. Curățăm tokenul
        // ca UI-ul să nu mai pară „logat" și dăm un mesaj corect, nu „email/parolă incorectă".
        const isLoginRequest = endpoint.includes('/members/login');
        if (response.status === 401 && token && !isLoginRequest) {
            localStorage.removeItem(AUTH_TOKEN_KEY);
            localStorage.removeItem(AUTH_USER_KEY);
            throw new ApiError(401, {
                title: 'Sesiune expirată',
                detail: 'Sesiunea a expirat sau nu mai este validă. Autentifică-te din nou.',
            });
        }

        throw new ApiError(response.status, problem, rawText);
    }

    if (response.status === 204) {
        return undefined as T;
    }

    const text = await response.text();
    return text ? (JSON.parse(text) as T) : (undefined as T);
}