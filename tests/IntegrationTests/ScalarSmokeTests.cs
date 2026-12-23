using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace IntegrationTests;

public sealed class ScalarSmokeTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Scalar_Should_ServeHtml_InDevelopment()
    {
        using HttpResponseMessage response = await HttpClient.GetAsync(
            "/scalar/v1", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("text/html");

        string html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        html.ShouldContain("scalar", Case.Insensitive);
    }

    [Fact]
    public async Task OpenApi_Should_ServeValidDocument_InDevelopment()
    {
        using HttpResponseMessage response = await HttpClient.GetAsync(
            "/openapi/v1.json", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/json");

        await using Stream stream = await response.Content.ReadAsStreamAsync(
            TestContext.Current.CancellationToken);
        using JsonDocument document = await JsonDocument.ParseAsync(
            stream, cancellationToken: TestContext.Current.CancellationToken);

        document.RootElement.GetProperty("openapi").GetString().ShouldNotBeNullOrWhiteSpace();
        document.RootElement.GetProperty("paths").ValueKind.ShouldBe(JsonValueKind.Object);
    }
}
