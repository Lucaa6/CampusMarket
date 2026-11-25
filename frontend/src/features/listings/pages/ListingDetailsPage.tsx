import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ApiError } from '../../../shared/api/problemDetails';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { useAuth } from '../../auth/context/AuthContext';
import { listingsApi } from '../api/listingsApi';
import { getListingPrice, type ListingDto } from '../types/listing.types';

export function ListingDetailsPage() {
    const { id } = useParams<{ id: string }>();
    const { user, isAuthenticated } = useAuth();

    const [listing, setListing] = useState<ListingDto | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<unknown>(null);

    const [reserving, setReserving] = useState(false);
    const [reserveError, setReserveError] = useState<unknown>(null);
    const [reserveSuccess, setReserveSuccess] = useState(false);
    const [publishing, setPublishing] = useState(false);
    const [publishError, setPublishError] = useState<unknown>(null);

    useEffect(() => {
        if (!id) return;
        setLoading(true);
        listingsApi
            .getById(id)
            .then(setListing)
            .catch(setError)
            .finally(() => setLoading(false));
    }, [id]);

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

    const handlePublish = async () => {
        if (!listing) return;
        setPublishing(true);
        setPublishError(null);

        try {
            const updated = await listingsApi.publish(listing.id);
            setListing({ ...listing, status: updated.status });
        } catch (err) {
            setPublishError(err);
        } finally {
            setPublishing(false);
        }
    };

    if (loading) return <LoadingSpinner label="Se încarcă detaliile anunțului..." />;
    if (error) return <ErrorBanner error={error} />;
    if (!listing) return <p className="text-gray-600">Anunțul nu a fost găsit.</p>;

    const isOwnListing = user?.id === listing.sellerId;
    const canReserve = isAuthenticated && listing.status === 'Active' && !isOwnListing;

    return (
        <div className="mx-auto max-w-2xl">
            <Link to="/" className="text-sm font-medium text-blue-600 hover:underline">
                ← Înapoi la catalog
            </Link>

            <div className="mt-4 rounded-xl border border-gray-200 bg-white p-8 shadow-sm">
                <div className="flex items-center justify-between">
          <span className="rounded-md bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700">
            {listing.category}
          </span>
                    <span className="rounded-md bg-gray-100 px-3 py-1 text-xs font-semibold text-gray-800">
            Status: {listing.status}
          </span>
                </div>

                <h1 className="mt-4 text-3xl font-bold text-gray-900">{listing.title}</h1>

                <p className="mt-2 text-2xl font-bold text-blue-600">
                    {getListingPrice(listing).amount} {getListingPrice(listing).currency}
                </p>

                <dl className="mt-6 grid grid-cols-2 gap-4 border-t border-gray-100 pt-4 text-sm">
                    <div>
                        <dt className="text-gray-500">Condiție</dt>
                        <dd className="font-medium text-gray-900">{listing.condition}</dd>
                    </div>
                    {listing.ageInMonths !== undefined && (
                        <div>
                            <dt className="text-gray-500">Vechime</dt>
                            <dd className="font-medium text-gray-900">{listing.ageInMonths} luni</dd>
                        </div>
                    )}
                </dl>

                <div className="mt-6 space-y-3">
                    <ErrorBanner error={reserveError ?? publishError} />

                    {reserveSuccess && (
                        <div className="rounded-lg border border-green-300 bg-green-50 p-4 text-sm font-medium text-green-800">
                            Anunțul a fost rezervat cu succes! Rezervarea este valabilă 48 de ore.
                        </div>
                    )}

                    {!isAuthenticated ? (
                        <p className="text-sm text-gray-600">
                            <Link to="/login" className="font-medium text-blue-600 hover:underline">
                                Autentifică-te
                            </Link>{' '}
                            pentru a putea rezerva acest anunț.
                        </p>
                    ) : isOwnListing ? (
                        <div className="space-y-3">
                            {listing.status === 'Draft' && (
                                <button
                                    onClick={handlePublish}
                                    disabled={publishing}
                                    className="w-full rounded-lg bg-green-600 py-3 text-sm font-semibold text-white hover:bg-green-700 disabled:opacity-50"
                                >
                                    {publishing ? 'Se publică...' : 'Publică anunțul'}
                                </button>
                            )}
                            <p className="text-sm text-gray-500">
                                Acesta este anunțul tău — nu îl poți rezerva.
                            </p>
                        </div>
                    ) : (
                        <button
                            onClick={handleReserve}
                            disabled={!canReserve || reserving}
                            className="w-full rounded-lg bg-blue-600 py-3 text-sm font-semibold text-white hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-50"
                        >
                            {reserving
                                ? 'Se rezervă...'
                                : listing.status === 'Active'
                                    ? 'Rezervă anunțul (48h)'
                                    : `Indisponibil (${listing.status})`}
                        </button>
                    )}
                </div>
            </div>
        </div>
    );
}