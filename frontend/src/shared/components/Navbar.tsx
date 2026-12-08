import { Link, NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../../features/auth/context/AuthContext';
import { useUnreadCount } from '../../features/chat/useUnreadCount';

export function Navbar() {
    const { user, isAuthenticated, logout } = useAuth();
    const navigate = useNavigate();
    const unread = useUnreadCount(isAuthenticated);

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    const navLinkClass = ({ isActive }: { isActive: boolean }) =>
        `rounded-full px-3.5 py-1.5 text-sm font-medium transition ${
            isActive
                ? 'bg-zinc-900/10 text-zinc-950'
                : 'text-zinc-600 hover:bg-white/70 hover:text-zinc-950'
        }`;

    return (
        <header className="sticky top-0 z-40 px-4 pt-4 sm:px-6">
            <div className="glass-nav mx-auto flex max-w-6xl items-center justify-between gap-4 rounded-full px-5 py-2.5">
                <Link
                    to="/"
                    className="shrink-0 text-lg font-semibold tracking-tight text-zinc-900"
                >
                    CampusMarket
                </Link>

                <nav className="hidden items-center gap-1 lg:flex">
                    <NavLink to="/" end className={navLinkClass}>
                        Acasă
                    </NavLink>
                    <NavLink to="/catalog" className={navLinkClass}>
                        Catalog
                    </NavLink>
                    <NavLink to="/listings/new" className={navLinkClass}>
                        Vinde acum
                    </NavLink>
                    {isAuthenticated && (
                        <>
                            <NavLink to="/my-listings" className={navLinkClass}>
                                Anunțurile mele
                            </NavLink>
                            <NavLink to="/my-reservations" className={navLinkClass}>
                                Rezervările mele
                            </NavLink>
                            <NavLink to="/my-favorites" className={navLinkClass}>
                                Favorite
                            </NavLink>
                            <NavLink to="/chat" className={navLinkClass}>
                                Mesaje
                                {unread > 0 && (
                                    <span
                                        className="ml-1.5 rounded-full bg-zinc-900 px-1.5 py-0.5 text-[10px] font-semibold text-white"
                                        aria-label={`${unread} mesaje necitite`}
                                    >
                                        {unread > 99 ? '99+' : unread}
                                    </span>
                                )}
                            </NavLink>
                        </>
                    )}
                </nav>

                <div className="flex shrink-0 items-center gap-2.5 text-sm">
                    {isAuthenticated ? (
                        <>
                            <Link
                                to="/profile"
                                className="hidden rounded-full px-3 py-1.5 text-zinc-700 transition hover:bg-white/70 sm:inline"
                            >
                                Salut,{' '}
                                <strong className="font-semibold text-zinc-950">
                                    {user?.firstName || user?.email}
                                </strong>
                            </Link>
                            <button
                                onClick={handleLogout}
                                className="rounded-full border border-zinc-300/80 bg-white/75 px-4 py-1.5 font-medium text-zinc-800 transition hover:bg-white"
                            >
                                Logout
                            </button>
                        </>
                    ) : (
                        <>
                            <Link
                                to="/login"
                                className="rounded-full px-3.5 py-1.5 font-medium text-zinc-700 transition hover:bg-white/70 hover:text-zinc-950"
                            >
                                Login
                            </Link>
                            <Link
                                to="/register"
                                className="rounded-full bg-zinc-900 px-4 py-1.5 font-medium text-white shadow-sm transition hover:bg-zinc-800"
                            >
                                Autentificare
                            </Link>
                        </>
                    )}
                </div>
            </div>
        </header>
    );
}