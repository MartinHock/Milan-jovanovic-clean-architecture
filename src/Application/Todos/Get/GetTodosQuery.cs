using Application.Abstractions.Messaging;

namespace Application.Todos.Get;

public sealed record GetTodosQuery(Guid UserId, int PageNumber, int PageSize, string? Search = null, string? SortColumn = null, string? SortOrder = null) : IQuery<PagedTodosResponse>;

public sealed record PagedTodosResponse(
    List<TodoResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount)
{
    public int Page => PageNumber;

    public bool HasNextPage => (long)PageNumber * PageSize < TotalCount;

    public bool HasPreviousPage => PageNumber > 1;
}
