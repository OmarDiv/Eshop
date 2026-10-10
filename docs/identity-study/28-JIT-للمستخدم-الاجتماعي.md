# JIT — إنشاء user محلي أول ما ييجي توken (Social Login)

## 1) المشكلة

Google login → Keycloak user موجود → **مفيش** `/identity/register` → `Users` فاضي → `/identity/me` **404**.

## 2) الحل JIT (Just-In-Time)

**أول request** فيه JWT valid:

1. `sub` = SubjectId  
2. `email`, `given_name`, `family_name` من claims  
3. `SELECT` Users by SubjectId  
4. لو null → `INSERT` (Id جديد، SubjectId، Email، Names)  
5. **Unique index** على SubjectId يمنع duplicate — race: catch duplicate retry get

## 3) فين تحطه؟

| مكان | pros | cons |
|------|------|------|
| Middleware بعد Authentication | central | كل request hit |
| Filter على `/identity/*` | scoped | social on other routes? |
| MediatR behavior | clean | مش every query |

**توصية دراسة:** middleware خفيف `EnsureLocalUserMiddleware` — skip anonymous.

## 4) email ناقص / مش verified

- Facebook: ممكن مفيش email → placeholder + required action لاحقاً  
- Trust Email في broker — **خطر** takeover — [14-دخول-اجتماعي-وSSO.md](./14-دخول-اجتماعي-وSSO.md)

## 5) Role Customer

IdP mapper: hardcoded role Customer — أو JIT بعد insert ينادي Keycloak (أثقل).

## 6) ملاحظاتي

_(فاضي)_
