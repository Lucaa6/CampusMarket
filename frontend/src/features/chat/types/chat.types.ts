// Tipuri pentru modulul de Chat (vânzător ↔ cumpărător).
// Reflectă 1:1 DTO-urile din backend (Features/Chat/*).

// Răspuns la POST /chat/conversations (StartConversationResponse)
export interface Conversation {
    id: string;
    listingId: string;
    buyerId: string;
    sellerId: string;
    createdAt: string; // ISO 8601
}

// Un element din GET /chat/conversations (ConversationItem)
export interface ConversationListItem {
    id: string;
    listingId: string;
    listingTitle: string;
    otherMemberId: string;
    otherMemberName: string;
    currentUserIsBuyer: boolean;
    createdAt: string; // ISO 8601
}

// GET /chat/conversations (GetMyConversationsResponse)
export interface MyConversationsResponse {
    count: number;
    conversations: ConversationListItem[];
}

// Un mesaj din GET /chat/conversations/{id}/messages (MessageItem)
export interface ChatMessage {
    id: string;
    senderId: string;
    body: string;
    sentAt: string; // ISO 8601
}

// GET /chat/conversations/{id}/messages (GetMessagesResponse)
export interface MessagesResponse {
    conversationId: string;
    count: number;
    messages: ChatMessage[];
}

// Răspuns la POST /chat/conversations/{id}/messages (SendMessageResponse)
export interface SentMessage {
    id: string;
    conversationId: string;
    senderId: string;
    body: string;
    sentAt: string; // ISO 8601
}
