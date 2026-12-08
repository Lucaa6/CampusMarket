import { useEffect, useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { authApi } from '../api/authApi';
import { useAuth } from '../context/AuthContext';

export function ProfilePage() {
    const { user, isAuthenticated, updateCurrentUser } = useAuth();

    const [firstName, setFirstName] = useState('');
    const [lastName, setLastName] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [confirmPassword, setConfirmPassword] = useState('');

    const [loading, setLoading] = useState(true);
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState<unknown>(null);
    const [successMessage, setSuccessMessage] = useState<string | null>(null);

    useEffect(() => {
        if (!isAuthenticated || !user?.id) {
            setLoading(false);
            return;
        }

        let active = true;
        setLoading(true);
        setError(null);

        authApi
            .getMember(user.id)
            .then((member) => {
                if (!active) return;
                setFirstName(member.firstName);
                setLastName(member.lastName);
                setEmail(member.email);
            })
            .catch((err) => {
                if (!active) return;
                setError(err);
            })
            .finally(() => {
                if (active) setLoading(false);
            });

        return () => {
            active = false;
        };
    }, [isAuthenticated, user?.id]);

    if (!isAuthenticated || !user?.id) {
        return (
            <div className="glass-card mx-auto mt-10 max-w-md rounded-3xl p-8 text-center">
                <h1 className="text-2xl font-extrabold tracking-tight text-zinc-950">
                    Profilul meu
                </h1>
                <p className="mt-2 text-sm text-zinc-600">
                    Trebuie să fii autentificat pentru a-ți edita profilul.
                </p>
                <Link
                    to="/login"
                    className="mt-6 inline-block rounded-full bg-zinc-900 px-6 py-2.5 text-sm font-semibold text-white shadow-sm transition hover:bg-zinc-800"
                >
                    Autentifică-te
                </Link>
            </div>
        );
    }

    const handleSubmit = async (e: FormEvent) => {
        e.preventDefault();
        setError(null);
        setSuccessMessage(null);

        if (password !== '' || confirmPassword !== '') {
            if (password.length < 6) {
                setError(new Error('Parola nouă trebuie să aibă cel puțin 6 caractere.'));
                return;
            }
            if (password !== confirmPassword) {
                setError(new Error('Parolele nu coincid.'));
                return;
            }
        }

        setSubmitting(true);
        try {
            const updated = await authApi.updateProfile(user.id, {
                firstName: firstName.trim(),
                lastName: lastName.trim(),
                email: email.trim(),
                ...(password ? { password } : {}),
            });

            updateCurrentUser({
                firstName: updated.firstName,
                email: updated.email,
            });
            setPassword('');
            setConfirmPassword('');
            setSuccessMessage('Profilul a fost actualizat cu succes.');
        } catch (err) {
            setError(err);
        } finally {
            setSubmitting(false);
        }
    };

    if (loading) {
        return <LoadingSpinner label="Se încarcă profilul..." />;
    }

    return (
        <div className="glass-card mx-auto mt-6 max-w-md rounded-3xl p-8">
            <h1 className="text-2xl font-extrabold tracking-tight text-zinc-950">
                Profilul meu
            </h1>
            <p className="mt-1 text-sm text-zinc-600">
                Actualizează datele contului tău sau schimbă parola.
            </p>

            <form onSubmit={handleSubmit} className="mt-6 space-y-4">
                <ErrorBanner error={error} />

                {successMessage && (
                    <div className="rounded-2xl border border-emerald-200/90 bg-emerald-50/85 px-4 py-3 text-sm font-medium text-emerald-800 backdrop-blur-md">
                        {successMessage}
                    </div>
                )}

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

                <div className="border-t border-zinc-200/70 pt-4">
                    <p className="text-xs font-medium text-zinc-500">
                        Schimbare parolă (opțional — lasă gol dacă nu vrei să o modifici)
                    </p>

                    <div className="mt-3 space-y-3">
                        <div>
                            <label className="block text-sm font-medium text-zinc-800">
                                Parolă nouă
                            </label>
                            <input
                                type="password"
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                                placeholder="Minim 6 caractere"
                                className="glass-input mt-1.5 w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400"
                            />
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-zinc-800">
                                Confirmă parola nouă
                            </label>
                            <input
                                type="password"
                                value={confirmPassword}
                                onChange={(e) => setConfirmPassword(e.target.value)}
                                placeholder="Repetă parola nouă"
                                className="glass-input mt-1.5 w-full rounded-2xl px-4 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400"
                            />
                        </div>
                    </div>
                </div>

                <button
                    type="submit"
                    disabled={submitting}
                    className="w-full rounded-full bg-zinc-900 py-3 text-sm font-semibold text-white shadow-md transition hover:bg-zinc-800 disabled:opacity-50"
                >
                    {submitting ? 'Se salvează...' : 'Salvează modificările'}
                </button>
            </form>
        </div>
    );
}