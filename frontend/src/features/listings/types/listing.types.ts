import type { ListingCondition, ListingStatus } from '../../../shared/types/common';

export interface MoneyDto {
    amount: number;
    currency: string;
}

export interface ListingDto {
    id: string;
    sellerId: string;
    title: string;
    category: string;
    condition: ListingCondition;
    ageInMonths?: number;
    askingPrice?: MoneyDto;
    price?: number;
    currency?: string;
    status: ListingStatus;
    imageUrl?: string;
    createdAt?: string;
}

export function getListingPrice(listing: ListingDto): { amount: number; currency: string } {
    const amount = listing.askingPrice?.amount ?? listing.price ?? 0;
    const currency = listing.askingPrice?.currency ?? listing.currency ?? 'RON';
    return { amount, currency };
}

export interface ListingFilters {
    search: string;
    category: string;
    condition: ListingCondition | '';
    status: ListingStatus | '';
    minPrice: string;
    maxPrice: string;
    page: number;
    pageSize: number;
}

export interface CreateListingRequest {
    sellerId: string;
    title: string;
    category: string;
    condition: ListingCondition;
    ageInMonths: number;
    price: number;
    currency?: string;
    imageUrl?: string;
}

export interface SuggestPriceRequest {
    category: string;
    condition: ListingCondition;
    ageInMonths: number;
    listPrice: number;
}

export interface SuggestPriceResponse {
    suggestedPrice: number;
    minPrice: number;
    maxPrice: number;
    rmse: number;
    currency: string;
    isColdStart: boolean;
    message?: string | null;
}