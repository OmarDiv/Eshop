# الفصل 04 — Docker Compose

## 1) الهدف

تفهم **كل سطر** relevant للـ Identity في `docker-compose.yml` و `override`.

## 2) الصورة

- **eshopdb** — Postgres، DB اسمها `EshopDb`  
- **identity** — Keycloak 26.8 على **9090** (host)  
- **API** — على الجهاز `:5137` — **مش** container في compose

## 3) identity service (override)

| متغير | معناه |
|-------|--------|
| `KC_DB_URL` | jdbc → **نفس** EshopDb |
| `KC_DB_SCHEMA` | `keycloak` |
| `KC_DB_USERNAME/PASSWORD` | postgres — **superuser** |
| `KEYCLOAK_ADMIN_CLIENT_SECRET` | من `.env` — لازم |
| `command` | `start-dev --import-realm` |
| volume | `realm-export.json` |

## 4) مخاطr

- DB واحدة لـ KC + التطبيق — في Prod فصلهم.  
- باسورد postgres في ملف tracked — env / secrets.

## 5) جرّب

```powershell
docker compose -f docker-compose.yml -f docker-compose.override.yml up -d eshopdb identity
```

## 6) ليه API localhost:9090 مش identity:8080؟

API شغال **برة** Docker — لازم localhost.

## 7) ملاحظاتي

_(فاضي)_
