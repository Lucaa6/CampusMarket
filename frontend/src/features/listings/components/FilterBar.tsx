import type { ListingCondition, ListingStatus } from '../../../shared/types/common';
import type { ListingFilters } from '../types/listing.types';

interface FilterBarProps {
    filters: ListingFilters;
    onChange: (next: ListingFilters) => void;
    onReset: () => void;
    isAuthenticated?: boolean;
    includeSold?: boolean;
}

const CATEGORIES = [
    'Laptops',
    'Books',
    'Electronics',
    'Textbooks',
    'Lab Equipment',
    'Problem Sets',
    'Other',
];
const CONDITIONS: ListingCondition[] = ['New', 'Good', 'Worn'];

export function FilterBar({
                              filters,
                              onChange,
                              onReset,
                              isAuthenticated = false,
                              includeSold = false,
                          }: FilterBarProps) {
    const update = (patch: Partial<ListingFilters>) =>
        onChange({ ...filters, ...patch, page: 1 });

    const statuses: ListingStatus[] = [
        ...(isAuthenticated ? (['Draft'] as ListingStatus[]) : []),
        'Active',
        'Reserved',
        ...(includeSold ? (['Sold'] as ListingStatus[]) : []),
    ];

    return (
        <div className="glass-card mb-8 rounded-3xl p-4 sm:p-5">
            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-7">
                <input
                    type="text"
                    value={filters.search}
                    onChange={(e) => update({ search: e.target.value })}
                    placeholder="Caută după titlu..."
                    className="glass-input rounded-2xl px-3.5 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400 lg:col-span-2"
                />

                <select
                    value={filters.category}
                    onChange={(e) => update({ category: e.target.value })}
                    className="glass-input rounded-2xl px-3 py-2.5 text-sm text-zinc-800"
                >
                    <option value="">Toate categoriile</option>
                    {CATEGORIES.map((c) => (
                        <option key={c} value={c}>
                            {c}
                        </option>
                    ))}
                </select>

                <select
                    value={filters.condition}
                    onChange={(e) => update({ condition: e.target.value as ListingCondition | '' })}
                    className="glass-input rounded-2xl px-3 py-2.5 text-sm text-zinc-800"
                >
                    <option value="">Orice stare</option>
                    {CONDITIONS.map((c) => (
                        <option key={c} value={c}>
                            {c}
                        </option>
                    ))}
                </select>

                <select
                    value={filters.status}
                    onChange={(e) => update({ status: e.target.value as ListingStatus | '' })}
                    className="glass-input rounded-2xl px-3 py-2.5 text-sm text-zinc-800"
                >
                    <option value="">Orice status</option>
                    {statuses.map((s) => (
                        <option key={s} value={s}>
                            {s}
                        </option>
                    ))}
                </select>

                <input
                    type="number"
                    min={0}
                    value={filters.minPrice}
                    onChange={(e) => update({ minPrice: e.target.value })}
                    placeholder="Preț min"
                    className="glass-input rounded-2xl px-3.5 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400"
                />

                <input
                    type="number"
                    min={0}
                    value={filters.maxPrice}
                    onChange={(e) => update({ maxPrice: e.target.value })}
                    placeholder="Preț max"
                    className="glass-input rounded-2xl px-3.5 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400"
                />
            </div>

            <div className="mt-3 flex justify-end">
                <button
                    type="button"
                    onClick={onReset}
                    className="text-xs font-semibold text-zinc-500 transition hover:text-zinc-900"
                >
                    Resetează filtrele
                </button>
            </div>
        </div>
    );
}