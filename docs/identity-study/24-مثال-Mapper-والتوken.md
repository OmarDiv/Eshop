# مثال: Mapper بيغيّر التوken إزاي

## قبل mapper (فكرة)

Access token فيه `sub`, `iss`, `exp` — **ممكن** مفيش roles واضحة للـ API.

## بعد realm-roles-mapper على eshop-web

Payload يزيد:

```json
"roles": ["Customer"]
```

(multivalued — array)

## بعد audience-mapper

```json
"aud": "eshop-api"
```

(أو aud array)

## ليه مهم ليك؟

- **Policies على Roles** → محتاج `roles` في JWT.  
- **verify aud** → محتاج `eshop-api` يmatch `resource` في appsettings.

## Admin user

Seed admin-user → realm role Admin → token فيه `"roles": ["Admin"]` **لو** assign + mapper شغال.

## ملاحظاتي

_(فاضي)_
