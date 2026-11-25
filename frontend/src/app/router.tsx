import { createBrowserRouter } from 'react-router-dom';
import { Layout } from './Layout';
import { LoginPage } from '../features/auth/pages/LoginPage';
import { RegisterPage } from '../features/auth/pages/RegisterPage';
import { CatalogPage } from '../features/listings/pages/CatalogPage';
import { CreateListingPage } from '../features/listings/pages/CreateListingPage';
import { ListingDetailsPage } from '../features/listings/pages/ListingDetailsPage';
import { MyReservationsPage } from '../features/reservations/pages/MyReservationsPage';

export const router = createBrowserRouter([
    {
        path: '/',
        element: <Layout />,
        children: [
            { index: true, element: <CatalogPage /> },
            { path: 'listings/new', element: <CreateListingPage /> },
            { path: 'listings/:id', element: <ListingDetailsPage /> },
            { path: 'my-reservations', element: <MyReservationsPage /> },
            { path: 'login', element: <LoginPage /> },
            { path: 'register', element: <RegisterPage /> },
        ],
    },
]);