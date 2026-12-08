import { createBrowserRouter } from 'react-router-dom';
import { Layout } from './Layout';
import { HomePage } from '../features/home/pages/HomePage';
import { LoginPage } from '../features/auth/pages/LoginPage';
import { ProfilePage } from '../features/auth/pages/ProfilePage';
import { RegisterPage } from '../features/auth/pages/RegisterPage';
import { CatalogPage } from '../features/listings/pages/CatalogPage';
import { CreateListingPage } from '../features/listings/pages/CreateListingPage';
import { ListingDetailsPage } from '../features/listings/pages/ListingDetailsPage';
import { MyListingsPage } from '../features/listings/pages/MyListingsPage';
import { MyFavoritesPage } from '../features/favorites/pages/MyFavoritesPage';
import { MyReservationsPage } from '../features/reservations/pages/MyReservationsPage';
import { ChatPage } from '../features/chat/pages/ChatPage';

export const router = createBrowserRouter([
    {
        path: '/',
        element: <Layout />,
        children: [
            { index: true, element: <HomePage /> },
            { path: 'catalog', element: <CatalogPage /> },
            { path: 'listings/new', element: <CreateListingPage /> },
            { path: 'listings/:id', element: <ListingDetailsPage /> },
            { path: 'my-listings', element: <MyListingsPage /> },
            { path: 'my-reservations', element: <MyReservationsPage /> },
            { path: 'my-favorites', element: <MyFavoritesPage /> },
            { path: 'chat', element: <ChatPage /> },
            { path: 'chat/:conversationId', element: <ChatPage /> },
            { path: 'profile', element: <ProfilePage /> },
            { path: 'login', element: <LoginPage /> },
            { path: 'register', element: <RegisterPage /> },
        ],
    },
]);