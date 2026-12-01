import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ApiError } from '../../../shared/api/problemDetails';
import { isStaleSessionError, STALE_SESSION_MESSAGE } from '../../../shared/api/staleSession';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { useAuth } from '../../auth/context/AuthContext';
import { getListingPrice, type ListingDto } from '../../listings/types/listing.types';
import { getListingImage } from '../../listings/utils/listingImages';
import { favoritesApi } from '../api/favoritesApi';

export function MyFavoritesPage() {
    const { user, isAuthenticated, logout } = useAuth();

    const [items, setItems] = useState<ListingDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<unknown>(null);
    const [actionError, setActionError] = useState<unknown>(null);
    const [busyId, setBusyId] = useState<string | null>(null);

    const load = useCallback(async () => {
        if (!user?.id) return;
        setLoading(true);
        setError(null);
        try {
            const res = await favoritesApi.getMine(user.id);
            setItems(res.items);
        } catch (err) {
            if (isStaleSessionError(err)) {
                logout();
                setError(new Error(STALE_SESSION_MESSAGE));
            } else {
                setError(err);
            }
        } finally {
            setLoading(false);
        }
    }, [user?.id, logout]);

    useEffect(() => {
        void load();
    }, [load]);

    const handleRemove = async (listingId: string) => {
        if (!user?.id) return;
        setBusyId(listingId);
        setActionError(null);
        try {
            await favoritesApi.remove(listingId, user.id);
            setItems((current) => current.filter((l) => l.id !== listingId));
        } catch (err) {
            if (isStaleSessionError(err)) {
                logout();
                setActionError(new Error(STALE_SESSION_MESSAGE));
            } else {
                setActionError(mapActionError(err));
            }
        } finally {
            setBusyId(null);
        }
    };

    if (!isAuthenticated) {
        return (
            <div className="glass-card mx-auto mt-10 max-w-md rounded-3xl p-8 text-center">
                <h1 className="text-2xl font-extrabold tracking-tight text-zinc-950">
                    Favoritele mele
                </h1>
                <p className="mt-2 text-sm text-zinc-600">
                    Autentifică-te pentru a-ți vedea anunțurile salvate la favorite.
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

    if (loading) return <LoadingSpinner label="Se încarcă favoritele tale..." />;
    if (error) return <ErrorBanner error={error} />;

    return (
        <div className="mx-auto max-w-3xl pt-2">
            <h1 className="text-3xl font-extrabold tracking-tight text-zinc-950">
                Favoritele mele
            </h1>
            <p className="mt-1 text-sm text-zinc-600">
                Anunțurile pe care le-ai salvat, cele mai recente primele.
            </p>

            <div className="mt-4">
                <ErrorBanner error={actionError} />
            </div>

            <section className="mt-6 space-y-4">
                <h2 className="text-xs font-bold uppercase tracking-wider text-zinc-500">
                    Salvate ({items.length})
                </h2>

                {items.length === 0 ? (
                    <div className="glass-card rounded-3xl p-8 text-center text-sm text-zinc-600">
                        Nu ai niciun anunț salvat. Explorează{' '}
                        <Link to="/catalog" className="font-semibold text-zinc-950 underline">
                            catalogul
                        </Link>{' '}
                        și apasă pe inimă pentru a adăuga la favorite.
                    </div>
                ) : (
                    items.map((listing) => {
                        const busy = busyId === listing.id;
                        const imageUrl = getListingImage(listing);
                        const { amount, currency } = getListingPrice(listing);

                        return (
                            <article
                                key={listing.id}
                                className="glass-card rounded-3xl p-5 transition hover:bg-white/80"
                            >
                                <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                                    <div className="flex items-start gap-4">
                                        <div className="h-16 w-16 shrink-0 overflow-hidden rounded-2xl bg-gradient-to-br from-orange-100/70 via-white to-violet-100/70">
                                            {imageUrl ? (
                                                <img
                                                    src={imageUrl}
                                                    alt={listing.title}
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
                                                to={`/listings/${listing.id}`}
                                                className="text-base font-bold text-zinc-950 transition hover:underline"
                                            >
                                                {listing.title}
                                            </Link>
                                            <p className="mt-1 text-sm text-zinc-600">
                                                <span className="font-medium text-zinc-700">{listing.category}</span>
                                                {' · '}
                                                <strong className="font-bold text-zinc-950">
                                                    {amount} {currency}
                                                </strong>
                                            </p>
                                        </div>
                                    </div>

                                    <span
                                        className={`shrink-0 self-start rounded-full px-3 py-1 text-xs font-semibold text-white ${
                                            listing.status === 'Active'
                                                ? 'bg-emerald-500/90'
                                                : listing.status === 'Reserved'
                                                    ? 'bg-amber-500/90'
                                                    : listing.status === 'Draft'
                                                        ? 'bg-violet-500/90'
                                                        : 'bg-zinc-700/85'
                                        }`}
                                    >
                                        {listing.status}
                                    </span>
                                </div>

                                <div className="mt-4 flex flex-wrap gap-2.5 border-t border-zinc-200/60 pt-4">
                                    <button
                                        onClick={() => handleRemove(listing.id)}
                                        disabled={busy}
                                        className="rounded-full border border-zinc-300/80 bg-white/75 px-4 py-2 text-xs font-semibold text-zinc-800 transition hover:bg-white disabled:cursor-not-allowed disabled:opacity-50"
                                    >
                                        {busy ? 'Se procesează...' : 'Elimină din favorite'}
                                    </button>
                                </div>
                            </article>
                        );
                    })
                )}
            </section>
        </div>
    );
}

function mapActionError(err: unknown): unknown {
    if (err instanceof ApiError) {
        if (err.status === 404) {
            return new Error('Anunțul nu mai este în favorite. Reîmprospătează pagina.');
        }
        if (err.status === 409) {
            return new Error(
                'Acțiunea a intrat în conflict cu o modificare simultană (409). Reîmprospătează pagina.'
            );
        }
    }
    return err;
}
