import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ApiError } from '../../../shared/api/problemDetails';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { useAuth } from '../../auth/context/AuthContext';
import { listingsApi } from '../../listings/api/listingsApi';
import { getListingPrice, type ListingDto } from '../../listings/types/listing.types';
import { reservationsApi } from '../api/reservationsApi';
import { getTimeRemaining } from '../lib/timeRemaining';
import type { ReservationItemDto } from '../types/reservation.types';

interface Row {
    reservation: ReservationItemDto;
    listing: ListingDto | null;
}

export function MyReservationsPage() {
    const { user, isAuthenticated } = useAuth();

    const [rows, setRows] = useState<Row[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<unknown>(null);
    const [actionError, setActionError] = useState<unknown>(null);
    const [busyId, setBusyId] = useState<string | null>(null);

    // Ceas care reîmprospătează "timpul rămas" o dată pe minut.
    const [now, setNow] = useState(() => new Date());
    useEffect(() => {
        const timer = setInterval(() => setNow(new Date()), 60_000);
        return () => clearInterval(timer);
    }, []);

    const load = useCallback(async () => {
        if (!user?.id) return;
        setLoading(true);
        setError(null);
        try {
            const res = await reservationsApi.getMine(user.id);
            const withListings = await Promise.all(
                res.items.map(async (reservation) => {
                    try {
                        const listing = await listingsApi.getById(reservation.listingId);
                        return { reservation, listing };
                    } catch {
                        return { reservation, listing: null };
                    }
                })
            );
            setRows(withListings);
        } catch (err) {
            setError(err);
        } finally {
            setLoading(false);
        }
    }, [user?.id]);

    useEffect(() => {
        void load();
    }, [load]);

    const handleCancel = async (reservationId: string) => {
        setBusyId(reservationId);
        setActionError(null);
        try {
            await reservationsApi.cancel(reservationId);
            await load();
        } catch (err) {
            setActionError(mapActionError(err));
        } finally {
            setBusyId(null);
        }
    };

    const handleConfirmSale = async (reservationId: string, listingId: string) => {
        setBusyId(reservationId);
        setActionError(null);
        try {
            await reservationsApi.confirmSale(listingId);
            await load();
        } catch (err) {
            setActionError(mapActionError(err));
        } finally {
            setBusyId(null);
        }
    };

    if (!isAuthenticated) {
        return (
            <p className="text-sm text-gray-600">
                <Link to="/login" className="font-medium text-blue-600 hover:underline">
                    Autentifică-te
                </Link>{' '}
                pentru a-ți vedea rezervările.
            </p>
        );
    }

    if (loading) return <LoadingSpinner label="Se încarcă rezervările tale..." />;
    if (error) return <ErrorBanner error={error} />;

    const activeRows = rows.filter((r) => r.reservation.status === 'Active');
    const pastRows = rows.filter((r) => r.reservation.status !== 'Active');

    return (
        <div className="mx-auto max-w-3xl">
            <h1 className="text-2xl font-bold text-gray-900">Rezervările mele</h1>
            <p className="mt-1 text-sm text-gray-500">
                O rezervare este valabilă 48 de ore. După acest termen expiră automat și anunțul
                redevine disponibil.
            </p>

            <div className="mt-4">
                <ErrorBanner error={actionError} />
            </div>

            <section className="mt-4 space-y-3">
                <h2 className="text-sm font-semibold uppercase tracking-wide text-gray-500">
                    Active ({activeRows.length})
                </h2>

                {activeRows.length === 0 ? (
                    <p className="rounded-lg border border-dashed border-gray-300 bg-white p-6 text-center text-sm text-gray-500">
                        Nu ai rezervări active. Caută ceva în{' '}
                        <Link to="/" className="font-medium text-blue-600 hover:underline">
                            catalog
                        </Link>
                        .
                    </p>
                ) : (
                    activeRows.map(({ reservation, listing }) => {
                        const remaining = getTimeRemaining(reservation.expiresAt, now);
                        const isSeller = !!listing && user?.id === listing.sellerId;
                        const busy = busyId === reservation.id;

                        return (
                            <article
                                key={reservation.id}
                                className="rounded-xl border border-gray-200 bg-white p-5 shadow-sm"
                            >
                                <div className="flex items-start justify-between gap-4">
                                    <div>
                                        <Link
                                            to={`/listings/${reservation.listingId}`}
                                            className="font-semibold text-gray-900 hover:text-blue-600"
                                        >
                                            {listing?.title ?? 'Anunț indisponibil'}
                                        </Link>
                                        {listing && (
                                            <p className="mt-1 text-sm text-gray-500">
                                                {listing.category} ·{' '}
                                                {getListingPrice(listing).amount}{' '}
                                                {getListingPrice(listing).currency}
                                            </p>
                                        )}
                                    </div>
                                    <span
                                        className={`shrink-0 rounded-md px-3 py-1 text-xs font-semibold ${
                                            remaining.expired
                                                ? 'bg-red-50 text-red-700'
                                                : 'bg-amber-50 text-amber-700'
                                        }`}
                                    >
                                        {remaining.label}
                                    </span>
                                </div>

                                <div className="mt-4 flex gap-3">
                                    <button
                                        onClick={() => handleCancel(reservation.id)}
                                        disabled={busy}
                                        className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-100 disabled:cursor-not-allowed disabled:opacity-50"
                                    >
                                        {busy ? 'Se procesează...' : 'Anulează rezervarea'}
                                    </button>

                                    {isSeller && listing && (
                                        <button
                                            onClick={() =>
                                                handleConfirmSale(reservation.id, listing.id)
                                            }
                                            disabled={busy}
                                            className="rounded-lg bg-green-600 px-4 py-2 text-sm font-semibold text-white hover:bg-green-700 disabled:cursor-not-allowed disabled:opacity-50"
                                        >
                                            {busy ? 'Se procesează...' : 'Confirmă vânzarea'}
                                        </button>
                                    )}
                                </div>
                            </article>
                        );
                    })
                )}
            </section>

            {pastRows.length > 0 && (
                <section className="mt-8 space-y-3">
                    <h2 className="text-sm font-semibold uppercase tracking-wide text-gray-500">
                        Istoric ({pastRows.length})
                    </h2>
                    {pastRows.map(({ reservation, listing }) => (
                        <article
                            key={reservation.id}
                            className="flex items-center justify-between rounded-lg border border-gray-100 bg-gray-50 px-5 py-3"
                        >
                            <span className="text-sm text-gray-700">
                                {listing?.title ?? 'Anunț indisponibil'}
                            </span>
                            <span className="rounded-md bg-gray-200 px-2.5 py-1 text-xs font-medium text-gray-700">
                                {reservation.status}
                            </span>
                        </article>
                    ))}
                </section>
            )}
        </div>
    );
}

function mapActionError(err: unknown): unknown {
    if (err instanceof ApiError) {
        if (err.status === 403) {
            return new Error('Nu ai dreptul să faci această acțiune pe rezervarea respectivă.');
        }
        if (err.status === 409) {
            return new Error(
                'Acțiunea a intrat în conflict cu o modificare simultană (409). Reîmprospătează pagina.'
            );
        }
        if (err.status === 400) {
            return new Error(
                err.detail ??
                    'Acțiunea nu este permisă pentru starea curentă a rezervării.'
            );
        }
    }
    return err;
}
