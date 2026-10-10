# الفصل 05 — ملف realm-export.json

## 1) الهدف

كل **إعداد** في الملف — ليه موجود — وإيه اللي يتغير في Prod.

## 2) سلوك الاستيراد

أول تشغيل: ينشئ realm **eshop**.  
لو Realm موجود: **مش بيحدّث** من الملف — لازم Admin أو config-cli.

## 3) جدول Realm

| المفتاح | القيمة | الشرح |
|---------|--------|--------|
| `sslRequired` | none | dev HTTP فقط |
| `passwordPolicy` | length 8 + complexity | أقوى من validator API (8 حروف بس) |
| `bruteForceProtected` | true | قفل بعد محاولات |

## 4) eshop-web

- Redirect: localhost:3000, Postman  
- PKCE: S256  
- **fullScopeAllowed: true** — وسّع في dev، ضيّق في Prod

## 5) eshop-identity-admin

- `secret`: `${KEYCLOAK_ADMIN_CLIENT_SECRET}`  
- Service account + roles: manage-users على realm-management

## 6) users seed

- admin-user → role Admin — باسwoord `${ESHOP_DEV_ADMIN_PASSWORD}`  
- **متعملش commit لأسرار حقيقية**

## 7) VERIFY_EMAIL

**معطّل** — الإيميل مش verified flow.

## 8) ملاحظاتي

_(فاضي)_
