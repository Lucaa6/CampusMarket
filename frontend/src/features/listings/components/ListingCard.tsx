import { Link } from 'react-router-dom';
import { getListingPrice, type ListingDto } from '../types/listing.types';
import { getListingImage } from '../utils/listingImages';

const STATUS_STYLES: Record<string, string> = {
    Active: 'bg-emerald-500/90 text-white',
    Reserved: 'bg-amber-500/90 text-white',
    Draft: 'bg-violet-500/90 text-white',
    Sold: 'bg-zinc-700/85 text-white',
};

const CATEGORY_ICONS: Record<string, string> = {
    Laptops: '💻',
    Books: '📚',
    Textbooks: '📖',
    Electronics: '🎧',
    'Lab Equipment': '🔬',
};

export function ListingCard({ listing }: { listing: ListingDto }) {
    const { amount, currency } = getListingPrice(listing);
    const imageUrl = getListingImage(listing);

    return (
        <Link
            to={`/listings/${listing.id}`}
            className="glass-card group flex flex-col overflow-hidden rounded-3xl p-3 transition duration-300 hover:-translate-y-1 hover:bg-white/85"
        >
            <div className="relative h-44 w-full overflow-hidden rounded-2xl bg-gradient-to-br from-orange-100/70 via-white to-violet-100/70">
                {imageUrl ? (
                    <img
                        src={imageUrl}
                        alt={listing.title}
                        className="h-full w-full object-cover transition duration-300 group-hover:scale-105"
                    />
                ) : (
                    <div className="flex h-full w-full flex-col items-center justify-center gap-1 text-zinc-400">
                        <span className="text-4xl">{CATEGORY_ICONS[listing.category] ?? '📦'}</span>
                        <span className="text-[11px] font-medium">Fără fotografie</span>
                    </div>
                )}

                <span className="absolute left-2.5 top-2.5 rounded-full bg-white/85 px-2.5 py-0.5 text-[11px] font-semibold text-zinc-800 shadow-sm backdrop-blur-md">
          {listing.category}
        </span>

                <span
                    className={`absolute right-2.5 top-2.5 rounded-full px-2.5 py-0.5 text-[11px] font-semibold shadow-sm backdrop-blur-md ${
                        STATUS_STYLES[listing.status] ?? 'bg-zinc-600/85 text-white'
                    }`}
                >
          {listing.status}
        </span>
            </div>

            <div className="flex flex-1 flex-col justify-between px-2 pb-1 pt-3.5">
                <div>
                    <h2 className="line-clamp-2 text-base font-bold text-zinc-900">
                        {listing.title}
                    </h2>
                    <p className="mt-1 text-xs text-zinc-500">
                        Stare: <strong className="font-medium text-zinc-700">{listing.condition}</strong>
                    </p>
                </div>

                <div className="mt-4 flex items-center justify-between border-t border-zinc-200/60 pt-3">
          <span className="text-lg font-semibold text-zinc-950">
            {amount} {currency}
          </span>
                    <span className="text-xs font-semibold text-zinc-700 transition group-hover:translate-x-0.5 group-hover:text-zinc-950">
            Vezi detalii →
          </span>
                </div>
            </div>
        </Link>
    );
}