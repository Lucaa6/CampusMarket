import { formatMessageTime } from '../lib/formatTime';
import type { LocalMessage } from '../types/chat.types';

interface MessageBubbleProps {
    message: LocalMessage;
    isMine: boolean;
    onRetry?: (message: LocalMessage) => void;
}

export function MessageBubble({ message, isMine, onRetry }: MessageBubbleProps) {
    const failed = message.status === 'failed';
    const sending = message.status === 'sending';

    return (
        <div className={`flex flex-col ${isMine ? 'items-end' : 'items-start'}`}>
            <div
                className={`max-w-[80%] rounded-2xl px-4 py-2.5 text-sm shadow-sm ${
                    isMine
                        ? `rounded-br-md text-white ${failed ? 'bg-rose-600' : 'bg-zinc-900'} ${
                              sending ? 'opacity-70' : ''
                          }`
                        : 'rounded-bl-md border border-white/90 bg-white/85 text-zinc-900'
                }`}
            >
                <p className="whitespace-pre-wrap break-words">{message.content}</p>
                <p
                    className={`mt-1 text-right text-[11px] ${
                        isMine ? 'text-zinc-300' : 'text-zinc-500'
                    }`}
                >
                    {sending ? 'Se trimite...' : failed ? 'Netrimis' : formatMessageTime(message.sentAt)}
                </p>
            </div>

            {failed && onRetry && (
                <button
                    type="button"
                    onClick={() => onRetry(message)}
                    className="mt-1 text-xs font-semibold text-rose-700 underline-offset-2 hover:underline"
                >
                    Reîncearcă
                </button>
            )}
        </div>
    );
}
