# Chat API — structură pentru integrare frontend

Modul de chat vânzător ↔ cumpărător. Backend-ul (Andrei) expune rutele sub `/api/v1`.
Toate cer autentificare (Bearer JWT). Stratul frontend e în
`frontend/src/features/chat/api/chatApi.ts` + tipurile în `frontend/src/features/chat/types/chat.types.ts`.

Contractul de mai jos este cel pe care backend-ul îl respectă acum (aliniat cu UI-ul existent).

## Model de domeniu

- **Conversation**: o conversație pe un anunț, între un `buyer` (cel care o pornește) și `seller` (owner-ul anunțului). O singură conversație per pereche `(listingId, buyerId)`.
- **Message**: un mesaj într-o conversație, cu `senderId`, `content` și `sentAt`.
- **Autorizare**: doar cei doi participanți (buyer/seller) pot citi sau scrie. Altcineva primește **403**.

## Endpoint-uri

### 1. Pornește / obține o conversație
`POST /api/v1/listings/{listingId}/conversations` (fără body)

Utilizatorul curent (din token) devine cumpărător; vânzătorul e owner-ul anunțului.
Dacă există deja o conversație pe acel anunț pentru acest cumpărător, o întoarce pe aceeași (idempotent).

Răspuns `200`:
```json
{ "conversationId": "GUID" }
```
Erori: `404` anunț inexistent · `400` vânzătorul încearcă pe propriul anunț.

### 2. Lista conversațiilor mele
`GET /api/v1/conversations`

Răspuns `200`:
```json
{
  "items": [
    {
      "id": "GUID",
      "listingId": "GUID",
      "listingTitle": "Carte Algebra",
      "otherMemberId": "GUID",
      "otherMemberName": "Vanzator Chat",
      "lastMessage": "Da, disponibil.",
      "lastMessageAt": "2026-01-01T12:01:00+00:00",
      "unreadCount": 0
    }
  ]
}
```
`otherMemberName` e deja numele celeilalte persoane. `lastMessage`/`lastMessageAt` sunt
previzualizarea ultimului mesaj. `unreadCount` este momentan mereu `0` (backend-ul nu ține încă
starea de „citit"); câmpul există pentru compatibilitate cu badge-ul din Navbar.

### 3. Citește mesajele unei conversații
`GET /api/v1/conversations/{id}/messages`

Mesajele vin **cronologic crescător** (cel mai vechi primul), gata de randat de sus în jos.

Răspuns `200`:
```json
{
  "items": [
    { "id": "GUID", "conversationId": "GUID", "senderId": "GUID", "content": "Salut!", "sentAt": "2026-01-01T12:00:00+00:00" },
    { "id": "GUID", "conversationId": "GUID", "senderId": "GUID", "content": "Da, disponibil.", "sentAt": "2026-01-01T12:01:00+00:00" }
  ]
}
```
Erori: `404` conversație inexistentă · `403` nu ești participant.

Pentru bula „stânga vs dreapta": compară `message.senderId` cu id-ul utilizatorului curent.

### 4. Trimite un mesaj
`POST /api/v1/conversations/{id}/messages`

Request:
```json
{ "content": "textul mesajului" }
```
Răspuns `200`:
```json
{
  "id": "GUID",
  "conversationId": "GUID",
  "senderId": "GUID",
  "content": "textul mesajului",
  "sentAt": "2026-01-01T12:02:00+00:00"
}
```
Erori: `404` conversație inexistentă · `403` nu ești participant · `400` conținut gol.

## Timp real

Momentan **polling** (vezi `useVisiblePolling` în frontend): mesajele și lista de conversații
se reîmprospătează periodic cât tabul e vizibil. Upgrade opțional la SignalR fără a schimba contractul.
