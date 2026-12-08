import { useEffect, useRef } from 'react';

/**
 * Rulează `callback` la interval, dar doar cât timp tabul e vizibil.
 * La revenirea în tab face un refresh imediat.
 */
export function useVisiblePolling(callback: () => void, intervalMs: number, enabled = true) {
    const saved = useRef(callback);
    useEffect(() => {
        saved.current = callback;
    }, [callback]);

    useEffect(() => {
        if (!enabled) return;
        let timer: ReturnType<typeof setInterval> | null = null;

        const start = () => {
            if (timer === null) timer = setInterval(() => saved.current(), intervalMs);
        };
        const stop = () => {
            if (timer !== null) {
                clearInterval(timer);
                timer = null;
            }
        };
        const onVisibility = () => {
            if (document.visibilityState === 'visible') {
                saved.current();
                start();
            } else {
                stop();
            }
        };

        if (document.visibilityState === 'visible') start();
        document.addEventListener('visibilitychange', onVisibility);
        return () => {
            stop();
            document.removeEventListener('visibilitychange', onVisibility);
        };
    }, [intervalMs, enabled]);
}
