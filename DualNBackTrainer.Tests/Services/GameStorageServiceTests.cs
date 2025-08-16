using DualNBackTrainer.Models;
using DualNBackTrainer.Services;
using DualNBackTrainer.Services.Api;
using NSubstitute;
using Xunit;

namespace DualNBackTrainer.Tests.Services;

public class GameStorageServiceTests
{
    private readonly IStorageService _mockLocalStorage;
    private readonly IApiService _mockApiService;
    private readonly GameStorageService _gameStorageService;

    public GameStorageServiceTests()
    {
        _mockLocalStorage = Substitute.For<IStorageService>();
        _mockApiService = Substitute.For<IApiService>();
        _gameStorageService = new GameStorageService(_mockLocalStorage, _mockApiService);
    }

    [Fact]
    public async Task LoadSettingsAsync_WhenBackendAvailableWithSettings_ReturnsBackendSettings()
    {
        // Arrange
        var backendSettings = new GameSettings { NBackLevel = 3, SequenceLength = 25 };
        _mockApiService.IsAvailableAsync().Returns(true);
        _mockApiService.GetSettingsAsync().Returns(backendSettings);

        // Act
        var result = await _gameStorageService.LoadSettingsAsync();

        // Assert
        Assert.Equal(backendSettings, result);
        await _mockLocalStorage.Received(1).SetItemAsync(StorageKeys.GameSettings, backendSettings);
    }

    [Fact]
    public async Task LoadSettingsAsync_WhenBackendAvailableButNoSettings_FallsBackToLocal()
    {
        // Arrange
        var localSettings = new GameSettings { NBackLevel = 2, SequenceLength = 20 };
        _mockApiService.IsAvailableAsync().Returns(true);
        _mockApiService.GetSettingsAsync().Returns((GameSettings?)null);
        _mockLocalStorage.GetItemAsync<GameSettings>(StorageKeys.GameSettings).Returns(localSettings);

        // Act
        var result = await _gameStorageService.LoadSettingsAsync();

        // Assert
        Assert.Equal(localSettings, result);
        await _mockLocalStorage.Received(1).GetItemAsync<GameSettings>(StorageKeys.GameSettings);
    }

    [Fact]
    public async Task LoadSettingsAsync_WhenBackendNotAvailable_ReturnsLocalSettings()
    {
        // Arrange
        var localSettings = new GameSettings { NBackLevel = 2, SequenceLength = 20 };
        _mockApiService.IsAvailableAsync().Returns(false);
        _mockLocalStorage.GetItemAsync<GameSettings>(StorageKeys.GameSettings).Returns(localSettings);

        // Act
        var result = await _gameStorageService.LoadSettingsAsync();

        // Assert
        Assert.Equal(localSettings, result);
        await _mockLocalStorage.Received(1).GetItemAsync<GameSettings>(StorageKeys.GameSettings);
        await _mockApiService.DidNotReceive().GetSettingsAsync();
    }

    [Fact]
    public async Task LoadSettingsAsync_WhenNoSettingsFound_ReturnsDefaultSettings()
    {
        // Arrange
        _mockApiService.IsAvailableAsync().Returns(false);
        _mockLocalStorage.GetItemAsync<GameSettings>(StorageKeys.GameSettings).Returns((GameSettings?)null);

        // Act
        var result = await _gameStorageService.LoadSettingsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<GameSettings>(result);
    }

    [Fact]
    public async Task LoadSettingsAsync_WhenExceptionThrown_ReturnsDefaultSettings()
    {
        // Arrange
        _mockApiService.IsAvailableAsync().Returns(Task.FromException<bool>(new Exception("API error")));

        // Act
        var result = await _gameStorageService.LoadSettingsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<GameSettings>(result);
    }

    [Fact]
    public async Task SaveSettingsAsync_SavesToLocalStorage()
    {
        // Arrange
        var settings = new GameSettings { NBackLevel = 3, SequenceLength = 25 };
        _mockApiService.IsAvailableAsync().Returns(false);

        // Act
        await _gameStorageService.SaveSettingsAsync(settings);

        // Assert
        await _mockLocalStorage.Received(1).SetItemAsync(StorageKeys.GameSettings, settings);
    }

