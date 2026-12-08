import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import type { ListingCondition } from '../../../shared/types/common';
import { useAuth } from '../../auth/context/AuthContext';
import { listingsApi } from '../api/listingsApi';
import { ImageUploader } from '../components/ImageUploader';
import type { SuggestPriceResponse } from '../types/listing.types';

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

export function CreateListingPage() {
    const { user, isAuthenticated } = useAuth();
    const navigate = useNavigate();

    const [title, setTitle] = useState('');
    const [category, setCategory] = useState('Laptops');
    const [condition, setCondition] = useState<ListingCondition>('Good');
    const [ageInMonths, setAgeInMonths] = useState('6');
    const [price, setPrice] = useState('');
    const [imageUrl, setImageUrl] = useState('');
    const [publishImmediately, setPublishImmediately] = useState(true);

    const [suggestion, setSuggestion] = useState<SuggestPriceResponse | null>(null);
    const [aiLoading, setAiLoading] = useState(false);
    const [aiError, setAiError] = useState<unknown>(null);
    const [validationError, setValidationError] = useState<string | null>(null);

    const [submitting, setSubmitting] = useState(false);
    const [submitError, setSubmitError] = useState<unknown>(null);

    if (!isAuthenticated || !user?.id) {
        return (
            <div className="glass-card mx-auto mt-10 max-w-md rounded-3xl p-8 text-center">
                <h1 className="text-2xl font-extrabold text-zinc-950">Autentificare necesară</h1>
                <p className="mt-2 text-sm text-zinc-600">
                    Trebuie să fii autentificat pentru a publica un anunț.
                </p>
                <Link
                    to="/login"
                    className="mt-6 inline-block rounded-full bg-zinc-900 px-6 py-2.5 text-sm font-semibold text-white hover:bg-zinc-800"
                >
                    Mergi la Login
                </Link>
            </div>
        );
    }

    const handleSuggestPrice = async () => {
        setAiError(null);
        setValidationError(null);

        const parsedAge = Number(ageInMonths);
        const parsedPrice = Number(price);

        if (!category.trim()) {
            setValidationError('Selectează o categorie înainte de a cere sugestia AI.');
            return;
        }
        if (ageInMonths === '' || Number.isNaN(parsedAge) || parsedAge < 0) {
            setValidationError('Introdu o vechime validă în luni (0 sau mai mare).');
            return;
        }
        if (price === '' || Number.isNaN(parsedPrice) || parsedPrice <= 0) {
            setValidationError(
                'Introdu un preț inițial mai mare decât 0 pentru ca AI-ul să poată estima valoarea.'
            );
            return;
        }

        setAiLoading(true);
        try {
            const res = await listingsApi.suggestPrice({
                category,
                condition,
                ageInMonths: parsedAge,
                listPrice: parsedPrice,
            });
            setSuggestion(res);
        } catch (err) {
            setAiError(err);
            setSuggestion(null);
        } finally {
            setAiLoading(false);
        }
    };

    const handleApplySuggestedPrice = () => {
        if (!suggestion) return;
        setPrice(suggestion.suggestedPrice.toFixed(2));
    };

    const handleSubmit = async (e: FormEvent) => {
        e.preventDefault();
        setSubmitError(null);
        setValidationError(null);

        const parsedAge = Number(ageInMonths);
        const parsedPrice = Number(price);

        if (!title.trim()) {
            setValidationError('Titlul anunțului este obligatoriu.');
            return;
        }
        if (Number.isNaN(parsedAge) || parsedAge < 0) {
            setValidationError('Vechimea produsului trebuie să fie un număr >= 0.');
            return;
        }
        if (Number.isNaN(parsedPrice) || parsedPrice <= 0) {
            setValidationError('Prețul cerut trebuie să fie mai mare decât 0.');
            return;
        }

        setSubmitting(true);
        try {
            const created = await listingsApi.create({
                sellerId: user.id,
                title: title.trim(),
                category,
                condition,
                ageInMonths: parsedAge,
                price: parsedPrice,
                currency: 'RON',
                imageUrl: imageUrl || undefined,
            });

            if (publishImmediately) {
                await listingsApi.publish(created.id);
            }

            navigate(`/listings/${created.id}`);
        } catch (err) {
            setSubmitError(err);
        } finally {
            setSubmitting(false);
        }
    };

    return (
        <div className="mx-auto max-w-2xl pt-2">
            <div className="mb-5 flex flex-wrap items-center justify-between gap-2">
                <div>
                    <h1 className="text-2xl font-extrabold tracking-tight text-zinc-950">
                        Adaugă un anunț nou
                    </h1>
                    <p className="mt-1 text-sm text-zinc-600">
                        Încarcă o poză clară, completează detaliile și folosește asistentul AI pentru preț.
                    </p>
                </div>
                <Link
                    to="/catalog"
                    className="text-sm font-medium text-zinc-600 transition hover:text-zinc-950"
                >
                    ← Înapoi la catalog
                </Link>
            </div>

            <div className="glass-card rounded-3xl p-6 sm:p-8">
                <ErrorBanner error={submitError ?? aiError} />

                {validationError && (
                    <div className="mb-5 rounded-2xl border border-amber-200/90 bg-amber-50/85 px-4 py-3 text-sm font-medium text-amber-800 backdrop-blur-md">
                        {validationError}
                    </div>
                )}

                <form onSubmit={handleSubmit} noValidate className="space-y-5">
                    <ImageUploader value={imageUrl} onChange={setImageUrl} />

                    <div>
                        <label className="mb-1.5 block text-sm font-medium text-zinc-800">
                            Titlu anunț
                        </label>
                        <input
                            type="text"
                            required
                            value={title}
                            onChange={(e) => setTitle(e.target.value)}
                            placeholder="ex: MacBook Air M1 256GB sau Manual Algoritmi"
                            className="glass-input w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400"
                        />
                    </div>

                    <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
                        <div>
                            <label className="mb-1.5 block text-sm font-medium text-zinc-800">
                                Categorie
                            </label>
                            <select
                                value={category}
                                onChange={(e) => {
                                    setCategory(e.target.value);
                                    setSuggestion(null);
                                }}
                                className="glass-input w-full rounded-2xl px-3.5 py-2.5 text-sm text-zinc-900"
                            >
                                {CATEGORIES.map((c) => (
                                    <option key={c} value={c}>
                                        {c}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div>
                            <label className="mb-1.5 block text-sm font-medium text-zinc-800">
                                Condiție
                            </label>
                            <select
                                value={condition}
                                onChange={(e) => {
                                    setCondition(e.target.value as ListingCondition);
                                    setSuggestion(null);
                                }}
                                className="glass-input w-full rounded-2xl px-3.5 py-2.5 text-sm text-zinc-900"
                            >
                                {CONDITIONS.map((c) => (
                                    <option key={c} value={c}>
                                        {c}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div>
                            <label className="mb-1.5 block text-sm font-medium text-zinc-800">
                                Vechime (luni)
                            </label>
                            <input
                                type="number"
                                min={0}
                                required
                                value={ageInMonths}
                                onChange={(e) => {
                                    setAgeInMonths(e.target.value);
                                    setSuggestion(null);
                                }}
                                className="glass-input w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900"
                            />
                        </div>
                    </div>

                    <div>
                        <label className="mb-1.5 block text-sm font-medium text-zinc-800">
                            Preț cerut / de listare (RON)
                        </label>
                        <div className="flex flex-col gap-2.5 sm:flex-row">
                            <input
                                type="number"
                                min={1}
                                step="0.01"
                                required
                                value={price}
                                onChange={(e) => setPrice(e.target.value)}
                                placeholder="ex: 1200"
                                className="glass-input w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400"
                            />
                            <button
                                type="button"
                                onClick={handleSuggestPrice}
                                disabled={aiLoading}
                                className="shrink-0 rounded-2xl border border-violet-300/90 bg-violet-50/80 px-4 py-2.5 text-sm font-semibold text-violet-900 backdrop-blur-md transition hover:bg-violet-100/90 disabled:opacity-50"
                            >
                                {aiLoading ? 'Se calculează...' : '✨ Sugerează preț cu AI'}
                            </button>
                        </div>
                    </div>

                    {suggestion && (
                        <div
                            className={`rounded-2xl border p-4 backdrop-blur-md ${
                                suggestion.isColdStart
                                    ? 'border-amber-300/80 bg-amber-50/85'
                                    : 'border-violet-200/90 bg-violet-50/80'
                            }`}
                        >
                            <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                                <div>
                                    <div className="flex items-center gap-2">
                    <span className="text-xs font-semibold uppercase tracking-wide text-violet-800">
                      Estimare ML.NET (FastTree)
                    </span>
                                        {suggestion.isColdStart && (
                                            <span className="rounded-full bg-amber-200/90 px-2.5 py-0.5 text-xs font-semibold text-amber-950">
                        Cold Start
                      </span>
                                        )}
                                    </div>
                                    <p className="mt-1 text-xl font-extrabold text-zinc-950">
                                        {suggestion.suggestedPrice.toFixed(2)} {suggestion.currency}
                                    </p>
                                    <p className="text-xs text-zinc-600">
                                        Interval estimativ (± RMSE {suggestion.rmse.toFixed(2)}):{' '}
                                        <strong className="text-zinc-900">
                                            {suggestion.minPrice.toFixed(2)} – {suggestion.maxPrice.toFixed(2)}{' '}
                                            {suggestion.currency}
                                        </strong>
                                    </p>
                                    {suggestion.message && (
                                        <p className="mt-1.5 text-xs font-medium text-amber-800">
                                            {suggestion.message}
                                        </p>
                                    )}
                                </div>

                                <button
                                    type="button"
                                    onClick={handleApplySuggestedPrice}
                                    className="shrink-0 rounded-full bg-zinc-900 px-4 py-2 text-xs font-semibold text-white transition hover:bg-zinc-800"
                                >
                                    Aplică prețul sugerat
                                </button>
                            </div>
                        </div>
                    )}

                    <label className="flex cursor-pointer items-center gap-2.5 rounded-2xl border border-white/80 bg-white/50 px-4 py-3 text-sm text-zinc-700">
                        <input
                            id="publishNow"
                            type="checkbox"
                            checked={publishImmediately}
                            onChange={(e) => setPublishImmediately(e.target.checked)}
                            className="h-4 w-4 rounded accent-zinc-900"
                        />
                        <span>Publică anunțul imediat (devine vizibil în catalog)</span>
                    </label>

                    <button
                        type="submit"
                        disabled={submitting}
                        className="w-full rounded-full bg-zinc-900 py-3 text-sm font-semibold text-white shadow-md transition hover:bg-zinc-800 disabled:opacity-50"
                    >
                        {submitting ? 'Se salvează...' : 'Creează anunț'}
                    </button>
                </form>
            </div>
        </div>
    );
}