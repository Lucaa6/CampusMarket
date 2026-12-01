import type { ListingDto } from '../types/listing.types';

const API_ORIGIN = (import.meta.env.VITE_API_BASE_URL as string).replace(/\/api\/v1\/?$/, '');

export function resolveImageUrl(imageUrl?: string | null): string | undefined {
    if (!imageUrl || imageUrl.trim().length === 0) return undefined;
    const trimmed = imageUrl.trim();
    if (trimmed.startsWith('http://') || trimmed.startsWith('https://') || trimmed.startsWith('data:')) {
        return trimmed;
    }
    return `${API_ORIGIN}${trimmed.startsWith('/') ? '' : '/'}${trimmed}`;
}

export function getListingImage(listing: ListingDto): string | undefined {
    return resolveImageUrl(listing.imageUrl);
}