    [Fact]
    public async Task SaveSettingsAsync_WhenBackendAvailable_SyncsWithBackend()
    {
        // Arrange
        var settings = new GameSettings { NBackLevel = 3, SequenceLength = 25 };
        _mockApiService.IsAvailableAsync().Returns(true);

        // Act
        await _gameStorageService.SaveSettingsAsync(settings);

        // Assert
        await _mockLocalStorage.Received(1).SetItemAsync(StorageKeys.GameSettings, settings);
        await _mockApiService.Received(1).SaveSettingsAsync(settings);
    }

    [Fact]
    public async Task SaveSettingsAsync_WhenExceptionThrown_DoesNotThrow()
    {
        // Arrange
        var settings = new GameSettings { NBackLevel = 3, SequenceLength = 25 };
        _mockLocalStorage.When(x => x.SetItemAsync(StorageKeys.GameSettings, settings))
            .Do(x => throw new Exception("Storage error"));

        // Act & Assert - Should not throw
        await _gameStorageService.SaveSettingsAsync(settings);
    }

    [Fact]
    public async Task LoadSessionHistoryAsync_WhenSessionsExist_ReturnsSessions()
    {
        // Arrange
        var sessions = new List<GameSession>
        {
            new() { NBackLevel = 2, AudioCorrect = 8, AudioIncorrect = 2, VisualCorrect = 0, VisualIncorrect = 0 }, // 80% accuracy
            new() { NBackLevel = 3, AudioCorrect = 7, AudioIncorrect = 3, VisualCorrect = 0, VisualIncorrect = 0 }  // 70% accuracy
        };
        _mockLocalStorage.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory).Returns(sessions);

        // Act
        var result = await _gameStorageService.LoadSessionHistoryAsync();

