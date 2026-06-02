using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CountryGwp.Tests;

// Boots the whole app in-memory and hits the endpoint.
[TestFixture]
public class CountryGwpApiTests
{
    [Test]
    public async Task PostAvg_ReturnsAverageForEachLob()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/server/api/gwp/avg",
            new { country = "ae", lob = new[] { "property", "transport" } });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, double>>();
        Assert.That(body, Is.Not.Null);
        Assert.That(body!["property"], Is.GreaterThan(0));
    }
}
