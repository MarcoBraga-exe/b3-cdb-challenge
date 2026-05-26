using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace B3.Cdb.Tests.Integration;

public class CdbEndpointTests
    : IClassFixture<
        WebApplicationFactory<Program>>
{
    private readonly HttpClient
        _client;

    public CdbEndpointTests(
        WebApplicationFactory<
            Program> factory)
    {
        _client =
            factory
                .CreateClient();
    }

    [Fact]
    public async Task
        Should_Return_Cdb_Result()
    {
        // Arrange
        var request = new
        {
            initialValue = 1000,
            months = 12
        };

        // Act
        var response =
            await _client
                .PostAsJsonAsync(
                    "/cdb/calculate",
                    request);

        // Assert
        response.StatusCode
            .Should()
            .Be(
                HttpStatusCode.OK);

        var content =
            await response
                .Content
                .ReadAsStringAsync();

        content.Should()
            .Contain(
                "grossAmount");

        content.Should()
            .Contain(
                "netAmount");
    }

    [Fact]
    public async Task
        Should_Return_BadRequest()
    {
        // Arrange
        var request = new
        {
            initialValue = 0,
            months = 1
        };

        // Act
        var response =
            await _client
                .PostAsJsonAsync(
                    "/cdb/calculate",
                    request);

        // Assert
        response.StatusCode
            .Should()
            .Be(
                HttpStatusCode
                    .BadRequest);
    }
}