# مرجع سريع — Claims في التوken (dev)

| Claim | متوقع | ملاحظة |
|-------|--------|--------|
| `iss` | `http://localhost:9090/realms/eshop` | = ValidIssuer في Program |
| `sub` | UUID | = Users.SubjectId |
| `roles` | Admin / Customer | من mapper — **VERIFY** بعد login |
| `aud` | eshop-api | mapper — validation **off** في appsettings |
| `exp` | +300s | access lifespan |

**بعد Login:** فك التوken محلياً واملأ الجدول من تجربتك.
