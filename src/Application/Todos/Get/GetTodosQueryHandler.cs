using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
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

        int totalCount = await userTodos.CountAsync(cancellationToken);

        List<TodoResponse> todos = await userTodos
            .OrderBy(todoItem => todoItem.CreatedAt)
            .ThenBy(todoItem => todoItem.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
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
            })
            .ToListAsync(cancellationToken);

        return new PagedTodosResponse(todos, query.PageNumber, query.PageSize, totalCount);
    }
}
