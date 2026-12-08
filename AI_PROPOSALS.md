# Research AI — propuneri de extindere (Vlad, săptămâna 11)

Context: avem deja `SuggestPrice` (ML.NET, `FastTree`, `PredictionEnginePool`, baseline pe categorie).
Propunerile de mai jos refolosesc aceeași infrastructură (trainer separat → `*.zip` → endpoint CQRS)
și datele care există deja în aplicație (anunțuri, rezervări, mesaje).

Prioritate recomandată: **1 → 2 → 3**.

---

## 1. Auto-categorizare și completare a formularului din titlu

**Ce face:** în `CreateListingPage`, după ce vânzătorul scrie titlul („Culegere analiză matematică Rudin"),
UI-ul propune automat `Category` (și opțional `Condition`), pe care vânzătorul le poate accepta sau schimba.

**Cum:** clasificare text multiclass în ML.NET (`FeaturizeText` + `SdcaMaximumEntropy`) pe perechi
`(Title → Category)`. Date: titlurile anunțurilor existente (+ set sintetic marcat `synthetic` la început).
Endpoint nou: `POST /api/v1/listings/category-suggestion` (același tipar ca `price-suggestion`).

| Aspect | Evaluare |
| :--- | :--- |
| Efort | Mic (~2–3 zile): trainer nou în `CampusMarket.Trainer`, un handler, un buton/auto-completare în UI |
| Valoare | Medie–mare: mai puțină frecare la creare, categorii mai curate → filtrele și modelul de preț devin mai bune |
| Metrici | Accuracy / macro-F1 pe 20% test, comparat cu baseline „cea mai frecventă categorie" |
| Riscuri | Cold start (puține titluri reale) → fallback la „alege manual"; decizia rămâne la vânzător |

---

## 2. Probabilitate de vânzare / „prețul tău e prea mare"

**Ce face:** pe baza prețului cerut vs. prețul sugerat de model, a categoriei, stării și vechimii, estimează
probabilitatea ca anunțul să fie rezervat în primele 7 zile. Dacă e mică, UI-ul arată un nudge
(„Anunțuri similare se rezervă mai des la ~X RON").

**Cum:** clasificare binară (`FastTree`/`LightGbm`) cu label `ReservedWithin7Days`. Feature-ul-cheie este
`PriceRatio = askingPrice / suggestedPrice`. Date: `Listings` + `Reservations` (timp între publicare și prima
rezervare). Inițial set sintetic, apoi date reale din DB.

| Aspect | Evaluare |
| :--- | :--- |
| Efort | Mediu (~4–5 zile): extragere date din DB, trainer, endpoint, componentă UI |
| Valoare | Mare: completează natural modulul de preț existent, aceeași poveste pentru prezentare |
| Metrici | AUC, precision/recall, comparat cu baseline „rata medie de rezervare per categorie" |
| Riscuri | Puține date reale la început; feedback loop (nudge-ul influențează prețurile) → de documentat |

---

## 3. Protecție anti-scam / spam în chat

**Ce face:** marchează mesajele suspecte (cereri de plată în afara campusului, linkuri externe, cereri de
date personale/IBAN, „trimite avans") cu un avertisment discret în `MessageBubble`, fără a bloca mesajul.

**Cum:** clasificare text binară în ML.NET (`FeaturizeText` + `SdcaLogisticRegression`) sau, ca primă etapă,
reguli + scor simplu. Rulează la `POST /conversations/{id}/messages` (backend, Andrei) și întoarce un
câmp `riskLevel` în `MessageDto`; UI-ul doar îl afișează.

| Aspect | Evaluare |
| :--- | :--- |
| Efort | Mediu (~4 zile), dependent de backend-ul de chat |
| Valoare | Mare pentru încredere și siguranță într-un marketplace între studenți |
| Metrici | Precision/recall pe set etichetat; prioritate pe precision (evităm false alarme) |
| Riscuri | Lipsa datelor etichetate → set sintetic + reguli; false pozitive; aspecte de confidențialitate (procesare locală, fără servicii externe) |

---

## Idei amânate (mai puțin fezabile acum)

* **Generare descriere / răspunsuri sugerate cu un LLM extern:** utilă, dar adaugă dependență de API extern,
  cost, cheie secretă și probleme de confidențialitate; de reluat după cele trei de mai sus.
* **Recomandări „anunțuri similare":** are nevoie de mai multe date de interacțiune (favorite, rezervări)
  decât avem acum.
