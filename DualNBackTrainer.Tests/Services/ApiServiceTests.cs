using DualNBackTrainer.Models;
using DualNBackTrainer.Services.Api;
using NSubstitute;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Xunit;

namespace DualNBackTrainer.Tests.Services;

public class ApiServiceTests : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly TestHttpMessageHandler _mockHandler;
    private readonly ApiService _apiService;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiServiceTests()
    {
        _mockHandler = new TestHttpMessageHandler();
        _httpClient = new HttpClient(_mockHandler);
        _apiService = new ApiService(_httpClient);
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }

    [Fact]
    public async Task IsAvailableAsync_WhenServerRespondsSuccessfully_ReturnsTrue()
    {
        // Arrange
        _mockHandler.SetResponse(HttpStatusCode.OK, "");

        // Act
        var result = await _apiService.IsAvailableAsync();

        // Assert
        Assert.True(result);
        Assert.Equal("http://localhost:5000/api/statistics", _mockHandler.LastRequestUri?.ToString());
    }

    [Fact]
    public async Task IsAvailableAsync_WhenServerRespondsWithError_ReturnsFalse()
    {
        // Arrange
        _mockHandler.SetResponse(HttpStatusCode.InternalServerError, "");

        // Act
        var result = await _apiService.IsAvailableAsync();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsAvailableAsync_WhenHttpExceptionThrown_ReturnsFalse()
    {
        // Arrange
        _mockHandler.SetException(new HttpRequestException("Network error"));

        // Act
        var result = await _apiService.IsAvailableAsync();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetProgressAsync_WhenSuccessfulResponse_ReturnsProgressData()
    {
        // Arrange
        var progressData = new ProgressData { Level = 3, Accuracy = 0.85, Sessions = 10 };
        var json = JsonSerializer.Serialize(progressData, _jsonOptions);
        _mockHandler.SetResponse(HttpStatusCode.OK, json);

        // Act
        var result = await _apiService.GetProgressAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Level);
        Assert.Equal(0.85, result.Accuracy);
        Assert.Equal(10, result.Sessions);
        Assert.Equal("http://localhost:5000/api/progress", _mockHandler.LastRequestUri?.ToString());
    }

    [Fact]
    public async Task GetProgressAsync_WhenErrorResponse_ReturnsNull()
    {
        // Arrange
        _mockHandler.SetResponse(HttpStatusCode.NotFound, "");

        // Act
        var result = await _apiService.GetProgressAsync();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetProgressAsync_WhenExceptionThrown_ReturnsNull()
    {
        // Arrange
        _mockHandler.SetException(new HttpRequestException("Network error"));

        // Act
        var result = await _apiService.GetProgressAsync();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task SaveProgressAsync_WhenSuccessfulResponse_ReturnsTrue()
    {
        // Arrange
        var progressData = new ProgressData { Level = 3, Accuracy = 0.85, Sessions = 10 };
        _mockHandler.SetResponse(HttpStatusCode.OK, "");

        // Act
        var result = await _apiService.SaveProgressAsync(progressData);

        // Assert
        Assert.True(result);
        Assert.Equal("http://localhost:5000/api/progress", _mockHandler.LastRequestUri?.ToString());
        Assert.Equal(HttpMethod.Post, _mockHandler.LastRequestMethod);
    }

    [Fact]
    public async Task SaveProgressAsync_WhenErrorResponse_ReturnsFalse()
    {
        // Arrange
        var progressData = new ProgressData { Level = 3, Accuracy = 0.85, Sessions = 10 };
        _mockHandler.SetResponse(HttpStatusCode.BadRequest, "");

        // Act
        var result = await _apiService.SaveProgressAsync(progressData);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task SaveProgressAsync_WhenExceptionThrown_ReturnsFalse()
    {
        // Arrange
        var progressData = new ProgressData { Level = 3, Accuracy = 0.85, Sessions = 10 };
        _mockHandler.SetException(new HttpRequestException("Network error"));

        // Act
        var result = await _apiService.SaveProgressAsync(progressData);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetSettingsAsync_WhenSuccessfulResponse_ReturnsGameSettings()
    {
        // Arrange
        var settingsDto = new { nBackLevel = 4, sequenceLength = 30, audioEnabled = true, visualEnabled = false };
        var json = JsonSerializer.Serialize(settingsDto, _jsonOptions);
        _mockHandler.SetResponse(HttpStatusCode.OK, json);

        // Act
        var result = await _apiService.GetSettingsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(4, result.NBackLevel);
        Assert.Equal(30, result.SequenceLength);
        Assert.True(result.AudioEnabled);
        Assert.False(result.VisualEnabled);
        Assert.Equal("http://localhost:5000/api/settings", _mockHandler.LastRequestUri?.ToString());
    }

    [Fact]
    public async Task GetSettingsAsync_WhenErrorResponse_ReturnsNull()
    {
        // Arrange
        _mockHandler.SetResponse(HttpStatusCode.NotFound, "");

        // Act
        var result = await _apiService.GetSettingsAsync();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetSettingsAsync_WhenExceptionThrown_ReturnsNull()
    {
        // Arrange
        _mockHandler.SetException(new HttpRequestException("Network error"));

        // Act
        var result = await _apiService.GetSettingsAsync();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task SaveSettingsAsync_WhenSuccessfulResponse_ReturnsTrue()
    {
        // Arrange
        var settings = new GameSettings { NBackLevel = 4, SequenceLength = 30, AudioEnabled = true, VisualEnabled = false };
        _mockHandler.SetResponse(HttpStatusCode.OK, "");

        // Act
        var result = await _apiService.SaveSettingsAsync(settings);

        // Assert
        Assert.True(result);
        Assert.Equal("http://localhost:5000/api/settings", _mockHandler.LastRequestUri?.ToString());
        Assert.Equal(HttpMethod.Post, _mockHandler.LastRequestMethod);
    }

    [Fact]
    public async Task SaveSettingsAsync_WhenErrorResponse_ReturnsFalse()
    {
        // Arrange
        var settings = new GameSettings { NBackLevel = 4, SequenceLength = 30 };
        _mockHandler.SetResponse(HttpStatusCode.BadRequest, "");

        // Act
        var result = await _apiService.SaveSettingsAsync(settings);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task SaveSettingsAsync_WhenExceptionThrown_ReturnsFalse()
    {
        // Arrange
        var settings = new GameSettings { NBackLevel = 4, SequenceLength = 30 };
        _mockHandler.SetException(new HttpRequestException("Network error"));

        // Act
        var result = await _apiService.SaveSettingsAsync(settings);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetStatisticsAsync_WhenSuccessfulResponse_ReturnsStatisticsData()
    {
        // Arrange
        var statisticsData = new StatisticsData { TotalSessions = 50, BestAccuracy = 0.95 };
        var json = JsonSerializer.Serialize(statisticsData, _jsonOptions);
        _mockHandler.SetResponse(HttpStatusCode.OK, json);

        // Act
        var result = await _apiService.GetStatisticsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(50, result.TotalSessions);
        Assert.Equal(0.95, result.BestAccuracy);
        Assert.Equal("http://localhost:5000/api/statistics", _mockHandler.LastRequestUri?.ToString());
    }

    [Fact]
    public async Task GetStatisticsAsync_WhenErrorResponse_ReturnsNull()
    {
        // Arrange
        _mockHandler.SetResponse(HttpStatusCode.InternalServerError, "");

        // Act
        var result = await _apiService.GetStatisticsAsync();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetStatisticsAsync_WhenExceptionThrown_ReturnsNull()
    {
        // Arrange
        _mockHandler.SetException(new HttpRequestException("Network error"));

        // Act
        var result = await _apiService.GetStatisticsAsync();

        // Assert
        Assert.Null(result);
    }
}

// Helper class for mocking HttpMessageHandler
public class TestHttpMessageHandler : HttpMessageHandler
{
    private HttpResponseMessage? _response;
    private Exception? _exception;
    
    public Uri? LastRequestUri { get; private set; }
    public HttpMethod? LastRequestMethod { get; private set; }
    public string? LastRequestContent { get; private set; }

    public void SetResponse(HttpStatusCode statusCode, string content)
    {
        _response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(content, Encoding.UTF8, "application/json")
        };
        _exception = null;
    }

    public void SetException(Exception exception)
    {
        _exception = exception;
        _response = null;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequestUri = request.RequestUri;
        LastRequestMethod = request.Method;
        
        if (request.Content != null)
        {
            LastRequestContent = await request.Content.ReadAsStringAsync();
        }

        if (_exception != null)
        {
            throw _exception;
        }

        return _response ?? new HttpResponseMessage(HttpStatusCode.InternalServerError);
    }
}