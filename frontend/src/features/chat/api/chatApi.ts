import { httpRequest } from '../../../shared/api/httpClient';
import type {
    ConversationDto,
    ConversationsResponse,
    MessageDto,
    MessagesResponse,
    SendMessageRequest,
    StartConversationResponse,
} from '../types/chat.types';

/**
 * Strat API pentru chat. Contractul JSON urmărește ce publică backend-ul (Andrei):
 *
 *   GET  /conversations                       -> { items: ConversationDto[] }
 *   GET  /conversations/{id}/messages         -> { items: MessageDto[] }   (ordine cronologică)
 *   POST /conversations/{id}/messages         -> MessageDto                (body: { content })
 *   POST /listings/{listingId}/conversations  -> { conversationId }        (creează sau returnează existenta)
 *
 * Răspunsurile de tip listă sunt acceptate și ca array simplu, ca UI-ul să nu depindă de
 * forma exactă a înfășurării.
 */
function unwrap<T>(res: T[] | { items?: T[] } | undefined): T[] {
    if (!res) return [];
    return Array.isArray(res) ? res : (res.items ?? []);
}

export const chatApi = {
    getConversations: async (): Promise<ConversationDto[]> =>
        unwrap(await httpRequest<ConversationsResponse | ConversationDto[]>('/conversations')),

    getMessages: async (conversationId: string): Promise<MessageDto[]> =>
        unwrap(
            await httpRequest<MessagesResponse | MessageDto[]>(
                `/conversations/${conversationId}/messages`
            )
        ),

    sendMessage: (conversationId: string, content: string) =>
        httpRequest<MessageDto>(`/conversations/${conversationId}/messages`, {
            method: 'POST',
            body: { content } satisfies SendMessageRequest,
        }),

    startConversation: (listingId: string) =>
        httpRequest<StartConversationResponse>(`/listings/${listingId}/conversations`, {
            method: 'POST',
        }),
};
