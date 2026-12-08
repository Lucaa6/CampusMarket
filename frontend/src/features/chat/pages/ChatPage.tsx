import { useCallback, useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { useAuth } from '../../auth/context/AuthContext';
import { chatApi } from '../api/chatApi';
import { ChatWindow } from '../components/ChatWindow';
import { ConversationList } from '../components/ConversationList';
import { useVisiblePolling } from '../hooks';
import type { ConversationDto, MessageDto } from '../types/chat.types';

const LIST_POLL_INTERVAL_MS = 10_000;

export function ChatPage() {
    const { conversationId } = useParams<{ conversationId?: string }>();
    const { user, isAuthenticated } = useAuth();
    const navigate = useNavigate();

    const [conversations, setConversations] = useState<ConversationDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<unknown>(null);

    const load = useCallback(async (silent: boolean) => {
        try {
            const items = await chatApi.getConversations();
            setConversations(items);
            setError(null);
        } catch (err) {
            if (!silent) setError(err);
        } finally {
            if (!silent) setLoading(false);
        }
    }, []);

    useEffect(() => {
        if (isAuthenticated) void load(false);
    }, [isAuthenticated, load]);

    useVisiblePolling(() => void load(true), LIST_POLL_INTERVAL_MS, isAuthenticated);

    const handleMessageSent = (message: MessageDto) => {
        setConversations((prev) => {
            const updated = prev.map((c) =>
                c.id === message.conversationId
                    ? { ...c, lastMessage: message.content, lastMessageAt: message.sentAt }
                    : c
            );
            // Conversația cu cel mai recent mesaj urcă prima.
            return updated.sort((a, b) =>
                (b.lastMessageAt ?? '').localeCompare(a.lastMessageAt ?? '')
            );
        });
    };

    if (!isAuthenticated || !user) {
        return (
            <div className="glass-card mx-auto mt-6 max-w-md rounded-3xl p-8 text-center">
                <p className="text-sm text-zinc-700">
                    <Link to="/login" className="font-semibold text-zinc-950 underline">
                        Autentifică-te
                    </Link>{' '}
                    ca să îți vezi conversațiile.
                </p>
            </div>
        );
    }

    const selected = conversations.find((c) => c.id === conversationId);

    return (
        <div className="pt-2">
            <h1 className="text-2xl tracking-tight text-zinc-950 sm:text-3xl">Mesaje</h1>
            <p className="mt-1 text-sm text-zinc-600">
                Discută direct cu vânzătorii și cumpărătorii din campus.
            </p>

            <div className="mt-5">
                <ErrorBanner error={error} />
            </div>

            {loading ? (
                <LoadingSpinner label="Se încarcă conversațiile..." />
            ) : (
                <div className="glass-card mt-5 grid h-[70vh] min-h-[28rem] grid-cols-1 overflow-hidden rounded-3xl md:grid-cols-[20rem_1fr]">
                    <aside
                        className={`min-h-0 overflow-y-auto border-zinc-200/60 md:border-r ${
                            selected ? 'hidden md:block' : 'block'
                        }`}
                    >
                        <ConversationList
                            conversations={conversations}
                            selectedId={conversationId}
                            onSelect={(id) => navigate(`/chat/${id}`)}
                        />
                    </aside>

                    <section className={`min-h-0 ${selected ? 'block' : 'hidden md:block'}`}>
                        {selected ? (
                            <ChatWindow
                                conversation={selected}
                                currentUserId={user.id}
                                onMessageSent={handleMessageSent}
                                onBack={() => navigate('/chat')}
                            />
                        ) : (
                            <div className="flex h-full flex-col items-center justify-center gap-2 p-8 text-center text-zinc-500">
                                <span className="text-4xl" aria-hidden="true">
                                    💬
                                </span>
                                <p className="text-sm font-medium text-zinc-700">
                                    {conversationId
                                        ? 'Conversația nu a fost găsită.'
                                        : 'Alege o conversație din listă.'}
                                </p>
                            </div>
                        )}
                    </section>
                </div>
            )}
        </div>
    );
}
