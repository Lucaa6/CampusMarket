import { httpRequest } from '../../../shared/api/httpClient';
import type { MyReservationsResponse } from '../types/reservation.types';

export const reservationsApi = {
    getMine: (memberId: string) =>
        httpRequest<MyReservationsResponse>(`/members/${memberId}/reservations`),

    cancel: (reservationId: string) =>
        httpRequest<{ id: string; status: string }>(
            `/reservations/${reservationId}/cancel`,
            { method: 'POST' }
        ),

    confirmSale: (listingId: string) =>
        httpRequest<{ id: string; status: string; version: number }>(
            `/listings/${listingId}/confirm-sale`,
            { method: 'POST' }
        ),
};
