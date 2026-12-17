using Application.Abstractions.Messaging;
using Application.Todos.Get;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Todos;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("todos", async (
            Guid userId,
            int? pageNumber,
            int? pageSize,
            IQueryHandler<GetTodosQuery, PagedTodosResponse> handler,
            CancellationToken cancellationToken) =>
        {
            int page = pageNumber ?? 1;
            int size = pageSize ?? 10;

            if (page < 1 || size is < 1 or > 100 ||
                ((long)page - 1) * size > int.MaxValue)
            {
                return Results.BadRequest("pageNumber must be positive, pageSize must be between 1 and 100, and the page offset must be supported.");
            }

            var query = new GetTodosQuery(userId, page, size);
            Result<PagedTodosResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Todos)
        .RequireAuthorization();
    }
}
