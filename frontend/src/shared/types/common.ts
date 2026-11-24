export type ListingCondition = 'New' | 'Good' | 'Worn';
export type ListingStatus = 'Draft' | 'Active' | 'Reserved' | 'Sold';

export interface PagedResult<T> {
    items: T[];
    totalCount: number;
    page: number;
    pageSize: number;
}