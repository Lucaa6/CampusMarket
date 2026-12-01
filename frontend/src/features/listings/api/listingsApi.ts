import { AUTH_TOKEN_KEY, httpRequest } from '../../../shared/api/httpClient';
import { ApiError } from '../../../shared/api/problemDetails';
import type { PagedResult } from '../../../shared/types/common';
import {
    getListingPrice,
    type CreateListingRequest,
    type ListingDto,
    type ListingFilters,
    type SuggestPriceRequest,
    type SuggestPriceResponse,
} from '../types/listing.types';

const BASE_URL = import.meta.env.VITE_API_BASE_URL as string;

export const listingsApi = {
    uploadImage: async (file: File): Promise<string> => {
        const formData = new FormData();
        formData.append('file', file);

        const token = localStorage.getItem(AUTH_TOKEN_KEY);
        const headers: Record<string, string> = {};
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        const response = await fetch(`${BASE_URL}/uploads/images`, {
            method: 'POST',
            headers,
            body: formData,
        });

        if (!response.ok) {
            const rawText = await response.text().catch(() => '');
            let problem;
            try {
                problem = rawText ? JSON.parse(rawText) : undefined;
            } catch {
                // ignore
            }
            throw new ApiError(response.status, problem, rawText);
        }

        const data = (await response.json()) as { imageUrl: string };
        return data.imageUrl;
    },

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

        const searchLower = filters.search.trim().toLowerCase();
        const min = filters.minPrice !== '' ? Number(filters.minPrice) : null;
        const max = filters.maxPrice !== '' ? Number(filters.maxPrice) : null;

        const filtered = rawItems.filter((item) => {
            if (onlyOwnListings) {
                if (!currentUserId || item.sellerId !== currentUserId) return false;
            } else if (
                item.status === 'Draft' &&
                (!currentUserId || item.sellerId !== currentUserId)
            ) {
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

    addFavorite: (listingId: string, memberId: string) =>
        httpRequest<{ listingId: string; memberId: string }>(
            `/listings/${listingId}/favorite`,
            {
                method: 'POST',
                body: { memberId },
            }
        ),

    removeFavorite: (listingId: string, memberId: string) =>
        httpRequest<void>(`/listings/${listingId}/favorite`, {
            method: 'DELETE',
            body: { memberId },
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