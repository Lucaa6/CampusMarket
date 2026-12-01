import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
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

export function MyListingsPage() {
    const { user, isAuthenticated } = useAuth();
    const [filters, setFilters] = useState<ListingFilters>(INITIAL_FILTERS);
    const [items, setItems] = useState<ListingDto[]>([]);
    const [totalCount, setTotalCount] = useState(0);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<unknown>(null);

    useEffect(() => {
        if (!isAuthenticated || !user?.id) {
            setLoading(false);
            return;
        }

        let active = true;
        setLoading(true);
        setError(null);

        const timer = setTimeout(async () => {
            try {
                const res = await listingsApi.getAll(filters, user.id, true);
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
    }, [filters, isAuthenticated, user?.id]);

    if (!isAuthenticated || !user?.id) {
        return (
            <div className="glass-card mx-auto mt-10 max-w-md rounded-3xl p-8 text-center">
                <h1 className="text-2xl font-extrabold tracking-tight text-zinc-950">
                    Anunțurile mele
                </h1>
                <p className="mt-2 text-sm text-zinc-600">
                    Trebuie să fii autentificat pentru a-ți vedea anunțurile.
                </p>
                <Link
                    to="/login"
                    className="mt-6 inline-block rounded-full bg-zinc-900 px-6 py-2.5 text-sm font-semibold text-white shadow-sm transition hover:bg-zinc-800"
                >
                    Autentifică-te
                </Link>
            </div>
        );
    }

    return (
        <div className="pt-2">
            <div className="mb-6 flex flex-wrap items-end justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-zinc-950">
                        Anunțurile mele
                    </h1>
                    <p className="mt-1 text-sm text-zinc-600">
                        Gestionează ciornele, anunțurile active și produsele vândute •{' '}
                        <strong className="font-semibold text-zinc-800">{totalCount} rezultate</strong>
                    </p>
                </div>

                <Link
                    to="/listings/new"
                    className="rounded-full bg-zinc-900 px-5 py-2.5 text-sm font-semibold text-white shadow-sm transition hover:bg-zinc-800"
                >
                    + Adaugă anunț
                </Link>
            </div>

            <FilterBar
                filters={filters}
                onChange={setFilters}
                onReset={() => setFilters(INITIAL_FILTERS)}
                isAuthenticated={isAuthenticated}
                includeSold={true}
            />

            <ErrorBanner error={error} />

            {loading ? (
                <LoadingSpinner label="Se încarcă anunțurile..." />
            ) : items.length === 0 ? (
                <div className="glass-card rounded-3xl py-16 text-center">
                    <p className="text-sm text-zinc-600">
                        Nu ai niciun anunț care să corespundă filtrelor selectate.
                    </p>
                    <Link
                        to="/listings/new"
                        className="mt-4 inline-block rounded-full bg-zinc-900 px-5 py-2.5 text-sm font-semibold text-white transition hover:bg-zinc-800"
                    >
                        Publică un anunț nou
                    </Link>
                </div>
            ) : (
                <>
                    <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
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