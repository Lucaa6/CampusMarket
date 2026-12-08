import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { ApiError } from '../../../shared/api/problemDetails';
import { isStaleSessionError, STALE_SESSION_MESSAGE } from '../../../shared/api/staleSession';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { useAuth } from '../../auth/context/AuthContext';
import { chatApi } from '../../chat/api/chatApi';
import { favoritesApi } from '../../favorites/api/favoritesApi';
import { listingsApi } from '../api/listingsApi';
import { getListingPrice, type ListingDto } from '../types/listing.types';
import { getListingImage } from '../utils/listingImages';

export function ListingDetailsPage() {
    const { id } = useParams<{ id: string }>();
    const { user, isAuthenticated, logout } = useAuth();
    const navigate = useNavigate();

    const [listing, setListing] = useState<ListingDto | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<unknown>(null);

    const [reserving, setReserving] = useState(false);
    const [reserveError, setReserveError] = useState<unknown>(null);
    const [reserveSuccess, setReserveSuccess] = useState(false);

    const [publishing, setPublishing] = useState(false);
    const [publishError, setPublishError] = useState<unknown>(null);

    const [startingChat, setStartingChat] = useState(false);
    const [chatError, setChatError] = useState<unknown>(null);

    const [isFavorite, setIsFavorite] = useState(false);
    const [favoriteBusy, setFavoriteBusy] = useState(false);
    const [favoriteError, setFavoriteError] = useState<unknown>(null);

    useEffect(() => {
        if (!id) return;
        setLoading(true);
        listingsApi
            .getById(id)
            .then(setListing)
            .catch(setError)
            .finally(() => setLoading(false));
    }, [id]);

    // Know whether this listing is already in the current member's favorites,
    // so the heart renders in the right state.
    useEffect(() => {
        if (!id || !user?.id) {
            setIsFavorite(false);
            return;
        }
        let cancelled = false;
        favoritesApi
            .getMine(user.id)
            .then((res) => {
                if (!cancelled) setIsFavorite(res.items.some((l) => l.id === id));
            })
            .catch(() => {
                // Non-blocking: if we can't read favorites, leave the heart off.
            });
        return () => {
            cancelled = true;
        };
    }, [id, user?.id]);

    const handleToggleFavorite = async () => {
        if (!listing || !user?.id) return;
        setFavoriteBusy(true);
        setFavoriteError(null);
        const next = !isFavorite;
        try {
            if (next) {
                await favoritesApi.add(listing.id, user.id);
            } else {
                await favoritesApi.remove(listing.id, user.id);
            }
            setIsFavorite(next);
        } catch (err) {
            if (isStaleSessionError(err)) {
                // The saved account no longer exists (e.g. DB reset): end the session.
                logout();
                setFavoriteError(new Error(STALE_SESSION_MESSAGE));
            } else if (err instanceof ApiError && err.status === 409) {
                // Already in / already out: sync to the intended state.
                setIsFavorite(next);
            } else {
                setFavoriteError(err);
            }
        } finally {
            setFavoriteBusy(false);
        }
    };

    const handleSendMessage = async () => {
        if (!listing) return;
        setStartingChat(true);
        setChatError(null);
        try {
            const { conversationId } = await chatApi.startConversation(listing.id);
            navigate(`/chat/${conversationId}`);
        } catch (err) {
            if (isStaleSessionError(err)) {
                logout();
                setChatError(new Error(STALE_SESSION_MESSAGE));
            } else {
                setChatError(err);
            }
        } finally {
            setStartingChat(false);
        }
    };

    const handlePublish = async () => {
        if (!listing) return;
        setPublishing(true);
        setPublishError(null);
        try {
            await listingsApi.publish(listing.id);
            setListing({ ...listing, status: 'Active' });
        } catch (err) {
            setPublishError(err);
        } finally {
            setPublishing(false);
        }
    };

    const handleReserve = async () => {
        if (!listing || !user?.id) return;
        setReserving(true);
        setReserveError(null);
        setReserveSuccess(false);

        try {
            await listingsApi.reserve(listing.id, user.id);
            setReserveSuccess(true);
            setListing({ ...listing, status: 'Reserved' });
        } catch (err) {
            if (err instanceof ApiError && err.status === 409) {
                setReserveError(
                    new Error(
                        'Anunțul tocmai a fost rezervat de altcineva sau nu mai este disponibil (409 Conflict).'
                    )
                );
            } else {
                setReserveError(err);
            }
        } finally {
            setReserving(false);
        }
    };

    if (loading) return <LoadingSpinner label="Se încarcă detaliile anunțului..." />;
    if (error) return <ErrorBanner error={error} />;
    if (!listing) return <p className="text-zinc-600">Anunțul nu a fost găsit.</p>;

    const isOwnListing = user?.id === listing.sellerId;
    const canReserve = isAuthenticated && listing.status === 'Active' && !isOwnListing;
    const { amount, currency } = getListingPrice(listing);
    const imageUrl = getListingImage(listing);

    return (
        <div className="mx-auto max-w-4xl pt-2">
            <Link
                to="/catalog"
                className="text-sm font-medium text-zinc-600 transition hover:text-zinc-950"
            >
                ← Înapoi la catalog
            </Link>

            <div className="glass-card mt-4 overflow-hidden rounded-3xl p-5 sm:p-8">
                <div className="grid grid-cols-1 gap-8 md:grid-cols-12">
                    <div className="md:col-span-6">
                        <div className="relative aspect-[4/3] w-full overflow-hidden rounded-2xl bg-gradient-to-br from-orange-100/70 via-white to-violet-100/70">
                            {imageUrl ? (
                                <img
                                    src={imageUrl}
                                    alt={listing.title}
                                    className="h-full w-full object-cover"
                                />
                            ) : (
                                <div className="flex h-full flex-col items-center justify-center gap-2 text-zinc-400">
                                    <span className="text-5xl">📷</span>
                                    <span className="text-xs font-medium">Fără fotografie atașată</span>
                                </div>
                            )}
                        </div>
                    </div>

                    <div className="flex flex-col justify-between md:col-span-6">
                        <div>
                            <div className="flex flex-wrap items-center gap-2">
                <span className="rounded-full bg-white/85 px-3 py-1 text-xs font-semibold text-zinc-800 shadow-sm">
                  {listing.category}
                </span>
                                <span
                                    className={`rounded-full px-3 py-1 text-xs font-semibold text-white ${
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

                            <h1 className="mt-4 text-2xl font-extrabold tracking-tight text-zinc-950 sm:text-3xl">
                                {listing.title}
                            </h1>

                            {isAuthenticated && !isOwnListing && (
                                <button
                                    onClick={handleToggleFavorite}
                                    disabled={favoriteBusy}
                                    aria-pressed={isFavorite}
                                    className={`mt-3 inline-flex items-center gap-2 rounded-full border px-4 py-1.5 text-sm font-semibold transition disabled:cursor-not-allowed disabled:opacity-50 ${
                                        isFavorite
                                            ? 'border-rose-200 bg-rose-50/90 text-rose-700 hover:bg-rose-100'
                                            : 'border-zinc-300/80 bg-white/75 text-zinc-800 hover:bg-white'
                                    }`}
                                >
                                    <span aria-hidden="true">{isFavorite ? '❤️' : '🤍'}</span>
                                    {favoriteBusy
                                        ? 'Se procesează...'
                                        : isFavorite
                                            ? 'Salvat la favorite'
                                            : 'Adaugă la favorite'}
                                </button>
                            )}

                            <p className="mt-2 text-3xl font-semibold text-zinc-950">
                                {amount} {currency}
                            </p>

                            <dl className="mt-6 grid grid-cols-2 gap-4 border-t border-zinc-200/70 pt-4 text-sm">
                                <div>
                                    <dt className="text-xs text-zinc-500">Stare</dt>
                                    <dd className="mt-0.5 font-semibold text-zinc-900">{listing.condition}</dd>
                                </div>
                                {listing.ageInMonths !== undefined && (
                                    <div>
                                        <dt className="text-xs text-zinc-500">Vechime</dt>
                                        <dd className="mt-0.5 font-semibold text-zinc-900">
                                            {listing.ageInMonths} luni
                                        </dd>
                                    </div>
                                )}
                            </dl>
                        </div>

                        <div className="mt-6 space-y-3">
                            <ErrorBanner error={reserveError ?? publishError ?? favoriteError ?? chatError} />

                            {reserveSuccess && (
                                <div className="rounded-2xl border border-emerald-200 bg-emerald-50/90 p-4 text-sm font-medium text-emerald-800">
                                    Anunțul a fost rezervat cu succes! Rezervarea este valabilă 48 de ore.
                                </div>
                            )}

                            {!isAuthenticated ? (
                                <p className="rounded-2xl bg-white/60 p-3.5 text-sm text-zinc-600">
                                    <Link to="/login" className="font-semibold text-zinc-950 underline">
                                        Autentifică-te
                                    </Link>{' '}
                                    pentru a putea rezerva acest anunț.
                                </p>
                            ) : isOwnListing ? (
                                listing.status === 'Draft' ? (
                                    <button
                                        onClick={handlePublish}
                                        disabled={publishing}
                                        className="w-full rounded-full bg-emerald-600 py-3.5 text-sm font-semibold text-white shadow-md transition hover:bg-emerald-700 disabled:opacity-50"
                                    >
                                        {publishing ? 'Se publică...' : 'Publică anunțul (Draft → Active)'}
                                    </button>
                                ) : (
                                    <p className="rounded-2xl bg-white/60 p-3.5 text-sm text-zinc-500">
                                        Acesta este anunțul tău — nu îl poți rezerva.
                                    </p>
                                )
                            ) : (
                                <button
                                    onClick={handleReserve}
                                    disabled={!canReserve || reserving}
                                    className="w-full rounded-full bg-zinc-900 py-3.5 text-sm font-semibold text-white shadow-md transition hover:bg-zinc-800 disabled:cursor-not-allowed disabled:opacity-45"
                                >
                                    {reserving
                                        ? 'Se rezervă...'
                                        : listing.status === 'Active'
                                            ? 'Rezervă anunțul (48h)'
                                            : `Indisponibil (${listing.status})`}
                                </button>
                            )}

                            {isAuthenticated && !isOwnListing && (
                                <button
                                    type="button"
                                    onClick={handleSendMessage}
                                    disabled={startingChat}
                                    className="w-full rounded-full border border-zinc-300/80 bg-white/75 py-3.5 text-sm font-semibold text-zinc-900 shadow-sm transition hover:bg-white disabled:cursor-not-allowed disabled:opacity-50"
                                >
                                    {startingChat ? 'Se deschide conversația...' : '💬 Trimite mesaj vânzătorului'}
                                </button>
                            )}
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}