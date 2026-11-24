export interface TimeRemaining {
    expired: boolean;
    hours: number;
    minutes: number;
    label: string;
}

/**
 * Timpul rămas până la `expiresAt`, calculat față de `now` (implicit ora curentă).
 * Rezervarea e valabilă 48h; afișăm ore + minute, sau "Expirată" dacă termenul a trecut.
 */
export function getTimeRemaining(
    expiresAt: string,
    now: Date = new Date()
): TimeRemaining {
    const diffMs = new Date(expiresAt).getTime() - now.getTime();

    if (Number.isNaN(diffMs) || diffMs <= 0) {
        return { expired: true, hours: 0, minutes: 0, label: 'Expirată' };
    }

    const totalMinutes = Math.floor(diffMs / 60_000);
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;

    return {
        expired: false,
        hours,
        minutes,
        label: `${hours}h ${minutes}m rămase`,
    };
}
