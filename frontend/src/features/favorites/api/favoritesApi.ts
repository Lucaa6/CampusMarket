import { httpRequest } from '../../../shared/api/httpClient';
import { listingsApi } from '../../listings/api/listingsApi';
import type { MyFavoritesResponse } from '../types/favorite.types';

export const favoritesApi = {
    getMine: (memberId: string) =>
        httpRequest<MyFavoritesResponse>(`/members/${memberId}/favorites`),

    add: (listingId: string, memberId: string) =>
        listingsApi.addFavorite(listingId, memberId),

    remove: (listingId: string, memberId: string) =>
        listingsApi.removeFavorite(listingId, memberId),
};
