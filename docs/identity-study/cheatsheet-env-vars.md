# مرجع سريع — متغيرات البيئة

| المتغير | فين | الغرض |
|---------|-----|--------|
| `KEYCLOAK_ADMIN_CLIENT_SECRET` | `.env` | سر client Admin + import |
| `KC_BOOTSTRAP_ADMIN_PASSWORD` | compose | أول دخول console |
| `ESHOP_DEV_ADMIN_PASSWORD` | compose | admin-user في realm |
| `POSTGRES_PASSWORD` | compose | dev — غيّر في prod |

`.env` **مش** في git — `.gitignore`

**API:** `IdentityProvider:AdminClientSecret` — User Secrets أفضل من appsettings.
