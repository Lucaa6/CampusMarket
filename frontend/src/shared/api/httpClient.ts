import { ApiError, type ProblemDetails } from './problemDetails';

const BASE_URL = import.meta.env.VITE_API_BASE_URL as string;
export const AUTH_TOKEN_KEY = 'campusmarket_token';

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
        throw new ApiError(response.status, problem, rawText);
    }

    if (response.status === 204) {
        return undefined as T;
    }

    const text = await response.text();
    return text ? (JSON.parse(text) as T) : (undefined as T);
}