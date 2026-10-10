# من ASP.NET Identity اللي كنت تعرفه — لـ Keycloak في EShop

> **الهدف:** تربط كل حاجة عملتها قبل كدا (Users, Roles, Permissions, Manage) بالكود اللي في الريبو دلوقتي، من **الصفر** لحد ما تقدر **تكمّل** نفس السلوك.

---

## 1) الفكرة في سطر

**زمان:** الـ API كان **هو** اللي يخزّن الباسورد، يعمل SignIn، يحط Roles في DB أو claims، و `[Authorize(Policy = "Catalog:Read")]`.

**دلوقتي:** **Keycloak** يخزّن الباسورد ويدير الدخول (ومستقبلاً Google/GitHub). الـ API **يتأكد من التوكن** ويقرأ **بروفايلك وصلاحياتك المنطقية** من **Postgres (schema `identity`)**.

انت **لسه** محتاج جدول Users و RolePermission — بس **مصدر الـ Role الأساسي** في التوken جاي من Keycloak.

---

## 2) جدول الإسقاط (ده أهم حاجة في الفصل)

| اللي كنت تعمله | في Identity القديم | في EShop الحالي | ناقص؟ |
|----------------|-------------------|-----------------|-------|
| إنشاء مستخدم + باسورد | `UserManager.CreateAsync` | `RegisterCommand` → Keycloak Admin ثم `Users` في DB | **Role Customer** مش بتتadd في Keycloak |
| تسجيل دخول | `SignInManager.PasswordSignIn` + Cookie | `POST /identity/login` → Keycloak يرجع JWT | مفيش Cookie؛ مناسب dev |
| مين المستخدم في الـ request | `User` claims / `UserId` | `ClaimsPrincipal` + `sub` → `SubjectId` | لازم تتأكد mapping الـ claim |
| Roles | `AspNetRoles` / `AddToRoleAsync` | Roles في Keycloak + claim `roles` في JWT | Assign عند التسجيل |
| Permissions | جدول + Policy | `Permissions` + `RolePermissions` **seed** | **مش موصول** بـ Policies على endpoints |
| `[Authorize]` | على Controller | `RequireAuthorization()` على Carter | **أي توكن صالح** يعدّي |
| تغيير باسورد / Lock | UserManager | Keycloak Admin (مفيش endpoint في API) | Manage users |
| Google Login | `AddGoogle` على API | **Keycloak Broker** (مش في الكود) | JIT user في DB |
| SSO | نادر في Identity لوحده | Keycloak realm واحد + عدة clients | تعلّم في فصل 14 |

---

## 3) نظامين — ليه مش واحد؟

```mermaid
flowchart TB
  subgraph keycloak [Keycloak — هوية ودخول]
    KC_USER[مستخدم + باسورد]
    KC_ROLE[Admin / Customer]
    KC_SSO[Google / GitHub لاحقاً]
  end
  subgraph db [Postgres schema identity]
    APP_USER[Users + Addresses]
    PERM[Permissions + RolePermissions]
  end
  subgraph api [Eshop.API]
    JWT[التحقق من JWT]
    EP[Endpoints]
  end
  KC_USER -->|SubjectId = sub| APP_USER
  KC_ROLE -->|claim roles| JWT
  PERM -->|المفروض policies| EP
  JWT --> EP
```

- **Keycloak:** أمان الدخول، SSO، roles على مستوى المنصة.
- **DB عندك:** بيانات الشوب (عنوان، إيميل للعرض، ربط `SubjectId`).
- **RolePermission:** نفس فكرتك — **Customer** → `Catalog:Read` — بس لازم **كود** يقرا Role من التوken ويطبّق Policy.

---

## 4) الكود الحالي — امشي معاه زي ما كنت تمشي على Controller

### `Program.cs` — بدل `AddIdentity`

```csharp
AddKeycloakWebApiAuthentication(...)  // زي AddAuthentication().AddJwtBearer
AddAuthorization()                     // لسه محتاج AddPolicy
UseAuthentication(); UseAuthorization();
```

**معناها:** مفيش `SignInManager`. العميل (Postman/فرونت) يبعت `Authorization: Bearer <access_token>`.

