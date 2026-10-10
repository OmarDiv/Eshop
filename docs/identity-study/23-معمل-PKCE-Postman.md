# معمل: Authorization Code + PKCE (بدون `/identity/login`)

## 1) ليه المعml ده؟

`/identity/login` = **password grant** — الباسwoord يعدّي على API.  
**Prod + SPA:** المتصفح يكلم Keycloak **مباشرة** — API **مش** يشوف الباسwoord.

## 2) الفرق في جملة

| password grant (عندك) | Code + PKCE |
|----------------------|-------------|
| POST API → KC token | Browser → KC login → code → token |
| `eshop-web` + username/password | `eshop-web` + code_verifier |
| سهل Postman | الأسلوب الصح للفرونت |

## 3) خطوات مconcept (Postman OAuth 2.0)

1. Auth URL:  
   `http://localhost:9090/realms/eshop/protocol/openid-connect/auth`
2. Query:  
   `client_id=eshop-web`  
   `response_type=code`  
   `redirect_uri=https://oauth.pstmn.io/v1/callback` (موجود في realm)  
   `scope=openid profile email`  
   `code_challenge=<S256 hash>`  
   `code_challenge_method=S256`
3. Login في Keycloak (admin-user أو user جديد).
4. Postman ياخد **code** من redirect.
5. Token URL:  
   `POST .../protocol/openid-connect/token`  
   `grant_type=authorization_code`  
   `code=...`  
   `client_id=eshop-web`  
   `redirect_uri=...`  
   `code_verifier=...`

## 4) SSO + Google (لاحقاً)

نفس flow — بس login page Keycloak → redirect Google — أو  
`kc_idp_hint=google` على auth URL.

## 5) API بتاعك

**نفس** `Authorization: Bearer` — مفيش تغيير في validation.

## 6) ملاحظاتي

_(فاضي)_
