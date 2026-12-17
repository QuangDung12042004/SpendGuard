// =============================================================================
// File: HealthEndpointTests.cs
// Mục đích: Kiểm thử chức năng (Functional Test) cho endpoint GET /health qua WebApplicationFactory<Program>.
// Tác dụng: Đảm bảo pipeline ASP.NET Core của SpendGuard.Web khởi động và phản hồi Healthy OK.
// =============================================================================

using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SpendGuard.FunctionalTests;

public class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task GetHealth_ReturnsHealthyOk()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Healthy", body, StringComparison.OrdinalIgnoreCase);
    }
}