---

### Register — بدل `CreateAsync` + transaction

1. تحقق إيميل مش موجود في `Users`.
2. **Keycloak** ينشئ اليوزر (الباسورد يروح Keycloak بس).
3. يرجع `SubjectId` (من `sub` في Keycloak).
4. ينشئ `User` + `UserAddress` محلياً.
5. لو DB فشل → **يمسح** اليوزر من Keycloak (تعويض).

**زي:** distributed transaction يدوي. **ناقص:** `AddToRoleAsync("Customer")` في Keycloak.

---

### Login — بدل Cookie

- API يكلم Keycloak: `grant_type=password` (تطوير).
- يرجع access + refresh للعميل.

**في الإنتاج:** الفرونت يعمل **Authorization Code + PKCE** مع Keycloak **مباشرة** — الباسورد ما يعديش على API.

---

### `/identity/me` — بدل `GetUserAsync(User)`

- يقرأ claim (حالياً `NameIdentifier`) = **`sub`** في الغالب.
- يدور `Users` على `SubjectId`.
- **مش** بيرجع العنوان رغم إنه اتحفظ في Register.

---

### Permissions — نفس seed، ناقص الـ wiring

في `RolePermissionConfiguration`:

- **Admin:** كل الـ permissions (1–6).
- **Customer:** Catalog:Read + Basket/Ordering read/write.

**اللي كنت تعمله:** Policy handler يقرأ Role → يحمل permissions.

**هنا:** محتاج تضيف في `Program.cs` (مستقبلاً):

- `AddAuthorization` + policies باسم `Catalog:Read`.
- `IClaimsTransformation` أو handler: role من JWT → claims permission.

---

## 5) Manage users — كنت تعمل إيه وهنا

| العملية | هنا |
|---------|-----|
| Create | `/identity/register` ✅ |
| Read profile | `/identity/me` ✅ |
| Update profile | ❌ |
| List users / Admin | ❌ (Keycloak Admin Console أو REST) |
| Assign role | ❌ في API — Keycloak فقط |
| Reset password | Keycloak |
| Disable | Keycloak `enabled` + حقل `Status` محلي (ممكن لاحقاً) |

**تطبيق خبرتك:** توسّع `IIdentityProviderService` + endpoints Admin تحت `[Authorize(Roles = "Admin")]` لما Policies تشتغل.

---

## 6) SSO و Google / Facebook / GitHub

**مش** `AddGoogle` على API.

1. تضيف **Identity Provider** في Keycloak (Google, GitHub, …).
2. المستخدم يسجل دخول → Keycloak يطلع **توken issuer Keycloak** (موحّد).
3. API نفس التحقق من JWT.

**مشكلة:** يوزر Google **ممكن ميبقاش** في جدول `Users` → `/identity/me` 404.

**الحل (زي create user أول مرة):** **JIT** — أول request authenticated: `INSERT` user من claims (`sub`, `email`, …) لو مش موجود.

**Password login:** مش هيشتغل ليوزر social-only.

---

## 7) من الصفر للاحتراف — ترتيبك

1. اقرأ فصل 02 (OAuth/OIDC).
2. شغّل Docker + Register + Login + فك التوken.
3. افهم فصل 08 و اربط RolePermission بـ Policy (خطة في 18).
4. فصل 14 — Broker + JIT.
5. فصل 16 — إنتاج.

---

## 8) اختبار سريع

1. إيه الفرق بين `Users.Id` (Guid) و `SubjectId`؟  
2. ليه `/products` مش كفاية `RequireAuthorization()` لو عايز Catalog:Read بس؟  
3. فين الباسwoord متخزن؟

<details>
<summary>الإجابات</summary>

1. `Id` داخلي للتطبيق؛ `SubjectId` = `sub` من Keycloak للربط.  
2. لأن أي توken valid يعدّي — مفيش Policy على permission.  
3. في Keycloak فقط — مش في جدول Users.

</details>

---

## 9) ملاحظاتي

_(فاضي)_

---

## 10) اللي جاي

- [02-أساسيات-الهوية.md](./02-أساسيات-الهوية.md) — theory OAuth من الصفر بالعربي.
