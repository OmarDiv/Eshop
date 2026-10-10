# الفصل 14 — دخول اجتماعي (Google / Facebook / GitHub) و SSO

> **توثيق فقط** — مش مطبّق في الكود. مسارات Admin **[VERIFY]** على Keycloak 26.8.

## 1) الهدف

من **الصفر**: SSO، Broker، تأثير على EShop — **زي** `AddGoogle` بس **في Keycloak**.

## 2) SSO معناها

تسجيل دخول **مرة** → دخول كل التطبيقات اللي على نفس Keycloak **من غير** باسwoord تاني.

## 3) ليه Broker مش AddGoogle على API؟

| Broker (Keycloak) | Google على API |
|-------------------|----------------|
| توken واحد issuer Keycloak | issuers متعددة |
| Roles/MFA مركزي | موزّع |
| JIT في API | نفس JIT |

## 4) Google — خطوات

### Google Cloud Console

1. OAuth consent screen  
2. Client type **Web**  
3. Redirect URI:

`http://localhost:9090/realms/eshop/broker/google/endpoint`

### Keycloak [VERIFY UI]

Realm **eshop** → **Identity providers** → **Google**  
- Client ID / Secret في env — **متcommitش**

## 5) GitHub

Developer Settings → OAuth App  
Callback:

`http://localhost:9090/realms/eshop/broker/github/endpoint`

Scopes: `read:user`, `user:email` — الإيميل ممكن يكون private.

## 6) Facebook

Meta App → Facebook Login  
Redirect:

`http://localhost:9090/realms/eshop/broker/facebook/endpoint`

Permissions: `email`, `public_profile` — **الإيمail مش guaranteed**.

## 7) Microsoft (OIDC generic)

Identity Provider → OpenID Connect v1.0 — Entra endpoints — [VERIFY] docs.

## 8) First Broker Login

- Link account  
- Trust Email — **خطر** لو email مش verified  
- Mapper: hardcoded role **Customer**

## 9) kc_idp_hint

Login URL + `kc_idp_hint=google` — يskip صفحة Keycloak login.

## 10) تأثير على **كودك**

### مش هيمشي على /identity/register

### JIT (موصى به)

أول request فيه Bearer:

1. `sub`, `email`, `given_name`, `family_name`  
2. `INSERT` Users ON conflict SubjectId do nothing  
3. Unique index موجود — `UserConfiguration`

### Password login

**مش** لsocial-only — استخدم PKCE + Keycloak.

### Logout / unlink

Logout زي العادي؛ unlink من Keycloak Account Console [VERIFY].

## 11) Sequence

```mermaid
sequenceDiagram
  participant B as متصفح
  participant App as SPA
  participant KC as Keycloak
  participant IdP as Google
  participant API as Eshop.API
  App->>KC: Auth + PKCE + kc_idp_hint
  KC->>IdP: OAuth
  IdP-->>KC: profile
  KC-->>App: code → tokens
  App->>API: Bearer + JIT
  API-->>App: 200
```

## 12) Postman [VERIFY]

Authorization Code مع PKCE على Keycloak — مش `/identity/login`.

## 13) ملاحظاتي

_(فاضي)_

## 14) مراجع

https://www.keycloak.org/docs/latest/server_admin/#_identity_broker
