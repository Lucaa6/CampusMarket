import type { ListingCondition, ListingStatus } from '../../../shared/types/common';
import type { ListingFilters } from '../types/listing.types';

interface FilterBarProps {
    filters: ListingFilters;
    onChange: (next: ListingFilters) => void;
    onReset: () => void;
    isAuthenticated?: boolean;
    includeSold?: boolean;
}

const CATEGORIES = ['Laptops', 'Books', 'Electronics', 'Textbooks', 'Lab Equipment', 'Problem Sets', 'Other'];
const PUBLIC_STATUSES: ListingStatus[] = ['Active', 'Reserved'];
const AUTH_STATUSES: ListingStatus[] = ['Active', 'Reserved', 'Draft'];
const OWN_STATUSES: ListingStatus[] = ['Active', 'Reserved', 'Draft', 'Sold'];
const CONDITIONS: ListingCondition[] = ['New', 'Good', 'Worn'];

export function FilterBar({
    filters,
    onChange,
    onReset,
    isAuthenticated = false,
    includeSold = false,
}: FilterBarProps) {
    const statuses = includeSold
        ? OWN_STATUSES
        : isAuthenticated
            ? AUTH_STATUSES
            : PUBLIC_STATUSES;
    const update = (patch: Partial<ListingFilters>) =>
        onChange({ ...filters, ...patch, page: 1 });

    return (
        <div className="mb-6 rounded-xl border border-gray-200 bg-white p-4 shadow-sm">
            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-7">
                <input
                    type="text"
                    value={filters.search}
                    onChange={(e) => update({ search: e.target.value })}
                    placeholder="Caută după titlu..."
                    className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none lg:col-span-2"
                />

                <select
                    value={filters.category}
                    onChange={(e) => update({ category: e.target.value })}
                    className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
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
                    className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                >
                    <option value="">Orice condiție</option>
                    {CONDITIONS.map((c) => (
                        <option key={c} value={c}>
                            {c}
                        </option>
                    ))}
                </select>

                <select
                    value={filters.status}
                    onChange={(e) => update({ status: e.target.value as ListingStatus | '' })}
                    className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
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
                    className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                />

                <input
                    type="number"
                    min={0}
                    value={filters.maxPrice}
                    onChange={(e) => update({ maxPrice: e.target.value })}
                    placeholder="Preț max"
                    className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                />
            </div>

            <div className="mt-3 flex justify-end">
                <button
                    type="button"
                    onClick={onReset}
                    className="text-xs font-medium text-gray-500 hover:text-blue-600"
                >
                    Resetează filtrele
                </button>
            </div>
        </div>
    );
}