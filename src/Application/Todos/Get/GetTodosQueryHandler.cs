using System.Linq.Expressions;
using Application.Abstractions.Authentication;
using Domain.Todos;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Pagination;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Todos.Get;

internal sealed class GetTodosQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetTodosQuery, PagedTodosResponse>
{
    public async Task<Result<PagedTodosResponse>> Handle(GetTodosQuery query, CancellationToken cancellationToken)
    {
        if (query.UserId != userContext.UserId)
        {
            return Result.Failure<PagedTodosResponse>(UserErrors.Unauthorized());
        }

        IQueryable<Domain.Todos.TodoItem> userTodos = context.TodoItems
            .AsNoTracking()
            .Where(todoItem => todoItem.UserId == query.UserId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string search = query.Search;
            userTodos = userTodos.Where(todoItem => todoItem.Description.Contains(search));
        }

        Expression<Func<TodoItem, object>> sortProperty = query.SortColumn?.ToUpperInvariant() switch
        {
            "DESCRIPTION" => todoItem => todoItem.Description,
            "DUEDATE" => todoItem => todoItem.DueDate!,
            "PRIORITY" => todoItem => todoItem.Priority,
            _ => todoItem => todoItem.CreatedAt
        };

        IOrderedQueryable<TodoItem> orderedTodos =
            string.Equals(query.SortOrder, "desc", StringComparison.OrdinalIgnoreCase)
                ? userTodos.OrderByDescending(sortProperty)
                : userTodos.OrderBy(sortProperty);

        IQueryable<TodoResponse> responses = orderedTodos
            .ThenBy(todoItem => todoItem.Id)
            .Select(todoItem => new TodoResponse
            {
                Id = todoItem.Id,
                UserId = todoItem.UserId,
                Description = todoItem.Description,
                DueDate = todoItem.DueDate,
                Labels = todoItem.Labels,
                IsCompleted = todoItem.IsCompleted,
                CreatedAt = todoItem.CreatedAt,
                CompletedAt = todoItem.CompletedAt
            });

        PagedList<TodoResponse> page = await PagedList<TodoResponse>.CreateAsync(
            responses, query.PageNumber, query.PageSize, cancellationToken);

        return new PagedTodosResponse(page.Items.ToList(), page.Page, page.PageSize, page.TotalCount);
    }
}
