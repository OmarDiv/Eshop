# شرح JWT بالتفصيل (من الصفر)

## 1) JWT مش «سحر» — 3 أجزاء

التوken string بيبقى: `xxxxx.yyyyy.zzzzz`

| جزء | محتوى | مين يقراه |
|-----|--------|-----------|
| Header | algorithm (مثلاً RS256) | API + Keycloak |
| Payload | claims (JSON) | **API يقرا من غير ما يثق** — بعد ما يverify signature |
| Signature | توقيع Keycloak | API يverify بـ JWKS |

**مهم:** أي حد يقدر **يفك** الـ payload (base64) — **مش** secret. السر في **التوقيع**: من غير private key Keycloak م nadie يforge توken صالح.

## 2) Claims اللي تهمك في EShop

| Claim | معناها بالمصري | في مشروعك |
|-------|----------------|-----------|
| **iss** (issuer) | «مين اللي أصدر التوken؟» | لازم = `http://localhost:9090/realms/eshop` — `Program.cs` |
| **sub** (subject) | «رقم الملف» عند Keycloak — ثابت للمستخدم | = `Users.SubjectId` في DB |
| **exp** | امتى ينتهي | access = 300 ثانية في realm |
| **iat** | امتى اتعمل | |
| **aud** (audience) | «التوken ده intended لمين؟» | mapper يحط `eshop-api` — validation **مقفول** في appsettings |
| **roles** | (custom من mapper) | Admin / Customer — **مش** AspNetRoles |
| **email** | من scope email | ممكن في token |

## 3) API بيعمل إيه لما request ييجي؟

1. يشيل `Bearer` من الهيدر.
2. يجيب **JWKS** من Keycloak (مفاتيح public).
3. يverify **signature**.
4. يcheck **iss**, **exp** (وساعة skew).
5. (optional) **aud** — عندك **off**.
6. يبني `ClaimsPrincipal` — middleware `UseAuthentication`.
7. `UseAuthorization` يشوف `[Authorize]` / policies.

**إسقاط Identity:** زي ما cookie authentication كان بيحط User — هنا JWT middleware بيحط claims.

## 4) `sub` vs `ClaimTypes.NameIdentifier`

JWT standard: **`sub`**.

.NET القديم كان يmap `sub` → `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier`.

`GetProfileEndpoint` بيدور على **NameIdentifier** — في الغالب **نفس** `sub`.  
**لو `/identity/me` رجع 401:** جرب `FindFirst("sub")` في debugger.

## 5) OAuth vs OIDC — فرق عملي

**OAuth 2:** «التطبيق X ياخد صلاحية يقرأ resource Y» — focus على **access token**.

**OIDC:** «كمان عرفني **مين** المستخدم» — **ID token** + claims standard (`sub`, `email`).

Keycloak بيطلع **الاتنين** في flows OIDC. API بتاعك بيستخدم **access token** للـ `/identity/me`.

## 6) ليه access token مش ID token على API؟

- **Access token** = للـ Resource Server (API).
- **ID token** = للـ Client (فرونت) يعرف مين logged in.

Postman/dev أحياناً يخلطهم — API لازم **access**.

## 7) جرّب

بعد Login: فك التوken (محلي) — اكتب iss, sub, exp, roles, aud في [cheatsheet-token-claims.md](./cheatsheet-token-claims.md).

## 8) ملاحظاتي

_(فاضي)_
