export interface ConversationDto {
    id: string;
    listingId: string;
    listingTitle: string;
    /** Celălalt participant la conversație (față de utilizatorul curent). */
    otherMemberId: string;
    otherMemberName: string;
    lastMessage?: string | null;
    lastMessageAt?: string | null;
    unreadCount?: number;
}

export interface MessageDto {
    id: string;
    conversationId: string;
    senderId: string;
    content: string;
    sentAt: string;
}

export interface ConversationsResponse {
    items: ConversationDto[];
}

export interface MessagesResponse {
    items: MessageDto[];
}

export interface StartConversationResponse {
    conversationId: string;
}

export interface SendMessageRequest {
    content: string;
}

/** Mesaj așa cum îl ține UI-ul: poate fi încă în curs de trimitere sau eșuat. */
export interface LocalMessage extends MessageDto {
    status?: 'sending' | 'failed';
}
