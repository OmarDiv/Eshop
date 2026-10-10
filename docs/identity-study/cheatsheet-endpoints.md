# مرجع سريع — Endpoints

| Method | Path | Auth | ملاحظة |
|--------|------|------|--------|
| POST | `/identity/register` | لا | Keycloak + DB |
| POST | `/identity/login` | لا | password grant — dev |
| POST | `/identity/refresh` | لا | body: refreshToken |
| POST | `/identity/logout` | لا | body: refreshToken |
| GET | `/identity/me` | Bearer | sub → SubjectId |
| GET | `/products` | Bearer | **أي** توken valid حالياً |

**Keycloak (dev):**

- Discovery: `GET http://localhost:9090/realms/eshop/.well-known/openid-configuration`
- Token: `POST .../protocol/openid-connect/token`

**API base:** `http://localhost:5137`
