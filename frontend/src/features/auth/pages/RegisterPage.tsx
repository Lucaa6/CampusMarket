import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { useAuth } from '../context/AuthContext';

export function RegisterPage() {
    const { register, login } = useAuth();
    const navigate = useNavigate();

    const [firstName, setFirstName] = useState('');
    const [lastName, setLastName] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState<unknown>(null);
    const [submitting, setSubmitting] = useState(false);

    const handleSubmit = async (e: FormEvent) => {
        e.preventDefault();
        setError(null);

        if (password.length < 6) {
            setError(new Error('Parola trebuie să aibă cel puțin 6 caractere.'));
            return;
        }

        setSubmitting(true);
        try {
            await register({
                firstName: firstName.trim(),
                lastName: lastName.trim(),
                email: email.trim(),
                password,
            });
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
                Creează cont
            </h1>
            <p className="mt-1 text-sm text-zinc-600">
                Alătură-te comunității CampusMarket.
            </p>

            <form onSubmit={handleSubmit} className="mt-6 space-y-4">
                <ErrorBanner error={error} />

                <div className="grid grid-cols-2 gap-3">
                    <div>
                        <label className="block text-sm font-medium text-zinc-800">Prenume</label>
                        <input
                            type="text"
                            required
                            value={firstName}
                            onChange={(e) => setFirstName(e.target.value)}
                            className="glass-input mt-1.5 w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900"
                        />
                    </div>
                    <div>
                        <label className="block text-sm font-medium text-zinc-800">Nume</label>
                        <input
                            type="text"
                            required
                            value={lastName}
                            onChange={(e) => setLastName(e.target.value)}
                            className="glass-input mt-1.5 w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900"
                        />
                    </div>
                </div>

                <div>
                    <label className="block text-sm font-medium text-zinc-800">Email</label>
                    <input
                        type="email"
                        required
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
                        required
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
                    {submitting ? 'Se creează contul...' : 'Creează cont'}
                </button>
            </form>

            <p className="mt-6 text-center text-sm text-zinc-600">
                Ai deja cont?{' '}
                <Link to="/login" className="font-semibold text-zinc-950 hover:underline">
                    Autentifică-te
                </Link>
            </p>
        </div>
    );
}