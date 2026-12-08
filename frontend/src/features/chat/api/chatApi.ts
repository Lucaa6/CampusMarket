import { httpRequest } from '../../../shared/api/httpClient';
import type {
    Conversation,
    MyConversationsResponse,
    MessagesResponse,
    SentMessage,
} from '../types/chat.types';

// Toate rutele sunt sub /api/v1/chat (prefixul /api/v1 e deja în VITE_API_BASE_URL).
// Toate cer autentificare: tokenul JWT e adăugat automat de httpClient.
export const chatApi = {
    // Pornește (sau întoarce existentă) o conversație pe un anunț.
    // Utilizatorul curent devine cumpărător; vânzătorul e owner-ul anunțului.
    // Vânzătorul nu poate porni conversație pe propriul anunț (400).
    startConversation: (listingId: string) =>
        httpRequest<Conversation>('/chat/conversations', {
            method: 'POST',
            body: { listingId },
        }),

    // Lista conversațiilor utilizatorului curent (ca buyer sau seller).
    getMyConversations: () =>
        httpRequest<MyConversationsResponse>('/chat/conversations'),

    // Mesajele unei conversații, ordonate cronologic (cel mai vechi primul).
    // pageSize: 1-100 (default 50). before: ISO timestamp pentru paginare spre mesaje mai vechi.
    getMessages: (conversationId: string, opts?: { pageSize?: number; before?: string }) => {
        const params = new URLSearchParams();
        if (opts?.pageSize) params.set('pageSize', String(opts.pageSize));
        if (opts?.before) params.set('before', opts.before);
        const query = params.toString();
        return httpRequest<MessagesResponse>(
            `/chat/conversations/${conversationId}/messages${query ? `?${query}` : ''}`
        );
    },

    // Trimite un mesaj. Doar participanții conversației pot (altfel 403).
    sendMessage: (conversationId: string, body: string) =>
        httpRequest<SentMessage>(`/chat/conversations/${conversationId}/messages`, {
            method: 'POST',
            body: { body },
        }),
};
