const timeFmt = new Intl.DateTimeFormat('ro-RO', { hour: '2-digit', minute: '2-digit' });
const dateFmt = new Intl.DateTimeFormat('ro-RO', { day: '2-digit', month: 'short' });

function isSameDay(a: Date, b: Date) {
    return (
        a.getFullYear() === b.getFullYear() &&
        a.getMonth() === b.getMonth() &&
        a.getDate() === b.getDate()
    );
}

/** „14:32" pentru azi, „05 dec" pentru restul. */
export function formatShortTime(iso: string | null | undefined, now = new Date()): string {
    if (!iso) return '';
    const date = new Date(iso);
    if (Number.isNaN(date.getTime())) return '';
    return isSameDay(date, now) ? timeFmt.format(date) : dateFmt.format(date);
}

export function formatMessageTime(iso: string): string {
    const date = new Date(iso);
    return Number.isNaN(date.getTime()) ? '' : timeFmt.format(date);
}

function startOfDay(d: Date) {
    return new Date(d.getFullYear(), d.getMonth(), d.getDate()).getTime();
}

const fullDateFmt = new Intl.DateTimeFormat('ro-RO', { day: 'numeric', month: 'long', year: 'numeric' });

/** Etichetă pentru separatorul de zi: „Azi", „Ieri" sau data completă. */
export function formatDayLabel(iso: string, now = new Date()): string {
    const date = new Date(iso);
    if (Number.isNaN(date.getTime())) return '';
    const diffDays = Math.round((startOfDay(now) - startOfDay(date)) / 86_400_000);
    if (diffDays === 0) return 'Azi';
    if (diffDays === 1) return 'Ieri';
    return fullDateFmt.format(date);
}

/** Cheie stabilă pe zi, pentru gruparea mesajelor. */
export function dayKey(iso: string): string {
    const date = new Date(iso);
    return Number.isNaN(date.getTime())
        ? 'invalid'
        : `${date.getFullYear()}-${date.getMonth()}-${date.getDate()}`;
}
