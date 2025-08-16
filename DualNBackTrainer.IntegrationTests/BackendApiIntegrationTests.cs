using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using System.Text.Json;
using DualNBackTrainer.Models;
using DualNBackTrainer.Services.Api;
using Xunit;

namespace DualNBackTrainer.IntegrationTests;

public class BackendApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public BackendApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [Fact]
    public async Task Backend_IsRunning()
    {
        // Simple test to verify backend is accessible
        var response = await _client.GetAsync("/api/statistics");
        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task StatisticsEndpoint_ReturnsValidData()
    {
        // Test statistics endpoint
        var response = await _client.GetAsync("/api/statistics");
        Assert.True(response.IsSuccessStatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        Assert.NotNull(content);
        
        var statsJson = await response.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
        
        // Verify basic structure exists
        Assert.True(statsJson.TryGetProperty("totalSessions", out _));
        Assert.True(statsJson.TryGetProperty("bestAccuracy", out _));
        Assert.True(statsJson.TryGetProperty("averageLevel", out _));
    }

    [Fact]
    public async Task SettingsEndpoint_GetAndPost()
    {
        // Test settings GET
        var getResponse = await _client.GetAsync("/api/settings");
        Assert.True(getResponse.IsSuccessStatusCode);
        
        // Test settings POST
        var settings = new
        {
            nBackLevel = 3,
            sequenceLength = 20,
            audioEnabled = true,
            visualEnabled = true
        };

        var postResponse = await _client.PostAsJsonAsync("/api/settings", settings, _jsonOptions);
        Assert.True(postResponse.IsSuccessStatusCode);

        // Verify settings were saved by retrieving them
        var verifyResponse = await _client.GetAsync("/api/settings");
        var savedSettings = await verifyResponse.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
        
        Assert.Equal(3, savedSettings.GetProperty("nBackLevel").GetInt32());
        Assert.Equal(20, savedSettings.GetProperty("sequenceLength").GetInt32());
        Assert.True(savedSettings.GetProperty("audioEnabled").GetBoolean());
        Assert.True(savedSettings.GetProperty("visualEnabled").GetBoolean());
    }

    [Fact]
    public async Task ProgressEndpoint_GetAndPost()
    {
        // Test progress POST
        var progress = new
        {
            level = 4,
            accuracy = 87.5,
            sessions = 12
        };

        var postResponse = await _client.PostAsJsonAsync("/api/progress", progress, _jsonOptions);
        Assert.True(postResponse.IsSuccessStatusCode);

        // Test progress GET
        var getResponse = await _client.GetAsync("/api/progress");
        Assert.True(getResponse.IsSuccessStatusCode);
        
        var savedProgress = await getResponse.Content.ReadFromJsonAsync<JsonElement>(_jsonOptions);
        Assert.Equal(4, savedProgress.GetProperty("level").GetInt32());
        Assert.Equal(87.5, savedProgress.GetProperty("accuracy").GetDouble(), 1);
        Assert.Equal(12, savedProgress.GetProperty("sessions").GetInt32());
    }

    [Fact]
    public async Task ApiService_IntegrationWithRealBackend()
    {
        // Test the ApiService class against the real backend
        var apiService = new ApiService(_client);

        // Test availability check
        var isAvailable = await apiService.IsAvailableAsync();
        Assert.True(isAvailable);

        // Test settings round trip
        var testSettings = new GameSettings
        {
            NBackLevel = 2,
            SequenceLength = 15,
            AudioEnabled = false,
            VisualEnabled = true
        };

        var settingsSaved = await apiService.SaveSettingsAsync(testSettings);
        Assert.True(settingsSaved);

        var retrievedSettings = await apiService.GetSettingsAsync();
        Assert.NotNull(retrievedSettings);
        Assert.Equal(2, retrievedSettings.NBackLevel);
        Assert.Equal(15, retrievedSettings.SequenceLength);
        Assert.False(retrievedSettings.AudioEnabled);
        Assert.True(retrievedSettings.VisualEnabled);

        // Test progress round trip
        var testProgress = new ProgressData
        {
            Level = 3,
            Accuracy = 92.0,
            Sessions = 8
        };

        var progressSaved = await apiService.SaveProgressAsync(testProgress);
        Assert.True(progressSaved);

        var retrievedProgress = await apiService.GetProgressAsync();
        Assert.NotNull(retrievedProgress);
        Assert.Equal(3, retrievedProgress.Level);
        Assert.Equal(92.0, retrievedProgress.Accuracy, 1);
        Assert.Equal(8, retrievedProgress.Sessions);

        // Test statistics
        var stats = await apiService.GetStatisticsAsync();
        Assert.NotNull(stats);
        Assert.True(stats.TotalSessions >= 0);
        Assert.True(stats.BestAccuracy >= 0.0);
        Assert.True(stats.AverageLevel >= 0.0);
    }

    [Fact]
    public async Task MultipleRequests_DataConsistency()
    {
        // Test that multiple requests maintain data consistency
        var apiService = new ApiService(_client);

        // Save known data
        var progress = new ProgressData { Level = 5, Accuracy = 95.0, Sessions = 20 };
        await apiService.SaveProgressAsync(progress);

        // Make multiple requests and verify consistency
        for (int i = 0; i < 5; i++)
        {
            var retrieved = await apiService.GetProgressAsync();
            Assert.NotNull(retrieved);
            Assert.Equal(5, retrieved.Level);
            Assert.Equal(95.0, retrieved.Accuracy, 1);
            Assert.Equal(20, retrieved.Sessions);
            
            await Task.Delay(100); // Small delay between requests
        }
    }

    [Fact]
    public async Task ErrorHandling_MalformedRequests()
    {
        // Test that backend handles malformed requests gracefully
        
        // Invalid JSON
        var invalidContent = new StringContent("{invalid json}", System.Text.Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/settings", invalidContent);
        Assert.False(response.IsSuccessStatusCode);

        // Non-existent endpoint
        var notFoundResponse = await _client.GetAsync("/api/nonexistent");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, notFoundResponse.StatusCode);
    }

    [Fact]
    public async Task ContentTypes_AreCorrect()
    {
        // Verify all endpoints return JSON
        var endpoints = new[] { "/api/statistics", "/api/settings", "/api/progress" };

        foreach (var endpoint in endpoints)
        {
            var response = await _client.GetAsync(endpoint);
            Assert.True(response.IsSuccessStatusCode);
            
            var contentType = response.Content.Headers.ContentType?.MediaType;
            Assert.Equal("application/json", contentType);
        }
    }
}