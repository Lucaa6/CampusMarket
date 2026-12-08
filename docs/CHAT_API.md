# Chat API — structură pentru integrare frontend (pentru Vlad)

Modul de chat vânzător ↔ cumpărător. Backend-ul expune 4 endpoint-uri sub `/api/v1/chat`.
Toate cer autentificare (Bearer JWT). Stratul frontend e deja scris în
`frontend/src/features/chat/api/chatApi.ts` + tipurile în `frontend/src/features/chat/types/chat.types.ts`.

## Model de domeniu

- **Conversation**: o conversație pe un anunț, între un `buyer` (cel care pornește) și `seller` (owner-ul anunțului). O singură conversație per pereche `(listingId, buyerId)`.
- **Message**: un mesaj într-o conversație, cu `senderId` și `sentAt`.
- **Autorizare**: doar cei doi participanți (buyer/seller) pot citi sau scrie. Altcineva primește **403**.

## Endpoint-uri

### 1. Pornește / obține o conversație
`POST /api/v1/chat/conversations`

Request:
```json
{ "listingId": "GUID" }
```
Utilizatorul curent (din token) devine cumpărător; vânzătorul e owner-ul anunțului.
Dacă există deja o conversație pe acel anunț pentru acest cumpărător, o întoarce pe aceeași (idempotent).

Răspuns `200`:
```json
{
  "id": "GUID",
  "listingId": "GUID",
  "buyerId": "GUID",
  "sellerId": "GUID",
  "createdAt": "2026-01-01T12:00:00+00:00"
}
```
Erori: `404` anunț inexistent · `400` vânzătorul încearcă pe propriul anunț.

### 2. Lista conversațiilor mele
`GET /api/v1/chat/conversations`

Răspuns `200`:
```json
{
  "count": 1,
  "conversations": [
    {
      "id": "GUID",
      "listingId": "GUID",
      "listingTitle": "Carte Algebra",
      "otherMemberId": "GUID",
      "otherMemberName": "Vanzator Chat",
      "currentUserIsBuyer": true,
      "createdAt": "2026-01-01T12:00:00+00:00"
    }
  ]
}
```
`otherMemberName` e deja numele celeilalte persoane (nu al tău), gata de afișat în lista de conversații.
`currentUserIsBuyer` îți spune pe ce parte ești.

### 3. Citește mesajele unei conversații
`GET /api/v1/chat/conversations/{id}/messages?pageSize=50&before=<ISO>`

- `pageSize`: 1–100 (default 50).
- `before`: timestamp ISO; întoarce mesaje mai vechi decât el (pentru scroll-back / „load more").
- Mesajele vin **cronologic crescător** (cel mai vechi primul), gata de randat de sus în jos.

Răspuns `200`:
```json
{
  "conversationId": "GUID",
  "count": 2,
  "messages": [
    { "id": "GUID", "senderId": "GUID", "body": "Salut!", "sentAt": "2026-01-01T12:00:00+00:00" },
    { "id": "GUID", "senderId": "GUID", "body": "Da, disponibil.", "sentAt": "2026-01-01T12:01:00+00:00" }
  ]
}
```
Erori: `404` conversație inexistentă · `403` nu ești participant.

Pentru a decide bula „stânga vs dreapta": compară `message.senderId` cu id-ul utilizatorului curent (din `AuthContext`).

### 4. Trimite un mesaj
`POST /api/v1/chat/conversations/{id}/messages`

Request:
```json
{ "body": "textul mesajului" }
```
Răspuns `200`:
```json
{
  "id": "GUID",
  "conversationId": "GUID",
  "senderId": "GUID",
  "body": "textul mesajului",
  "sentAt": "2026-01-01T12:02:00+00:00"
}
```
Erori: `404` conversație inexistentă · `403` nu ești participant · `400` body gol.

## Timp real

Momentan **polling**: apelează `getMessages` la câteva secunde cât fereastra de chat e deschisă,
folosind `before`/noul `count` ca să adaugi doar mesajele noi. Upgrade opțional la SignalR
(push) fără a schimba contractul de mai sus.

## Butonul „Trimite mesaj" din pagina de detalii anunț

1. La click, apelează `chatApi.startConversation(listingId)`.
2. Navighează la fereastra de chat cu `conversation.id` întors.
3. Fereastra încarcă `chatApi.getMessages(id)` și face polling; `chatApi.sendMessage(id, body)` la trimitere.
