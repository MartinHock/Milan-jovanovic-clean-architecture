using System.Net;

namespace IntegrationTests;

public sealed class SecurityHeadersTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Health_Should_ReturnUpstreamSecurityHeaders()
    {
        using HttpResponseMessage response = await HttpClient.GetAsync(
            "health", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.GetValues("X-Content-Type-Options").Single().ShouldBe("nosniff");
        response.Headers.GetValues("X-Frame-Options").Single().ShouldBe("DENY");
        response.Headers.GetValues("Referrer-Policy").Single().ShouldBe("no-referrer");
        response.Headers.GetValues("X-Permitted-Cross-Domain-Policies").Single().ShouldBe("none");
        response.Headers.GetValues("Cross-Origin-Opener-Policy").Single().ShouldBe("same-origin");
    }

    [Fact]
    public async Task Cors_Should_Not_AllowUnconfiguredOrigin()
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "users/login");
        request.Headers.Add("Origin", "https://untrusted.example");
        request.Headers.Add("Access-Control-Request-Method", "POST");

        using HttpResponseMessage response = await HttpClient.SendAsync(
            request, TestContext.Current.CancellationToken);

        response.Headers.Contains("Access-Control-Allow-Origin").ShouldBeFalse();
    }
}
