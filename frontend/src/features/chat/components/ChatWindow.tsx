import {
    useCallback,
    useEffect,
    useLayoutEffect,
    useMemo,
    useRef,
    useState,
    type KeyboardEvent,
} from 'react';
import { Link } from 'react-router-dom';
import { ErrorBanner } from '../../../shared/components/ErrorBanner';
import { LoadingSpinner } from '../../../shared/components/LoadingSpinner';
import { chatApi } from '../api/chatApi';
import { useVisiblePolling } from '../hooks';
import { dayKey, formatDayLabel } from '../lib/formatTime';
import type { ConversationDto, LocalMessage, MessageDto } from '../types/chat.types';
import { DaySeparator } from './DaySeparator';
import { MessageBubble } from './MessageBubble';

const POLL_INTERVAL_MS = 4_000;
const MAX_LENGTH = 1000;
const NEAR_BOTTOM_PX = 120;

interface ChatWindowProps {
    conversation: ConversationDto;
    currentUserId: string;
    onMessageSent?: (message: MessageDto) => void;
    onBack?: () => void;
}

export function ChatWindow({ conversation, currentUserId, onMessageSent, onBack }: ChatWindowProps) {
    const [serverMessages, setServerMessages] = useState<MessageDto[]>([]);
    const [pending, setPending] = useState<LocalMessage[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<unknown>(null);
    const [draft, setDraft] = useState('');

    const scrollRef = useRef<HTMLDivElement>(null);
    const bottomRef = useRef<HTMLDivElement>(null);
    const textareaRef = useRef<HTMLTextAreaElement>(null);
    const stickToBottom = useRef(true);
    const tempCounter = useRef(0);

    const conversationId = conversation.id;

    const fetchMessages = useCallback(
        async (silent: boolean) => {
            try {
                const items = await chatApi.getMessages(conversationId);
                setServerMessages((prev) =>
                    prev.length === items.length &&
                    prev[prev.length - 1]?.id === items[items.length - 1]?.id
                        ? prev
                        : items
                );
                setError(null);
            } catch (err) {
                // La polling nu stricăm UI-ul pentru o eroare trecătoare.
                if (!silent) setError(err);
            } finally {
                if (!silent) setLoading(false);
            }
        },
        [conversationId]
    );

    // Resetare și încărcare inițială la schimbarea conversației.
    useEffect(() => {
        setServerMessages([]);
        setPending([]);
        setLoading(true);
        setError(null);
        setDraft('');
        stickToBottom.current = true;
        void fetchMessages(false);
    }, [fetchMessages]);

    useVisiblePolling(() => void fetchMessages(true), POLL_INTERVAL_MS);

    // Mesajele „în curs" sau eșuate stau după cele de pe server.
    const messages: LocalMessage[] = useMemo(() => [...serverMessages, ...pending], [
        serverMessages,
        pending,
    ]);

    // Auto-scroll doar dacă utilizatorul era deja jos (nu îl smucim când citește istoricul).
    useLayoutEffect(() => {
        if (stickToBottom.current) {
            bottomRef.current?.scrollIntoView({ block: 'end' });
        }
    }, [messages.length]);

    const handleScroll = () => {
        const el = scrollRef.current;
        if (!el) return;
        stickToBottom.current = el.scrollHeight - el.scrollTop - el.clientHeight < NEAR_BOTTOM_PX;
    };

    // Textarea care crește cu conținutul (max ~8rem).
    useLayoutEffect(() => {
        const el = textareaRef.current;
        if (!el) return;
        el.style.height = 'auto';
        el.style.height = `${Math.min(el.scrollHeight, 128)}px`;
    }, [draft]);

    const send = useCallback(
        async (content: string, tempId: string) => {
            try {
                const sent = await chatApi.sendMessage(conversationId, content);
                setServerMessages((prev) => (prev.some((m) => m.id === sent.id) ? prev : [...prev, sent]));
                setPending((prev) => prev.filter((m) => m.id !== tempId));
                onMessageSent?.(sent);
            } catch {
                setPending((prev) =>
                    prev.map((m) => (m.id === tempId ? { ...m, status: 'failed' } : m))
                );
            }
        },
        [conversationId, onMessageSent]
    );

    const trimmed = draft.trim();
    const canSend = trimmed.length > 0 && trimmed.length <= MAX_LENGTH;

    const handleSend = () => {
        if (!canSend) return;
        const tempId = `tmp-${++tempCounter.current}`;
        const optimistic: LocalMessage = {
            id: tempId,
            conversationId,
            senderId: currentUserId,
            content: trimmed,
            sentAt: new Date().toISOString(),
            status: 'sending',
        };
        stickToBottom.current = true;
        setPending((prev) => [...prev, optimistic]);
        setDraft('');
        void send(trimmed, tempId);
        textareaRef.current?.focus();
    };

    const handleRetry = (message: LocalMessage) => {
        setPending((prev) =>
            prev.map((m) => (m.id === message.id ? { ...m, status: 'sending' } : m))
        );
        void send(message.content, message.id);
    };

    const handleKeyDown = (e: KeyboardEvent<HTMLTextAreaElement>) => {
        // `isComposing`: nu trimitem în mijlocul unei compuneri IME.
        if (e.key === 'Enter' && !e.shiftKey && !e.nativeEvent.isComposing) {
            e.preventDefault();
            handleSend();
        }
    };

    const remaining = MAX_LENGTH - draft.length;

    return (
        <div className="flex h-full min-h-0 flex-col">
            <header className="flex items-center gap-3 border-b border-zinc-200/60 px-4 py-3">
                {onBack && (
                    <button
                        type="button"
                        onClick={onBack}
                        aria-label="Înapoi la conversații"
                        className="rounded-full px-2 py-1 text-lg text-zinc-600 transition hover:bg-white/70 md:hidden"
                    >
                        ←
                    </button>
                )}
                <div className="min-w-0 flex-1">
                    <p className="truncate text-sm font-semibold text-zinc-950">
                        {conversation.otherMemberName}
                    </p>
                    <Link
                        to={`/listings/${conversation.listingId}`}
                        className="block truncate text-xs font-medium text-zinc-500 underline-offset-2 hover:text-zinc-900 hover:underline"
                    >
                        {conversation.listingTitle}
                    </Link>
                </div>
            </header>

            <div
                ref={scrollRef}
                onScroll={handleScroll}
                className="min-h-0 flex-1 space-y-2 overflow-y-auto px-4 py-4"
                role="log"
                aria-live="polite"
            >
                {loading ? (
                    <LoadingSpinner label="Se încarcă mesajele..." />
                ) : error ? (
                    <ErrorBanner error={error} />
                ) : messages.length === 0 ? (
                    <p className="py-10 text-center text-sm text-zinc-500">
                        Niciun mesaj încă. Salută-l pe {conversation.otherMemberName} 👋
                    </p>
                ) : (
                    messages.map((m, i) => {
                        const showDay = i === 0 || dayKey(m.sentAt) !== dayKey(messages[i - 1]!.sentAt);
                        return (
                            <div key={m.id} className="space-y-2">
                                {showDay && <DaySeparator label={formatDayLabel(m.sentAt)} />}
                                <MessageBubble
                                    message={m}
                                    isMine={m.senderId === currentUserId}
                                    onRetry={handleRetry}
                                />
                            </div>
                        );
                    })
                )}
                <div ref={bottomRef} />
            </div>

            <footer className="border-t border-zinc-200/60 p-3">
                <div className="flex items-end gap-2">
                    <div className="flex-1">
                        <textarea
                            ref={textareaRef}
                            value={draft}
                            onChange={(e) => setDraft(e.target.value)}
                            onKeyDown={handleKeyDown}
                            rows={1}
                            maxLength={MAX_LENGTH}
                            placeholder="Scrie un mesaj... (Enter pentru trimitere)"
                            aria-label="Mesaj"
                            className="glass-input block max-h-32 min-h-[2.75rem] w-full resize-none rounded-2xl px-4 py-2.5 text-sm text-zinc-900 placeholder:text-zinc-400"
                        />
                        {remaining <= 100 && (
                            <p
                                className={`mt-1 text-right text-[11px] ${
                                    remaining <= 20 ? 'text-rose-600' : 'text-zinc-500'
                                }`}
                            >
                                {remaining} caractere rămase
                            </p>
                        )}
                    </div>
                    <button
                        type="button"
                        onClick={handleSend}
                        disabled={!canSend}
                        className="rounded-full bg-zinc-900 px-5 py-2.5 text-sm font-semibold text-white shadow-md transition hover:bg-zinc-800 disabled:cursor-not-allowed disabled:opacity-45"
                    >
                        Trimite
                    </button>
                </div>
            </footer>
        </div>
    );
}
