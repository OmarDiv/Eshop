# مسار MediatR على Register / Login

## الترتيب (Shared)

1. **ValidationBehavior** — FluentValidation — يفشل → 400 ProblemDetails  
2. **LoggingBehavior** — Login/Register **مش** بilog `{@Request}` (باسwoord)  
3. **Handler** — شغل فعلي

## Register

`RegisterEndpoint` → `RegisterCommand` → Handler → Keycloak + DB.

## Login

`LoginEndpoint` → `LoginCommand` → Handler → `LoginAsync` only.

## GlobalExceptionHandler

`BadRequestException`, `NotFoundException`, Validation → JSON problems.

## LoggingBehavior bug (awareness)

بعد كل request فيه **Warning** مرتين بالـ duration — مش security — noise في اللogs.

## ملاحظاتي

_(فاضي)_
