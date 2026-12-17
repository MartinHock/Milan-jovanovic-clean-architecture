using Application.Abstractions.Messaging;

namespace Application.Todos.Get;

public sealed record GetTodosQuery(Guid UserId, int PageNumber, int PageSize) : IQuery<PagedTodosResponse>;

public sealed record PagedTodosResponse(
    List<TodoResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
