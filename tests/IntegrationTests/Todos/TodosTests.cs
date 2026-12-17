using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Todos;

public sealed class TodosTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record TodoDto(Guid Id, Guid UserId, string Description, bool IsCompleted);


    private sealed record PagedTodosDto(List<TodoDto> Items, int PageNumber, int PageSize, int TotalCount, int Page, bool HasNextPage, bool HasPreviousPage);

    [Fact]
    public async Task CreateTodo_Should_IsolateIdempotencyKeysByUser()
    {
        string key = Guid.NewGuid().ToString();
        for (int i = 0; i < 2; i++)
        {
            (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
            Authenticate(tokens.AccessToken);
            using var request = new HttpRequestMessage(HttpMethod.Post, "todos");
            request.Headers.Add("Idempotency-Key", key);
            request.Content = JsonContent.Create(new
            {
                userId,
                description = "User scoped todo",
                labels = Array.Empty<string>(),
                priority = 1
            });
            using HttpResponseMessage response = await HttpClient.SendAsync(
                request, TestContext.Current.CancellationToken);
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
        }
    }

    [Fact]
    public async Task CreateTodo_Should_RejectConcurrentDuplicateRequests()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        string key = Guid.NewGuid().ToString();

        async Task<HttpResponseMessage> SendAsync()
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "todos");
            request.Headers.Add("Idempotency-Key", key);
            request.Content = JsonContent.Create(new
            {
                userId,
                description = "Concurrent todo",
                labels = Array.Empty<string>(),
                priority = 1
            });
            return await HttpClient.SendAsync(request, TestContext.Current.CancellationToken);
        }

        HttpResponseMessage[] responses = await Task.WhenAll(SendAsync(), SendAsync());
        using HttpResponseMessage first = responses[0];
        using HttpResponseMessage second = responses[1];
        responses.Count(response => response.StatusCode == HttpStatusCode.OK).ShouldBe(1);
        responses.Count(response => response.StatusCode == HttpStatusCode.Conflict).ShouldBe(1);
    }

    [Fact]
    public async Task CreateTodo_Should_ReserveKeyEvenWhenValidationFails()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        string key = Guid.NewGuid().ToString();

        async Task<HttpResponseMessage> SendAsync(string description)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "todos");
            request.Headers.Add("Idempotency-Key", key);
            request.Content = JsonContent.Create(new
            {
                userId, description, labels = Array.Empty<string>(), priority = 1
            });
            return await HttpClient.SendAsync(request, TestContext.Current.CancellationToken);
        }

        using HttpResponseMessage invalid = await SendAsync("");
        invalid.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        using HttpResponseMessage retry = await SendAsync("Valid todo");
        retry.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateTodo_Should_RejectDuplicateIdempotencyKey()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        string key = Guid.NewGuid().ToString();

        async Task<HttpResponseMessage> SendAsync()
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "todos");
            request.Headers.Add("Idempotency-Key", key);
            request.Content = JsonContent.Create(new
            {
                userId,
                description = "Idempotent todo",
                labels = Array.Empty<string>(),
                priority = 1
            });
            return await HttpClient.SendAsync(request, TestContext.Current.CancellationToken);
        }

        using HttpResponseMessage first = await SendAsync();
        first.EnsureSuccessStatusCode();
        using HttpResponseMessage second = await SendAsync();
        second.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetTodos_Should_ReturnBoundedPagesWithMetadata()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        for (int i = 0; i < 3; i++)
        {
            HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync(
                "todos",
                new { userId, description = $"Paged todo {i}", labels = Array.Empty<string>(), priority = 1 },
                TestContext.Current.CancellationToken);
            createResponse.EnsureSuccessStatusCode();
        }

        HttpResponseMessage firstResponse = await HttpClient.GetAsync(
            $"todos?userId={userId}&pageNumber=1&pageSize=2",
            TestContext.Current.CancellationToken);
        firstResponse.EnsureSuccessStatusCode();
        PagedTodosDto? first = await firstResponse.Content.ReadFromJsonAsync<PagedTodosDto>(
            TestContext.Current.CancellationToken);

        first.ShouldNotBeNull();
        first.PageNumber.ShouldBe(1);
        first.Page.ShouldBe(1);
        first.HasNextPage.ShouldBeTrue();
        first.HasPreviousPage.ShouldBeFalse();
        first.PageSize.ShouldBe(2);
        first.TotalCount.ShouldBe(3);
        first.Items.Count.ShouldBe(2);
        first.Items.ShouldAllBe(todo => todo.UserId == userId);

        HttpResponseMessage secondResponse = await HttpClient.GetAsync(
            $"todos?userId={userId}&pageNumber=2&pageSize=2",
            TestContext.Current.CancellationToken);
        secondResponse.EnsureSuccessStatusCode();
        PagedTodosDto? second = await secondResponse.Content.ReadFromJsonAsync<PagedTodosDto>(
            TestContext.Current.CancellationToken);

        second.ShouldNotBeNull();
        second.TotalCount.ShouldBe(3);
        second.Page.ShouldBe(2);
        second.HasNextPage.ShouldBeFalse();
        second.HasPreviousPage.ShouldBeTrue();
        second.Items.Count.ShouldBe(1);
        second.Items[0].Id.ShouldNotBeOneOf(first.Items.Select(todo => todo.Id).ToArray());
    }

    [Theory]
    [InlineData("asc", "Match A")]
    [InlineData("desc", "Match Z")]
    public async Task GetTodos_Should_FilterAndSortBeforePaging(string sortOrder, string expected)
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        foreach (string description in new[] { "Match Z", "Other", "Match A" })
        {
            using HttpResponseMessage created = await HttpClient.PostAsJsonAsync(
                "todos",
                new { userId, description, labels = Array.Empty<string>(), priority = 1 },
                TestContext.Current.CancellationToken);
            created.EnsureSuccessStatusCode();
        }

        using HttpResponseMessage response = await HttpClient.GetAsync(
            $"todos?userId={userId}&search=Match&sortColumn=description&sortOrder={sortOrder}&page=1&pageSize=1",
            TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        PagedTodosDto? result = await response.Content.ReadFromJsonAsync<PagedTodosDto>(
            TestContext.Current.CancellationToken);

        result.ShouldNotBeNull();
        result.TotalCount.ShouldBe(2);
        result.Items.Count.ShouldBe(1);
        result.Items[0].Description.ShouldBe(expected);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    [InlineData(2147483647, 100)]
    public async Task GetTodos_Should_RejectInvalidPagination(int pageNumber, int pageSize)
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        HttpResponseMessage response = await HttpClient.GetAsync(
            $"todos?userId={userId}&pageNumber={pageNumber}&pageSize={pageSize}",
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetTodo_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        // Act
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"todos/{Guid.NewGuid()}",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateTodo_Should_PersistTodo_ThatCanBeRetrievedById()
    {
        // Arrange
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var createRequest = new
        {
            userId,
            description = "Integration test todo",
            labels = new[] { "integration" },
            priority = 2
        };

        // Act
        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync(
            "todos",
            createRequest,
            TestContext.Current.CancellationToken);

        // Assert
        createResponse.EnsureSuccessStatusCode();
        Guid todoId = await createResponse.Content.ReadFromJsonAsync<Guid>(TestContext.Current.CancellationToken);
        todoId.ShouldNotBe(Guid.Empty);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"todos/{todoId}",
            TestContext.Current.CancellationToken);
        getResponse.EnsureSuccessStatusCode();

        TodoDto? todo = await getResponse.Content.ReadFromJsonAsync<TodoDto>(TestContext.Current.CancellationToken);
        todo!.Id.ShouldBe(todoId);
        todo.UserId.ShouldBe(userId);
        todo.Description.ShouldBe("Integration test todo");
        todo.IsCompleted.ShouldBeFalse();
    }

    [Fact]
    public async Task CompleteTodo_Should_MarkTodoAsCompleted()
    {
        // Arrange
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var createRequest = new
        {
            userId,
            description = "Todo to complete",
            labels = Array.Empty<string>(),
            priority = 1
        };
        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync(
            "todos",
            createRequest,
            TestContext.Current.CancellationToken);
        createResponse.EnsureSuccessStatusCode();
        Guid todoId = await createResponse.Content.ReadFromJsonAsync<Guid>(TestContext.Current.CancellationToken);

        // Act
        HttpResponseMessage completeResponse = await HttpClient.PutAsync(
            $"todos/{todoId}/complete",
            null,
            TestContext.Current.CancellationToken);

        // Assert
        completeResponse.EnsureSuccessStatusCode();

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"todos/{todoId}",
            TestContext.Current.CancellationToken);
        getResponse.EnsureSuccessStatusCode();
        TodoDto? todo = await getResponse.Content.ReadFromJsonAsync<TodoDto>(TestContext.Current.CancellationToken);
        todo!.IsCompleted.ShouldBeTrue();
    }
}
