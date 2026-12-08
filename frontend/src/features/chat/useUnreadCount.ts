import { useCallback, useEffect, useState } from 'react';
import { chatApi } from './api/chatApi';
import { useVisiblePolling } from './hooks';

/** Numărul total de mesaje necitite, pentru badge-ul din Navbar. */
export function useUnreadCount(enabled: boolean, intervalMs = 30_000): number {
    const [count, setCount] = useState(0);

    const refresh = useCallback(() => {
        chatApi
            .getConversations()
            .then((items) => setCount(items.reduce((sum, c) => sum + (c.unreadCount ?? 0), 0)))
            .catch(() => {
                // Non-blocant: badge-ul pur și simplu nu se actualizează.
            });
    }, []);

    // Prima încărcare imediată, apoi polling doar cât tabul e vizibil.
    useEffect(() => {
        if (enabled) refresh();
    }, [enabled, refresh]);
    useVisiblePolling(refresh, intervalMs, enabled);

    return enabled ? count : 0;
}
