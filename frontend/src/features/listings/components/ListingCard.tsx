import { Link } from 'react-router-dom';
import { getListingPrice, type ListingDto } from '../types/listing.types';

const STATUS_STYLES: Record<string, string> = {
    Active: 'bg-green-100 text-green-800',
    Reserved: 'bg-amber-100 text-amber-800',
    Draft: 'bg-slate-100 text-slate-700',
    Sold: 'bg-gray-200 text-gray-700',
};

export function ListingCard({ listing }: { listing: ListingDto }) {
    const { amount, currency } = getListingPrice(listing);

    return (
        <Link
            to={`/listings/${listing.id}`}
            className="flex flex-col justify-between rounded-xl border border-gray-200 bg-white p-5 shadow-sm transition hover:border-blue-400 hover:shadow-md"
        >
            <div>
                <div className="flex items-start justify-between gap-2">
          <span className="rounded-md bg-blue-50 px-2.5 py-0.5 text-xs font-medium text-blue-700">
            {listing.category}
          </span>
                    <span
                        className={`rounded-md px-2.5 py-0.5 text-xs font-medium ${
                            STATUS_STYLES[listing.status] ?? 'bg-gray-100 text-gray-700'
                        }`}
                    >
            {listing.status}
          </span>
                </div>

                <h2 className="mt-3 text-lg font-semibold text-gray-900 line-clamp-2">
                    {listing.title}
                </h2>

                <p className="mt-1 text-xs text-gray-500">
                    Condiție: <strong className="text-gray-700">{listing.condition}</strong>
                </p>
            </div>

            <div className="mt-4 flex items-center justify-between border-t border-gray-100 pt-3">
        <span className="text-xl font-bold text-gray-900">
          {amount} {currency}
        </span>
                <span className="text-sm font-medium text-blue-600">Vezi detalii →</span>
            </div>
        </Link>
    );
}