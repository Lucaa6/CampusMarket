export interface ProblemDetails {
    title?: string;
    detail?: string;
    status?: number;
    message?: string;
    error?: string;
    errors?: Record<string, string[]>;
}

export class ApiError extends Error {
    public readonly status: number;
    public readonly title: string;
    public readonly detail?: string;
    public readonly validationErrors?: Record<string, string[]>;

    constructor(status: number, problem?: ProblemDetails, rawText?: string) {
        const defaultMsg =
            status === 401
                ? 'Email sau parolă incorectă.'
                : `Eroare neașteptată (HTTP ${status})`;

        const message =
            problem?.detail ||
            problem?.message ||
            problem?.error ||
            problem?.title ||
            (rawText && rawText.trim().length > 0 && rawText.length < 200 ? rawText : undefined) ||
            defaultMsg;

        super(message);
        this.name = 'ApiError';
        this.status = status;
        this.title = problem?.title ?? `Eroare ${status}`;
        this.detail = problem?.detail;
        this.validationErrors = problem?.errors;
    }
}