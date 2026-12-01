import type { ListingDto } from '../../listings/types/listing.types';

// The backend returns favorites as listing items (same shape as GetListings),
// newest favorite first.
export interface MyFavoritesResponse {
    count: number;
    items: ListingDto[];
}
