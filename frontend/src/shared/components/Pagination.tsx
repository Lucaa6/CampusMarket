interface PaginationProps {
    page: number;
    pageSize: number;
    totalCount: number;
    onPageChange: (newPage: number) => void;
}

export function Pagination({
                               page,
                               pageSize,
                               totalCount,
                               onPageChange,
                           }: PaginationProps) {
    const hasPrev = page > 1;
    const hasNext = page * pageSize < totalCount;
    const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));

    if (!hasPrev && !hasNext) return null;

    return (
        <div className="mt-10 flex items-center justify-center gap-3">
            <button
                onClick={() => onPageChange(page - 1)}
                disabled={!hasPrev}
                className="glass-card rounded-full px-4 py-2 text-sm font-medium text-zinc-800 transition hover:bg-white disabled:cursor-not-allowed disabled:opacity-40"
            >
                ← Înapoi
            </button>

            <span className="rounded-full bg-white/60 px-4 py-2 text-sm font-medium text-zinc-700">
        Pagina {page} din {totalPages}
      </span>

            <button
                onClick={() => onPageChange(page + 1)}
                disabled={!hasNext}
                className="glass-card rounded-full px-4 py-2 text-sm font-medium text-zinc-800 transition hover:bg-white disabled:cursor-not-allowed disabled:opacity-40"
            >
                Înainte →
            </button>
        </div>
    );
}