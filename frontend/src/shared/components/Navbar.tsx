import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../features/auth/context/AuthContext';

export function Navbar() {
    const { user, isAuthenticated, logout } = useAuth();
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    return (
        <header className="border-b border-gray-200 bg-white">
            <div className="mx-auto flex max-w-6xl items-center justify-between px-4 py-3">
                <Link to="/" className="text-xl font-bold text-blue-600">
                    CampusMarket
                </Link>

                <nav className="flex items-center gap-4 text-sm">
                    <Link to="/" className="font-medium text-gray-700 hover:text-blue-600">
                        Anunțuri
                    </Link>

                    {isAuthenticated ? (
                        <>
                            <Link to="/my-listings" className="font-medium text-gray-700 hover:text-blue-600">
                                Anunțurile mele
                            </Link>
                            <Link to="/my-reservations" className="font-medium text-gray-700 hover:text-blue-600">
                                Rezervările mele
                            </Link>
                            <Link
                                to="/listings/new"
                                className="rounded-lg bg-blue-600 px-3 py-1.5 font-medium text-white hover:bg-blue-700"
                            >
                                + Adaugă anunț
                            </Link>
                            <Link to="/profile" className="text-gray-500 hover:text-blue-600">
                                Salut, <strong className="text-gray-800 hover:text-blue-600">{user?.firstName || user?.email}</strong>
                            </Link>
                            <button
                                onClick={handleLogout}
                                className="rounded-lg border border-gray-300 px-3 py-1.5 font-medium text-gray-700 hover:bg-gray-100"
                            >
                                Logout
                            </button>
                        </>
                    ) : (
                        <>
                            <Link to="/login" className="font-medium text-gray-700 hover:text-blue-600">
                                Login
                            </Link>
                            <Link
                                to="/register"
                                className="rounded-lg bg-blue-600 px-3 py-1.5 font-medium text-white hover:bg-blue-700"
                            >
                                Register
                            </Link>
                        </>
                    )}
                </nav>
            </div>
        </header>
    );
}