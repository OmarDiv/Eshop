# مرجع سريع — أوامر

```powershell
# Stack
docker compose -f docker-compose.yml -f docker-compose.override.yml up -d eshopdb identity

# API
dotnet run --project Bootstrapper/Eshop.API/Eshop.API.csproj

# Discovery
Invoke-RestMethod http://localhost:9090/realms/eshop/.well-known/openid-configuration

# فحص بورت
Test-NetConnection localhost -Port 9090
```

طلبات HTTP: [requests/identity.http](./requests/identity.http)
