namespace Basket.Basket.Feature.CreateBasket
{
    public record CreateBasketRequest(ShoppingCartDto ShoppingCart);
    public record CreateBasketResponse(Guid Id);
    public class CreateBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/basket", async ([FromBody] CreateBasketRequest request, ISender sender) =>
            {
                var command = request.Adapt<CreateBasketCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<CreateBasketResponse>();
                return Results.Created($"/basket/{response.Id}", response);
            })
        .WithName("CreateBasket")
        .Produces<CreateBasketResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Creates a new basket.")
        .WithDescription("Creates a new basket.")
        .RequireAuthorization();
        }
    }
}
