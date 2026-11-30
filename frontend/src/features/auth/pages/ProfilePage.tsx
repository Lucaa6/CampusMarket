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
            <div className="mx-auto max-w-md rounded-xl border border-gray-200 bg-white p-8 text-center shadow-sm">
                <h1 className="text-xl font-bold text-gray-900">Profilul meu</h1>
                <p className="mt-2 text-sm text-gray-600">
                    Trebuie să fii autentificat pentru a-ți edita profilul.
                </p>
                <Link
                    to="/login"
                    className="mt-4 inline-block rounded-lg bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700"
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
        <div className="mx-auto max-w-md rounded-xl border border-gray-200 bg-white p-8 shadow-sm">
            <h1 className="text-2xl font-bold text-gray-900">Profilul meu</h1>
            <p className="mt-1 text-sm text-gray-600">
                Actualizează datele contului tău sau schimbă parola.
            </p>

            <form onSubmit={handleSubmit} className="mt-6 space-y-4">
                <ErrorBanner error={error} />

                {successMessage && (
                    <div className="rounded-lg border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-800">
                        {successMessage}
                    </div>
                )}

                <div className="grid grid-cols-2 gap-3">
                    <div>
                        <label className="block text-sm font-medium text-gray-700">Prenume</label>
                        <input
                            type="text"
                            required
                            value={firstName}
                            onChange={(e) => setFirstName(e.target.value)}
                            className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                        />
                    </div>
                    <div>
                        <label className="block text-sm font-medium text-gray-700">Nume</label>
                        <input
                            type="text"
                            required
                            value={lastName}
                            onChange={(e) => setLastName(e.target.value)}
                            className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                        />
                    </div>
                </div>

                <div>
                    <label className="block text-sm font-medium text-gray-700">Email</label>
                    <input
                        type="email"
                        required
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        placeholder="nume@campus.ro"
                        className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                    />
                </div>

                <div className="border-t border-gray-200 pt-4">
                    <p className="text-xs font-medium text-gray-500">
                        Schimbare parolă (opțional — lasă gol dacă nu vrei să o modifici)
                    </p>

                    <div className="mt-3 space-y-3">
                        <div>
                            <label className="block text-sm font-medium text-gray-700">
                                Parolă nouă
                            </label>
                            <input
                                type="password"
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                                placeholder="Minim 6 caractere"
                                className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                            />
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-gray-700">
                                Confirmă parola nouă
                            </label>
                            <input
                                type="password"
                                value={confirmPassword}
                                onChange={(e) => setConfirmPassword(e.target.value)}
                                placeholder="Repetă parola nouă"
                                className="mt-1 w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                            />
                        </div>
                    </div>
                </div>

                <button
                    type="submit"
                    disabled={submitting}
                    className="w-full rounded-lg bg-blue-600 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-50"
                >
                    {submitting ? 'Se salvează...' : 'Salvează modificările'}
                </button>
            </form>
        </div>
    );
}
