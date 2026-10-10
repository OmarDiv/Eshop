# Service Account و client الـ Admin — بالتفصيل

## 1) ليه clientين؟

| clientId | مين يستخدمه | سر؟ | ليه |
|----------|-------------|-----|-----|
| **eshop-web** | البشر (Postman/SPA) | لا (public) | password grant / PKCE — توken **user** |
| **eshop-identity-admin** | **Eshop.API** بس | نعم | Admin REST — **مفيش** user بيlogin |

**زي Identity قديم:**  
- User login = cookie/JWT user  
- Admin API key / client credentials = **ما تخلطش** بباسورد المستخدم

## 2) Service Account إيه؟

لما `serviceAccountsEnabled: true` على confidential client:

- Keycloak ينشئ user داخلي: `service-account-eshop-identity-admin`
- **client_credentials** grant: `client_id` + `client_secret` → access token **للسيرفر**
- التوken **مش** فيه Customer/Admin user role — فيه permissions الـ service account على `realm-management`

في `realm-export.json`: roles `view-users`, `manage-users`, …

## 3) Register بيستخدم إيه؟

`GetAdminTokenAsync` → **client_credentials** → POST `/admin/realms/eshop/users`.

**الباسورد اللي المستخدم بيدخله في Register** يروح **في body** create user — **مش** secret الـ client.

## 4) audience `eshop-api` — ليه مش client؟

- **Client** = تطبيق OAuth (web, admin).
- **Audience** = «مين المفروض **يقبل** access token ده؟»

مفيش client اسمه `eshop-api` في export — **mapper** يضيف `aud: eshop-api` عشان API (resource) تعرف التوken جالها **إنت**.

`resource: eshop-api` في appsettings = اسم للمكتبة.  
`verify-token-audience: false` = API **مش** بت rejecting توken لو aud مختلف — **خطر** في prod.

## 5) ملاحظاتي

_(فاضي)_