        // Assert
        Assert.Equal(sessions, result);
    }

    [Fact]
    public async Task LoadSessionHistoryAsync_WhenNoSessions_ReturnsEmptyList()
    {
        // Arrange
        _mockLocalStorage.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory).Returns((List<GameSession>?)null);

        // Act
        var result = await _gameStorageService.LoadSessionHistoryAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task LoadSessionHistoryAsync_WhenExceptionThrown_ReturnsEmptyList()
    {
        // Arrange
        _mockLocalStorage.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory)
            .Returns(Task.FromException<List<GameSession>?>(new Exception("Storage error")));

        // Act
        var result = await _gameStorageService.LoadSessionHistoryAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task SaveSessionAsync_AddsSessionToHistory()
    {
        // Arrange
        var existingSessions = new List<GameSession>
        {
            new() { NBackLevel = 2, AudioCorrect = 8, AudioIncorrect = 2, VisualCorrect = 0, VisualIncorrect = 0 } // 80% accuracy
        };
        var newSession = new GameSession { NBackLevel = 3, AudioCorrect = 9, AudioIncorrect = 1, VisualCorrect = 0, VisualIncorrect = 0 }; // 90% accuracy
        
        _mockLocalStorage.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory).Returns(existingSessions);
        _mockApiService.IsAvailableAsync().Returns(false);

        // Act
        await _gameStorageService.SaveSessionAsync(newSession);

        // Assert
        await _mockLocalStorage.Received(1).SetItemAsync(StorageKeys.SessionHistory, 
            Arg.Is<List<GameSession>>(list => list.Count == 2 && list.Contains(newSession)));
    }

    [Fact]
    public async Task SaveSessionAsync_WhenOver100Sessions_KeepsLast100()
    {
        // Arrange
        var existingSessions = new List<GameSession>();
        for (int i = 0; i < 100; i++)
        {
            existingSessions.Add(new GameSession { NBackLevel = 2, AudioCorrect = 8, AudioIncorrect = 2, VisualCorrect = 0, VisualIncorrect = 0 }); // 80% accuracy
        }
        
        var newSession = new GameSession { NBackLevel = 3, AudioCorrect = 9, AudioIncorrect = 1, VisualCorrect = 0, VisualIncorrect = 0 }; // 90% accuracy
        _mockLocalStorage.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory).Returns(existingSessions);
        _mockApiService.IsAvailableAsync().Returns(false);

        // Act
        await _gameStorageService.SaveSessionAsync(newSession);

        // Assert
        await _mockLocalStorage.Received(1).SetItemAsync(StorageKeys.SessionHistory, 
            Arg.Is<List<GameSession>>(list => list.Count == 100 && list.Contains(newSession)));
    }

    [Fact]
    public async Task SaveSessionAsync_WhenBackendAvailable_SyncsProgress()
    {
        // Arrange
        var session = new GameSession { NBackLevel = 3, AudioCorrect = 9, AudioIncorrect = 1, VisualCorrect = 0, VisualIncorrect = 0 }; // 90% accuracy
        _mockLocalStorage.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory).Returns(new List<GameSession>());
        _mockApiService.IsAvailableAsync().Returns(true);

        // Act
        await _gameStorageService.SaveSessionAsync(session);

        // Assert
        await _mockApiService.Received(1).SaveProgressAsync(Arg.Is<ProgressData>(p => 
            p.Level == 3 && p.Accuracy == 90.0 && p.Sessions == 1));
    }

    [Fact]
    public async Task SaveSessionAsync_WhenExceptionThrown_DoesNotThrow()
    {
        // Arrange
        var session = new GameSession { NBackLevel = 3, AudioCorrect = 9, AudioIncorrect = 1, VisualCorrect = 0, VisualIncorrect = 0 }; // 90% accuracy
        _mockLocalStorage.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory)
            .Returns(Task.FromException<List<GameSession>?>(new Exception("Storage error")));

        // Act & Assert - Should not throw
        await _gameStorageService.SaveSessionAsync(session);
    }

    [Fact]
    public async Task IsBackendAvailableAsync_WhenApiServiceReturnsTrue_ReturnsTrue()
    {
        // Arrange
        _mockApiService.IsAvailableAsync().Returns(true);

        // Act
        var result = await _gameStorageService.IsBackendAvailableAsync();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsBackendAvailableAsync_WhenApiServiceReturnsFalse_ReturnsFalse()
    {
        // Arrange
        _mockApiService.IsAvailableAsync().Returns(false);

        // Act
        var result = await _gameStorageService.IsBackendAvailableAsync();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsBackendAvailableAsync_WhenExceptionThrown_ReturnsFalse()
    {
        // Arrange
        _mockApiService.IsAvailableAsync().Returns(Task.FromException<bool>(new Exception("Network error")));

        // Act
        var result = await _gameStorageService.IsBackendAvailableAsync();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task SyncWithBackendAsync_WhenBackendNotAvailable_DoesNothing()
    {
        // Arrange
        _mockApiService.IsAvailableAsync().Returns(false);

        // Act
        await _gameStorageService.SyncWithBackendAsync();

        // Assert
        await _mockApiService.DidNotReceive().GetSettingsAsync();
        await _mockApiService.DidNotReceive().GetProgressAsync();
    }

    [Fact]
    public async Task SyncWithBackendAsync_WhenBackendAvailable_SyncsSettingsAndProgress()
    {
        // Arrange
        var backendSettings = new GameSettings { NBackLevel = 4 };
        var backendProgress = new ProgressData { Level = 4, Accuracy = 0.95 };
        
        _mockApiService.IsAvailableAsync().Returns(true);
        _mockApiService.GetSettingsAsync().Returns(backendSettings);
        _mockApiService.GetProgressAsync().Returns(backendProgress);

        // Act
        await _gameStorageService.SyncWithBackendAsync();

        // Assert
        await _mockLocalStorage.Received(1).SetItemAsync(StorageKeys.GameSettings, backendSettings);
        await _mockLocalStorage.Received(1).SetItemAsync(StorageKeys.UserProgress, backendProgress);
    }

    [Fact]
    public async Task SyncWithBackendAsync_WhenExceptionThrown_DoesNotThrow()
    {
        // Arrange
        _mockApiService.IsAvailableAsync().Returns(Task.FromException<bool>(new Exception("Network error")));

        // Act & Assert - Should not throw
        await _gameStorageService.SyncWithBackendAsync();
    }
}