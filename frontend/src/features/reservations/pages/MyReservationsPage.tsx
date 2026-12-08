import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ApiError } from '../../../shared/api/problemDetails';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { useAuth } from '../../auth/context/AuthContext';
import { listingsApi } from '../../listings/api/listingsApi';
import { getListingPrice, type ListingDto } from '../../listings/types/listing.types';
import { getListingImage } from '../../listings/utils/listingImages';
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
            <div className="glass-card mx-auto mt-10 max-w-md rounded-3xl p-8 text-center">
                <h1 className="text-2xl font-extrabold tracking-tight text-zinc-950">
                    Rezervările mele
                </h1>
                <p className="mt-2 text-sm text-zinc-600">
                    Autentifică-te pentru a-ți vedea și gestiona rezervările.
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

    if (loading) return <LoadingSpinner label="Se încarcă rezervările tale..." />;
    if (error) return <ErrorBanner error={error} />;

    const activeRows = rows.filter((r) => r.reservation.status === 'Active');
    const pastRows = rows.filter((r) => r.reservation.status !== 'Active');

    return (
        <div className="mx-auto max-w-3xl pt-2">
            <h1 className="text-3xl font-extrabold tracking-tight text-zinc-950">
                Rezervările mele
            </h1>
            <p className="mt-1 text-sm text-zinc-600">
                O rezervare este valabilă 48 de ore. După acest termen expiră automat și anunțul
                redevine disponibil.
            </p>

            <div className="mt-4">
                <ErrorBanner error={actionError} />
            </div>

            <section className="mt-6 space-y-4">
                <h2 className="text-xs font-bold uppercase tracking-wider text-zinc-500">
                    Active ({activeRows.length})
                </h2>

                {activeRows.length === 0 ? (
                    <div className="glass-card rounded-3xl p-8 text-center text-sm text-zinc-600">
                        Nu ai rezervări active. Caută ceva în{' '}
                        <Link to="/catalog" className="font-semibold text-zinc-950 underline">
                            catalog
                        </Link>
                        .
                    </div>
                ) : (
                    activeRows.map(({ reservation, listing }) => {
                        const remaining = getTimeRemaining(reservation.expiresAt, now);
                        const isSeller = !!listing && user?.id === listing.sellerId;
                        const busy = busyId === reservation.id;
                        const imageUrl = listing ? getListingImage(listing) : undefined;

                        return (
                            <article
                                key={reservation.id}
                                className="glass-card rounded-3xl p-5 transition hover:bg-white/80"
                            >
                                <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                                    <div className="flex items-start gap-4">
                                        <div className="h-16 w-16 shrink-0 overflow-hidden rounded-2xl bg-gradient-to-br from-orange-100/70 via-white to-violet-100/70">
                                            {imageUrl ? (
                                                <img
                                                    src={imageUrl}
                                                    alt={listing?.title ?? 'Produs'}
                                                    className="h-full w-full object-cover"
                                                />
                                            ) : (
                                                <div className="flex h-full w-full items-center justify-center text-2xl text-zinc-400">
                                                    📦
                                                </div>
                                            )}
                                        </div>

                                        <div>
                                            <Link
                                                to={`/listings/${reservation.listingId}`}
                                                className="text-base font-bold text-zinc-950 transition hover:underline"
                                            >
                                                {listing?.title ?? 'Anunț indisponibil'}
                                            </Link>
                                            {listing && (
                                                <p className="mt-1 text-sm text-zinc-600">
                                                    <span className="font-medium text-zinc-700">{listing.category}</span>
                                                    {' · '}
                                                    <strong className="font-bold text-zinc-950">
                                                        {getListingPrice(listing).amount}{' '}
                                                        {getListingPrice(listing).currency}
                                                    </strong>
                                                </p>
                                            )}
                                        </div>
                                    </div>

                                    <span
                                        className={`shrink-0 self-start rounded-full px-3 py-1 text-xs font-semibold backdrop-blur-md ${
                                            remaining.expired
                                                ? 'bg-rose-100/90 text-rose-700'
                                                : 'bg-amber-100/90 text-amber-800'
                                        }`}
                                    >
                    {remaining.label}
                  </span>
                                </div>

                                <div className="mt-4 flex flex-wrap gap-2.5 border-t border-zinc-200/60 pt-4">
                                    <button
                                        onClick={() => handleCancel(reservation.id)}
                                        disabled={busy}
                                        className="rounded-full border border-zinc-300/80 bg-white/75 px-4 py-2 text-xs font-semibold text-zinc-800 transition hover:bg-white disabled:cursor-not-allowed disabled:opacity-50"
                                    >
                                        {busy ? 'Se procesează...' : 'Anulează rezervarea'}
                                    </button>

                                    {isSeller && listing && (
                                        <button
                                            onClick={() => handleConfirmSale(reservation.id, listing.id)}
                                            disabled={busy}
                                            className="rounded-full bg-emerald-600 px-4 py-2 text-xs font-semibold text-white shadow-sm transition hover:bg-emerald-700 disabled:cursor-not-allowed disabled:opacity-50"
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
                <section className="mt-10 space-y-3">
                    <h2 className="text-xs font-bold uppercase tracking-wider text-zinc-500">
                        Istoric ({pastRows.length})
                    </h2>
                    {pastRows.map(({ reservation, listing }) => (
                        <article
                            key={reservation.id}
                            className="glass-card flex items-center justify-between rounded-2xl px-5 py-3.5 opacity-80"
                        >
                            <Link
                                to={`/listings/${reservation.listingId}`}
                                className="text-sm font-medium text-zinc-800 hover:underline"
                            >
                                {listing?.title ?? 'Anunț indisponibil'}
                            </Link>
                            <span className="rounded-full bg-zinc-200/80 px-3 py-1 text-xs font-semibold text-zinc-700">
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
                err.detail ?? 'Acțiunea nu este permisă pentru starea curentă a rezervării.'
            );
        }
    }
    return err;
}