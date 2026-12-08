import { ApiError } from './problemDetails';

// A 404 whose message is about the current member means the account from the saved
// session no longer exists on the server (e.g. the database was reset). That is a
// stale session, not a real "not found" — the UI should treat it like a logout.
export function isStaleSessionError(err: unknown): boolean {
    if (!(err instanceof ApiError)) return false;
    if (err.status !== 404) return false;
    const text = `${err.title} ${err.detail} ${err.message}`.toLowerCase();
    return text.includes('member not found') || text.includes('membru');
}

export const STALE_SESSION_MESSAGE =
    'Contul tău nu mai există pe server. Autentifică-te din nou.';
