# ربط RolePermission بـ Policies (زي Identity القديم)

> **دراسة فقط** — الخطوات اللي **تعملها في الكود** لما تقرر — مش مطبّقة في الريبو.

## 1) اللي عندك جاهز

- JWT فيه **role** (لو assign في Keycloak): claim `roles`.
- DB فيه **RolePermissions** + **Permissions** (Catalog:Read, …).

## 2) اللي ناقص (3 طبقات)

```mermaid
flowchart LR
  JWT[roles في JWT] --> T[ClaimsTransformation]
  T --> P[claims permission]
  P --> H[AuthorizationHandler / Policy]
  H --> EP[Endpoint]
```

### طبقة 1 — Role في Keycloak

عند Register: Admin API  
`POST .../users/{id}/role-mappings/realm`  
body: `[{"name":"Customer"}]`

أو Default realm role في Keycloak UI.

### طبقة 2 — IClaimsTransformation

**إيه اللي بيعمله؟**  
قبل ما authorization يشتغl، ASP.NET ينادي transformation:

1. يقرأ role من User (مثلاً `"Customer"`).
2. يquery DB: `RolePermissions` where RoleName = Customer.
3. يjoin `Permissions` → أسماء `Catalog:Read`, …
4. يضيف claim لكل permission (type: `"permission"`, value: `"Catalog:Read"`).

**إسقاط:** زي ما كنت تحمل permissions في claims بعد login — بس المصدر DB + role من JWT.

**Caching:** cache `(role → permissions)` في memory عشان DB كل request.

### طبقة 3 — Policies

في `Program.cs` (مconcept):

```csharp
options.AddPolicy("Catalog:Read", policy =>
    policy.RequireClaim("permission", "Catalog:Read"));
```

على endpoint:

```csharp
.RequireAuthorization("Catalog:Read")
```

**Admin:** transformation تحط **كل** permissions لـ role Admin (أو multiple roles).

## 3) `[Authorize(Roles = "Admin")]` vs Policy

| | Roles | Policy permission |
|---|-------|-------------------|
| المصدر | JWT `roles` مباشرة | DB RolePermission |
| مرونة | قليلة | عالية — نفس Identity قديم |
| Admin panel | `[Authorize(Roles="Admin")]` كافي | optional |

**توصية لمشروعك:** Policies بأسماء permissions للـ modules؛ Admin role للـ manage endpoints.

## 4) FallbackPolicy

`options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();`  
**مش** كفاية لو عايز Catalog:Read — لازم explicit policy per endpoint.

## 5) تمرين

اكتب جدول: Endpoint | Policy | Role minimum في Keycloak.

## 6) ملاحظاتي

_(فاضي)_
