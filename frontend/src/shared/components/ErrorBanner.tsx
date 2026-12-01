import { ApiError } from '../api/problemDetails';

interface ErrorBannerProps {
    error: unknown;
}

export function ErrorBanner({ error }: ErrorBannerProps) {
    if (!error) return null;

    const message =
        error instanceof ApiError
            ? error.message
            : error instanceof Error
                ? error.message
                : 'A apărut o eroare neașteptată.';

    const validationErrors =
        error instanceof ApiError ? error.validationErrors : undefined;

    return (
        <div
            role="alert"
            className="rounded-2xl border border-rose-200/90 bg-rose-50/85 p-4 text-sm text-rose-800 backdrop-blur-md"
        >
            <p className="font-semibold">{message}</p>
            {validationErrors && (
                <ul className="mt-2 list-disc space-y-1 pl-5">
                    {Object.entries(validationErrors).map(([field, messages]) =>
                        messages.map((msg, idx) => (
                            <li key={`${field}-${idx}`}>
                                <span className="font-medium">{field}:</span> {msg}
                            </li>
                        ))
                    )}
                </ul>
            )}
        </div>
    );
}