using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Identity.Infrastructure.Keycloak.Models;

namespace Identity.Features.Login;

public class LoginEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/identity/login", async (LoginCommand command, IMediator mediator) =>
        {
            var tokenResponse = await mediator.Send(command);
            return Results.Ok(tokenResponse);
        })
        .WithName("Login")
        .Produces<TokenResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithTags("Identity");
    }
}
