import { useEffect, useState } from 'react';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { Pagination } from '../../../shared/components/Pagination';
import { useAuth } from '../../auth/context/AuthContext';
import { listingsApi } from '../api/listingsApi';
import { FilterBar } from '../components/FilterBar';
import { ListingCard } from '../components/ListingCard';
import type { ListingDto, ListingFilters } from '../types/listing.types';

const INITIAL_FILTERS: ListingFilters = {
    search: '',
    category: '',
    condition: '',
    status: '',
    minPrice: '',
    maxPrice: '',
    page: 1,
    pageSize: 9,
};

export function CatalogPage() {
    const { user, isAuthenticated } = useAuth();
    const [filters, setFilters] = useState<ListingFilters>(INITIAL_FILTERS);
    const [items, setItems] = useState<ListingDto[]>([]);
    const [totalCount, setTotalCount] = useState(0);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<unknown>(null);

    useEffect(() => {
        let active = true;
        setLoading(true);
        setError(null);

        const timer = setTimeout(async () => {
            try {
                const res = await listingsApi.getAll(filters, user?.id);
                if (!active) return;
                setItems(res.items);
                setTotalCount(res.totalCount);
            } catch (err) {
                if (!active) return;
                setError(err);
            } finally {
                if (active) setLoading(false);
            }
        }, 250);

        return () => {
            active = false;
            clearTimeout(timer);
        };
    }, [filters, user?.id]);

    return (
        <div>
            <div className="mb-6 flex items-center justify-between">
                <div>
                    <h1 className="text-2xl font-bold text-gray-900">Catalog anunțuri</h1>
                </div>
                <span className="text-sm text-gray-500">{totalCount} rezultate</span>
            </div>

            <FilterBar
                filters={filters}
                onChange={setFilters}
                onReset={() => setFilters(INITIAL_FILTERS)}
                isAuthenticated={isAuthenticated}
            />

            <ErrorBanner error={error} />

            {loading ? (
                <LoadingSpinner label="Se încarcă anunțurile..." />
            ) : items.length === 0 ? (
                <div className="rounded-xl border border-dashed border-gray-300 bg-white py-16 text-center text-gray-500">
                    Nu s-au găsit anunțuri pentru filtrele selectate.
                </div>
            ) : (
                <>
                    <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
                        {items.map((listing) => (
                            <ListingCard key={listing.id} listing={listing} />
                        ))}
                    </div>

                    <Pagination
                        page={filters.page}
                        pageSize={filters.pageSize}
                        totalCount={totalCount}
                        onPageChange={(page) => setFilters((prev) => ({ ...prev, page }))}
                    />
                </>
            )}
        </div>
    );
}