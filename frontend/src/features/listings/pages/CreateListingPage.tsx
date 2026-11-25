import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import type { ListingCondition } from '../../../shared/types/common';
import { useAuth } from '../../auth/context/AuthContext';
import { listingsApi } from '../api/listingsApi';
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
    const [publishImmediately, setPublishImmediately] = useState(true);

    const [suggestion, setSuggestion] = useState<SuggestPriceResponse | null>(null);
    const [aiLoading, setAiLoading] = useState(false);
    const [aiError, setAiError] = useState<unknown>(null);
    const [validationError, setValidationError] = useState<string | null>(null);

    const [submitting, setSubmitting] = useState(false);
    const [submitError, setSubmitError] = useState<unknown>(null);

    if (!isAuthenticated || !user?.id) {
        return (
            <div className="mx-auto mt-10 max-w-md rounded-xl border border-gray-200 bg-white p-6 text-center shadow-sm">
                <h1 className="text-xl font-bold text-gray-900">Autentificare necesară</h1>
                <p className="mt-2 text-sm text-gray-600">
                    Trebuie să fii autentificat pentru a publica un anunț.
                </p>
                <Link
                    to="/login"
                    className="mt-4 inline-block rounded-lg bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700"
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
            setValidationError('Introdu un preț inițial mai mare decât 0 pentru ca AI-ul să poată estima valoarea.');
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
        <div className="mx-auto max-w-2xl">
            <div className="mb-6 flex items-center justify-between">
                <div>
                    <h1 className="text-2xl font-bold text-gray-900">Adaugă un anunț nou</h1>
                    <p className="mt-1 text-sm text-gray-500">
                        Completează detaliile produsului și folosește asistentul AI pentru o estimare de preț.
                    </p>
                </div>
                <Link to="/" className="text-sm font-medium text-gray-600 hover:text-blue-600">
                    ← Înapoi la catalog
                </Link>
            </div>

            <div className="rounded-xl border border-gray-200 bg-white p-6 shadow-sm">
                <ErrorBanner error={submitError ?? aiError} />

                {validationError && (
                    <div className="mb-4 rounded-lg border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-800">
                        {validationError}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="space-y-5">
                    <div>
                        <label className="mb-1 block text-sm font-medium text-gray-700">
                            Titlu anunț
                        </label>
                        <input
                            type="text"
                            required
                            value={title}
                            onChange={(e) => setTitle(e.target.value)}
                            placeholder="ex: MacBook Air M1 256GB sau Manual Algoritmi"
                            className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                        />
                    </div>

                    <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
                        <div>
                            <label className="mb-1 block text-sm font-medium text-gray-700">
                                Categorie
                            </label>
                            <select
                                value={category}
                                onChange={(e) => {
                                    setCategory(e.target.value);
                                    setSuggestion(null);
                                }}
                                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                            >
                                {CATEGORIES.map((c) => (
                                    <option key={c} value={c}>
                                        {c}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div>
                            <label className="mb-1 block text-sm font-medium text-gray-700">
                                Condiție
                            </label>
                            <select
                                value={condition}
                                onChange={(e) => {
                                    setCondition(e.target.value as ListingCondition);
                                    setSuggestion(null);
                                }}
                                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                            >
                                {CONDITIONS.map((c) => (
                                    <option key={c} value={c}>
                                        {c}
                                    </option>
                                ))}
                            </select>
                        </div>

                        <div>
                            <label className="mb-1 block text-sm font-medium text-gray-700">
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
                                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                            />
                        </div>
                    </div>

                    <div>
                        <label className="mb-1 block text-sm font-medium text-gray-700">
                            Preț cerut / de listare (RON)
                        </label>
                        <div className="flex flex-col gap-2 sm:flex-row">
                            <input
                                type="number"
                                min={1}
                                step="0.01"
                                required
                                value={price}
                                onChange={(e) => setPrice(e.target.value)}
                                placeholder="ex: 1200"
                                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                            />
                            <button
                                type="button"
                                onClick={handleSuggestPrice}
                                disabled={aiLoading}
                                className="shrink-0 rounded-lg border border-indigo-600 bg-indigo-50 px-4 py-2 text-sm font-semibold text-indigo-700 hover:bg-indigo-100 disabled:opacity-50"
                            >
                                {aiLoading ? 'Se calculează...' : '✨ Sugerează preț cu AI'}
                            </button>
                        </div>
                    </div>

                    {suggestion && (
                        <div
                            className={`rounded-xl border p-4 ${suggestion.isColdStart
                                    ? 'border-amber-300 bg-amber-50'
                                    : 'border-indigo-200 bg-indigo-50'
                                }`}
                        >
                            <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                                <div>
                                    <div className="flex items-center gap-2">
                                        <span className="text-xs font-semibold uppercase tracking-wide text-indigo-700">
                                            Estimare ML.NET (FastTree)
                                        </span>
                                        {suggestion.isColdStart && (
                                            <span className="rounded-full bg-amber-200 px-2 py-0.5 text-xs font-semibold text-amber-900">
                                                Cold Start
                                            </span>
                                        )}
                                    </div>
                                    <p className="mt-1 text-xl font-bold text-gray-900">
                                        {suggestion.suggestedPrice.toFixed(2)} {suggestion.currency}
                                    </p>
                                    <p className="text-xs text-gray-600">
                                        Interval estimativ (± RMSE {suggestion.rmse.toFixed(2)}):{' '}
                                        <strong>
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
                                    className="shrink-0 rounded-lg bg-indigo-600 px-3 py-2 text-xs font-semibold text-white hover:bg-indigo-700"
                                >
                                    Aplică prețul sugerat
                                </button>
                            </div>
                        </div>
                    )}

                    <div className="flex items-center gap-2">
                        <input
                            id="publishNow"
                            type="checkbox"
                            checked={publishImmediately}
                            onChange={(e) => setPublishImmediately(e.target.checked)}
                            className="h-4 w-4 rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                        />
                        <label htmlFor="publishNow" className="text-sm text-gray-700">
                            Publică anunțul imediat (devine vizibil în catalog)
                        </label>
                    </div>

                    <button
                        type="submit"
                        disabled={submitting}
                        className="w-full rounded-lg bg-blue-600 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-50"
                    >
                        {submitting ? 'Se salvează...' : 'Creează anunț'}
                    </button>
                </form>
            </div>
        </div>
    );
}
