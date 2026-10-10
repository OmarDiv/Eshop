# الفصل 03 — مفاهيم Keycloak

## 1) الهدف

تفهم **Realm**, **Client**, **Mapper**, **Role** — وتربطهم بـ `realm-export.json`.

## 2) المتطلبات

[02-أساسيات-الهوية.md](./02-أساسيات-الهوية.md)

## 3) من الصفر

### Realm

عزل: users + clients + roles. عندك: **`eshop`**.  
**Master realm** — لإدارة Keycloak نفسه — **مش** لمتجرك.

### Client

| clientId | النوع | الاستخدام |
|----------|-------|-----------|
| `eshop-web` | Public | مستخدمين — Postman/SPA |
| `eshop-identity-admin` | Confidential + Service Account | API ينشئ users |

### Mapper

- **realm-roles-mapper** → claim **`roles`**  
- **audience-mapper** → **`eshop-api`** في access token

### Roles

- **Admin** — يوزر seed `admin-user`  
- **Customer** — المفروض للعملاء — **مش auto-assign في Register**

### start-dev vs start

- **start-dev** — اللي في Docker — HTTP، للتطوير  
- **start** — Prod + TLS + hostname

Docs: https://www.keycloak.org/docs/latest/server_admin/

## 4) في الريبو

Import: `docker-compose.override.yml` — volume + `--import-realm`.

## 5) إعدادات مهمة في export

| إعداد | قيمة | معناها |
|-------|------|--------|
| `registrationAllowed` | false | التسجيل عبر API مش KC UI |
| `directAccessGrantsEnabled` (web) | true | password grant للdev |
| `accessTokenLifespan` | 300 | 5 دقائق |
| `revokeRefreshToken` | true | rotation |

## 6) ليه clientين؟

**فصل** credentials المستخدم عن **سر** الـ Admin API — least privilege.

## 7) مخاطر

`webOrigins: +` — أي origin في dev — **خطير في Prod**.

## 8) جرّب

Admin Console: http://localhost:9090 — realm eshop → Clients.

## 9) ملاحظاتي

_(فاضي)_

## 10) اللي جاي

[04-docker-compose.md](./04-docker-compose.md)
