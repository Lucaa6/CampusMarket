import { formatShortTime } from '../lib/formatTime';
import type { ConversationDto } from '../types/chat.types';

interface ConversationListProps {
    conversations: ConversationDto[];
    selectedId?: string;
    onSelect: (conversationId: string) => void;
}

function initials(name: string) {
    const parts = name.trim().split(/\s+/).filter(Boolean);
    if (parts.length === 0) return '?';
    return parts
        .slice(0, 2)
        .map((p) => p[0]!.toUpperCase())
        .join('');
}

export function ConversationList({ conversations, selectedId, onSelect }: ConversationListProps) {
    if (conversations.length === 0) {
        return (
            <div className="p-6 text-center text-sm text-zinc-500">
                <p className="text-3xl" aria-hidden="true">
                    💬
                </p>
                <p className="mt-2 font-medium text-zinc-700">Nicio conversație încă</p>
                <p className="mt-1">
                    Apasă „Trimite mesaj” pe pagina unui anunț ca să începi o discuție cu vânzătorul.
                </p>
            </div>
        );
    }

    return (
        <ul className="divide-y divide-zinc-200/60">
            {conversations.map((c) => {
                const selected = c.id === selectedId;
                const unread = c.unreadCount ?? 0;
                return (
                    <li key={c.id}>
                        <button
                            type="button"
                            onClick={() => onSelect(c.id)}
                            aria-current={selected ? 'true' : undefined}
                            className={`flex w-full items-center gap-3 px-4 py-3 text-left transition ${
                                selected ? 'bg-zinc-900/[0.07]' : 'hover:bg-white/60'
                            }`}
                        >
                            <span className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-gradient-to-br from-orange-200 to-violet-200 text-sm font-semibold text-zinc-800">
                                {initials(c.otherMemberName)}
                            </span>

                            <span className="min-w-0 flex-1">
                                <span className="flex items-baseline justify-between gap-2">
                                    <span className="truncate text-sm font-semibold text-zinc-950">
                                        {c.otherMemberName}
                                    </span>
                                    <span className="shrink-0 text-xs text-zinc-500">
                                        {formatShortTime(c.lastMessageAt)}
                                    </span>
                                </span>
                                <span className="block truncate text-xs font-medium text-zinc-500">
                                    {c.listingTitle}
                                </span>
                                <span className="flex items-center justify-between gap-2">
                                    <span
                                        className={`block truncate text-sm ${
                                            unread > 0
                                                ? 'font-semibold text-zinc-900'
                                                : 'text-zinc-600'
                                        }`}
                                    >
                                        {c.lastMessage || 'Niciun mesaj încă'}
                                    </span>
                                    {unread > 0 && (
                                        <span className="shrink-0 rounded-full bg-zinc-900 px-2 py-0.5 text-[11px] font-semibold text-white">
                                            {unread > 99 ? '99+' : unread}
                                        </span>
                                    )}
                                </span>
                            </span>
                        </button>
                    </li>
                );
            })}
        </ul>
    );
}
