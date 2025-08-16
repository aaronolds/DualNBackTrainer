using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text;
using System.Text.Json;

namespace DualNBackTrainer.Server.Tests.Integration;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetProgress_ReturnsSuccessAndCorrectContentType()
    {
        // Act
        var response = await _client.GetAsync("/api/progress");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetProgress_ReturnsExpectedJsonStructure()
    {
        // Act
        var response = await _client.GetAsync("/api/progress");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.NotEmpty(content);
        
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;
        
        Assert.True(root.TryGetProperty("level", out _));
        Assert.True(root.TryGetProperty("accuracy", out _));
        Assert.True(root.TryGetProperty("sessions", out _));
    }

    [Fact]
    public async Task PostProgress_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var progressData = new
        {
            Level = 3,
            Accuracy = 85.5,
            Sessions = 12
        };
        var json = JsonSerializer.Serialize(progressData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/progress", content);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostProgress_ReturnsSuccessResponse()
    {
        // Arrange
        var progressData = new
        {
            Level = 2,
            Accuracy = 90.0,
            Sessions = 8
        };
        var json = JsonSerializer.Serialize(progressData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/progress", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var jsonDoc = JsonDocument.Parse(responseContent);
        var root = jsonDoc.RootElement;
        Assert.True(root.TryGetProperty("success", out var successElement));
        Assert.True(successElement.GetBoolean());
    }

    [Fact]
    public async Task GetSettings_ReturnsSuccessAndCorrectContentType()
    {
        // Act
        var response = await _client.GetAsync("/api/settings");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetSettings_ReturnsExpectedJsonStructure()
    {
        // Act
        var response = await _client.GetAsync("/api/settings");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.NotEmpty(content);
        
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;
        
        Assert.True(root.TryGetProperty("nBackLevel", out _));
        Assert.True(root.TryGetProperty("sequenceLength", out _));
        Assert.True(root.TryGetProperty("audioEnabled", out _));
        Assert.True(root.TryGetProperty("visualEnabled", out _));
    }

    [Fact]
    public async Task PostSettings_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var settingsData = new
        {
            NBackLevel = 4,
            SequenceLength = 30,
            AudioEnabled = true,
            VisualEnabled = false
        };
        var json = JsonSerializer.Serialize(settingsData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/settings", content);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostSettings_ReturnsSuccessResponse()
    {
        // Arrange
        var settingsData = new
        {
            NBackLevel = 2,
            SequenceLength = 20,
            AudioEnabled = true,
            VisualEnabled = true
        };
        var json = JsonSerializer.Serialize(settingsData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/settings", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var jsonDoc = JsonDocument.Parse(responseContent);
        var root = jsonDoc.RootElement;
        Assert.True(root.TryGetProperty("success", out var successElement));
        Assert.True(successElement.GetBoolean());
    }

    [Fact]
    public async Task GetStatistics_ReturnsSuccessAndCorrectContentType()
    {
        // Act
        var response = await _client.GetAsync("/api/statistics");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetStatistics_ReturnsExpectedJsonStructure()
    {
        // Act
        var response = await _client.GetAsync("/api/statistics");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.NotEmpty(content);
        
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;
        
        Assert.True(root.TryGetProperty("totalSessions", out _));
        Assert.True(root.TryGetProperty("bestAccuracy", out _));
        Assert.True(root.TryGetProperty("averageLevel", out _));
    }

    [Fact]
    public async Task AllEndpoints_ReturnValidJson()
    {
        // Arrange
        var endpoints = new[] { "/api/progress", "/api/settings", "/api/statistics" };

        foreach (var endpoint in endpoints)
        {
            // Act
            var response = await _client.GetAsync(endpoint);
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotEmpty(content);
            
            // Verify valid JSON
            var exception = Record.Exception(() => JsonDocument.Parse(content));
            Assert.Null(exception);
        }
    }

    [Fact]
    public async Task PostEndpoints_WithEmptyBody_HandleGracefully()
    {
        // Arrange
        var emptyContent = new StringContent("{}", Encoding.UTF8, "application/json");
        var postEndpoints = new[] { "/api/progress", "/api/settings" };

        foreach (var endpoint in postEndpoints)
        {
            // Act
            var response = await _client.PostAsync(endpoint, emptyContent);

            // Assert
            // Should not return server errors (5xx)
            Assert.True((int)response.StatusCode < 500, 
                $"Endpoint {endpoint} returned server error: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task PostEndpoints_WithMalformedJson_HandleGracefully()
    {
        // Arrange
        var malformedContent = new StringContent("{ invalid json }", Encoding.UTF8, "application/json");
        var postEndpoints = new[] { "/api/progress", "/api/settings" };

        foreach (var endpoint in postEndpoints)
        {
            // Act
            var response = await _client.PostAsync(endpoint, malformedContent);

            // Assert
            // Should return 400 Bad Request for malformed JSON
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }

    [Fact]
    public async Task NonExistentEndpoint_Returns404()
    {
        // Act
        var response = await _client.GetAsync("/api/nonexistent");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}