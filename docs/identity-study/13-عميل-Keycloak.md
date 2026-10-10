# الفصل 13 — عميل Keycloak (HttpClient)

## 1) الهدف

`KeycloakIdentityProviderService` — Admin + Token endpoints.

## 2) Methods

| Method | HTTP | Grant / API |
|--------|------|-------------|
| RegisterUserAsync | POST admin/users | Bearer admin |
| DeleteUserAsync | DELETE user | compensation |
| LoginAsync | POST token | password |
| RefreshTokenAsync | refresh_token | |
| LogoutAsync | logout | refresh body |
| GetAdminTokenAsync | client_credentials | **كل مرة** — no cache |

## 3) أخطاء

409 → User exists  
401 login → Invalid email or password

## 4) إسقاط

زي **HttpClient** لـ IdentityServer Admin API — مش UserManager.

## 5) تحسينات (roadmap)

- Cache admin token  
- Refit / SDK — [18-خطة-التطوير.md](./18-خطة-التطوير.md)

## 6) ملاحظاتي

_(فاضي)_
