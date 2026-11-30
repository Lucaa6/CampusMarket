import { httpRequest } from '../../../shared/api/httpClient';
import type { PagedResult } from '../../../shared/types/common';
import {
    getListingPrice,
    type CreateListingRequest,
    type ListingDto,
    type ListingFilters,
    type SuggestPriceRequest,
    type SuggestPriceResponse,
} from '../types/listing.types';

export const listingsApi = {
    getAll: async (
        filters: ListingFilters,
        currentUserId?: string,
        onlyOwnListings = false
    ): Promise<PagedResult<ListingDto>> => {
        const params = new URLSearchParams();
        if (filters.category) params.set('category', filters.category);
        if (filters.minPrice) params.set('minPrice', filters.minPrice);
        if (filters.maxPrice) params.set('maxPrice', filters.maxPrice);
        params.set('pageSize', '100');

        const query = params.toString();
        const res = await httpRequest<
            PagedResult<ListingDto> | ListingDto[] | { items?: ListingDto[] }
        >(`/listings${query ? `?${query}` : ''}`);

        const rawItems: ListingDto[] = Array.isArray(res)
            ? res
            : Array.isArray(res?.items)
                ? res.items
                : [];

        // 1. Excludem Draft-urile altor utilizatori (sau păstrăm doar propriile anunțuri dacă onlyOwnListings = true) + aplicăm filtrele live
        const searchLower = filters.search.trim().toLowerCase();
        const min = filters.minPrice !== '' ? Number(filters.minPrice) : null;
        const max = filters.maxPrice !== '' ? Number(filters.maxPrice) : null;

        const filtered = rawItems.filter((item) => {
            if (onlyOwnListings) {
                if (!currentUserId || item.sellerId !== currentUserId) {
                    return false;
                }
            } else if (item.status === 'Draft' && (!currentUserId || item.sellerId !== currentUserId)) {
                return false;
            }
            if (filters.status && item.status !== filters.status) return false;
            if (searchLower && !item.title.toLowerCase().includes(searchLower)) return false;
            if (filters.category && item.category !== filters.category) return false;
            if (filters.condition && item.condition !== filters.condition) return false;

            const { amount } = getListingPrice(item);
            if (min !== null && amount < min) return false;
            if (max !== null && amount > max) return false;

            return true;
        });

        // 2. Paginare sigură (fără NaN și fără pagini goale)
        const totalCount = filtered.length;
        const start = (filters.page - 1) * filters.pageSize;
        const pagedItems = filtered.slice(start, start + filters.pageSize);

        return {
            items: pagedItems,
            totalCount,
            page: filters.page,
            pageSize: filters.pageSize,
        };
    },

    getById: (id: string) => httpRequest<ListingDto>(`/listings/${id}`),

    reserve: (listingId: string, buyerId: string) =>
        httpRequest<void>(`/listings/${listingId}/reserve`, {
            method: 'POST',
            body: { buyerId },
        }),

    create: (data: CreateListingRequest) =>
        httpRequest<ListingDto>('/listings', {
            method: 'POST',
            body: data,
        }),

    publish: (id: string) =>
        httpRequest<ListingDto>(`/listings/${id}/publish`, {
            method: 'POST',
        }),

    suggestPrice: (data: SuggestPriceRequest) =>
        httpRequest<SuggestPriceResponse>('/listings/price-suggestion', {
            method: 'POST',
            body: data,
        }),
};