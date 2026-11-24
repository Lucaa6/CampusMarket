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
            className="rounded-lg border border-red-300 bg-red-50 p-4 text-sm text-red-800"
        >
            <p className="font-semibold">{message}</p>
            {validationErrors && (
                <ul className="mt-2 list-disc pl-5 space-y-1">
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