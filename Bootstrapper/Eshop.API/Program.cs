using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.Data.Interceptors;
using Identity;


var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddStackExchangeRedisCache(cfg =>
{
    cfg.Configuration = builder.Configuration.GetConnectionString("Redis");
});
var CatalogAssembly = typeof(CatalogModule).Assembly;
var BasketAssembly = typeof(BasketModule).Assembly;
var OrderingAssembly = typeof(OrderingModule).Assembly;
var IdentityAssembly = typeof(IdentityModule).Assembly;

builder.Services.AddCarterWithAssmblies(CatalogAssembly, BasketAssembly, OrderingAssembly, IdentityAssembly);
builder.Services.AddMediatRWithAssmblies(CatalogAssembly, BasketAssembly, OrderingAssembly, IdentityAssembly);
builder.Services.AddMassTransitWithAssmblies(builder.Configuration, CatalogAssembly, BasketAssembly, OrderingAssembly, IdentityAssembly);
builder.Services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
builder.Services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventInterceptor>();

builder.Services.AddKeycloakWebApiAuthentication(builder.Configuration, options =>
{
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters.ValidIssuer = "http://localhost:9090/realms/eshop";
});
builder.Services.AddAuthorization();

builder.Services
    .AddCatalogModule(builder.Configuration)
    .AddBasketModule(builder.Configuration)
    .AddOrderingModule(builder.Configuration)
    .AddIdentityModule(builder.Configuration);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapCarter();

await app.UseCatalogModuleAsync();
await app.UseBasketModuleAsync();
await app.UseOrderingModuleAsync();
await app.UseIdentityModuleAsync();


app.Run();
