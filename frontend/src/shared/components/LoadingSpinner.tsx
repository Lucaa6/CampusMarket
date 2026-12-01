export function LoadingSpinner({ label = 'Se încarcă...' }: { label?: string }) {
    return (
        <div className="flex items-center justify-center gap-3 py-14 text-sm font-medium text-zinc-600">
            <div className="h-5 w-5 animate-spin rounded-full border-2 border-zinc-900 border-t-transparent" />
            <span>{label}</span>
        </div>
    );
}