export type ReservationStatus = 'Active' | 'Cancelled' | 'Completed' | 'Expired';

export interface ReservationItemDto {
    id: string;
    listingId: string;
    createdAt: string;
    expiresAt: string;
    status: ReservationStatus;
}

export interface MyReservationsResponse {
    count: number;
    items: ReservationItemDto[];
}
