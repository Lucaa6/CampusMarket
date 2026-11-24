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

    if (!hasPrev && !hasNext) return null;

    return (
        <div className="mt-8 flex items-center justify-center gap-3">
            <button
                onClick={() => onPageChange(page - 1)}
                disabled={!hasPrev}
                className="rounded-lg border border-gray-300 bg-white px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-100 disabled:cursor-not-allowed disabled:opacity-40"
            >
                Înapoi
            </button>

            <span className="text-sm font-medium text-gray-700">
        Pagina {page}
      </span>

            <button
                onClick={() => onPageChange(page + 1)}
                disabled={!hasNext}
                className="rounded-lg border border-gray-300 bg-white px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-100 disabled:cursor-not-allowed disabled:opacity-40"
            >
                Înainte
            </button>
        </div>
    );
}