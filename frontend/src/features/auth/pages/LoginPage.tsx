import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { useAuth } from '../context/AuthContext';

export function LoginPage() {
    const { login } = useAuth();
    const navigate = useNavigate();

    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState<unknown>(null);
    const [submitting, setSubmitting] = useState(false);

    const handleSubmit = async (e: FormEvent) => {
        e.preventDefault();
        setError(null);
        setSubmitting(true);

        try {
            await login({ email: email.trim(), password });
            navigate('/catalog');
        } catch (err) {
            setError(err);
        } finally {
            setSubmitting(false);
        }
    };

    return (
        <div className="glass-card mx-auto mt-8 max-w-md rounded-3xl p-8">
            <h1 className="text-2xl font-extrabold tracking-tight text-zinc-950">
                Bine ai revenit
            </h1>
            <p className="mt-1 text-sm text-zinc-600">
                Intră în contul tău CampusMarket.
            </p>

            <form onSubmit={handleSubmit} noValidate className="mt-6 space-y-4">
                <ErrorBanner error={error} />

                <div>
                    <label className="block text-sm font-medium text-zinc-800">Email</label>
                    <input
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        placeholder="nume@campus.ro"
                        className="glass-input mt-1.5 w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400"
                    />
                </div>

                <div>
                    <label className="block text-sm font-medium text-zinc-800">Parolă</label>
                    <input
                        type="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        className="glass-input mt-1.5 w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900"
                    />
                </div>

                <button
                    type="submit"
                    disabled={submitting}
                    className="w-full rounded-full bg-zinc-900 py-3 text-sm font-semibold text-white shadow-md transition hover:bg-zinc-800 disabled:opacity-50"
                >
                    {submitting ? 'Se autentifică...' : 'Intră în cont'}
                </button>
            </form>

            <p className="mt-6 text-center text-sm text-zinc-600">
                Nu ai cont?{' '}
                <Link to="/register" className="font-semibold text-zinc-950 hover:underline">
                    Creează unul aici
                </Link>
            </p>
        </div>
    );
}