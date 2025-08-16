using DualNBackTrainer.Models;
using DualNBackTrainer.Services;
using NSubstitute;
using Xunit;

namespace DualNBackTrainer.Tests.Services;

public class GameServiceTests : IDisposable
{
    private readonly IAudioService _mockAudioService;
    private readonly IGameStorageService _mockStorageService;
    private readonly GameService _gameService;

    public GameServiceTests()
    {
        _mockAudioService = Substitute.For<IAudioService>();
        _mockStorageService = Substitute.For<IGameStorageService>();
        
        // Set up default mock returns
        _mockStorageService.LoadSettingsAsync().Returns(new GameSettings());
        _mockStorageService.LoadSessionHistoryAsync().Returns(new List<GameSession>());
        _mockStorageService.IsBackendAvailableAsync().Returns(false);
        
        _gameService = new GameService(_mockAudioService, _mockStorageService);
    }

    public void Dispose()
    {
        _gameService?.Dispose();
    }

    [Fact]
    public void State_InitialValue_HasCorrectDefaults()
    {
        // Assert
        Assert.NotNull(_gameService.State);
        Assert.Equal(GamePhase.NotStarted, _gameService.State.Phase);
        Assert.NotNull(_gameService.State.Settings);
        Assert.NotNull(_gameService.State.SessionHistory);
        Assert.Equal(0, _gameService.State.CurrentStimulusIndex);
    }

    [Fact]
    public async Task InitializeAsync_CallsAudioServiceInitialize()
    {
        // Act
        await _gameService.InitializeAsync();

        // Assert
        await _mockAudioService.Received(1).InitializeAsync();
    }

    [Fact]
    public async Task InitializeAsync_CallsStorageServiceLoadSettings()
    {
        // Act
        await _gameService.InitializeAsync();

        // Assert
        await _mockStorageService.Received(1).LoadSettingsAsync();
    }

    [Fact]
    public async Task InitializeAsync_RaisesStateChangedEvent()
    {
        // Arrange
        bool eventRaised = false;
        _gameService.StateChanged += _ => eventRaised = true;

        // Act
        await _gameService.InitializeAsync();

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public async Task StartGameAsync_SetsPhaseToPlaying()
    {
        // Arrange
        await _gameService.InitializeAsync();

        // Act
        await _gameService.StartGameAsync();

        // Assert
        Assert.Equal(GamePhase.Playing, _gameService.State.Phase);
    }

    [Fact]
    public async Task StartGameAsync_CreatesNewCurrentSession()
    {
        // Arrange
        await _gameService.InitializeAsync();

        // Act
        await _gameService.StartGameAsync();

        // Assert
        Assert.NotNull(_gameService.State.CurrentSession);
        Assert.True(_gameService.State.CurrentSession.StartTime > DateTime.MinValue);
        Assert.Equal(_gameService.State.Settings.NBackLevel, _gameService.State.CurrentSession.NBackLevel);
    }

    [Fact]
    public async Task StartGameAsync_ResetsCurrentStimulusIndex()
    {
        // Arrange
        await _gameService.InitializeAsync();
        _gameService.State.CurrentStimulusIndex = 5; // Set to non-zero value

        // Act
        await _gameService.StartGameAsync();

        // Assert
        Assert.Equal(1, _gameService.State.CurrentStimulusIndex);
    }

    [Fact]
    public async Task StartGameAsync_RaisesStateChangedEvent()
    {
        // Arrange
        await _gameService.InitializeAsync();
        bool eventRaised = false;
        _gameService.StateChanged += _ => eventRaised = true;

        // Act
        await _gameService.StartGameAsync();

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public async Task PauseGameAsync_WhenPlaying_SetsPhaseTopaused()
    {
        // Arrange
        await _gameService.InitializeAsync();
        await _gameService.StartGameAsync();

        // Act
        await _gameService.PauseGameAsync();

        // Assert
        Assert.Equal(GamePhase.Paused, _gameService.State.Phase);
    }

    [Fact]
    public async Task PauseGameAsync_WhenPlaying_RaisesStateChangedEvent()
    {
        // Arrange
        await _gameService.InitializeAsync();
        await _gameService.StartGameAsync();
        bool eventRaised = false;
        _gameService.StateChanged += _ => eventRaised = true;

        // Act
        await _gameService.PauseGameAsync();

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public async Task PauseGameAsync_WhenNotPlaying_DoesNotChangePhase()
    {
        // Arrange
        await _gameService.InitializeAsync();
        var originalPhase = _gameService.State.Phase;

        // Act
        await _gameService.PauseGameAsync();

        // Assert
        Assert.Equal(originalPhase, _gameService.State.Phase);
    }

    [Fact]
    public async Task ResumeGameAsync_WhenPaused_SetsPhaseToPlaying()
    {
        // Arrange
        await _gameService.InitializeAsync();
        await _gameService.StartGameAsync();
        await _gameService.PauseGameAsync();

        // Act
        await _gameService.ResumeGameAsync();

        // Assert
        Assert.Equal(GamePhase.Playing, _gameService.State.Phase);
    }

    [Fact]
    public async Task ResumeGameAsync_WhenPaused_RaisesStateChangedEvent()
    {
        // Arrange
        await _gameService.InitializeAsync();
        await _gameService.StartGameAsync();
        await _gameService.PauseGameAsync();
        bool eventRaised = false;
        _gameService.StateChanged += _ => eventRaised = true;

        // Act
        await _gameService.ResumeGameAsync();

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public async Task StopGameAsync_SetsPhaseToFinished()
    {
        // Arrange
        await _gameService.InitializeAsync();
        await _gameService.StartGameAsync();

        // Act
        await _gameService.StopGameAsync();

        // Assert
        Assert.Equal(GamePhase.Finished, _gameService.State.Phase);
    }

    [Fact]
    public async Task StopGameAsync_SetsSessionEndTime()
    {
        // Arrange
        await _gameService.InitializeAsync();
        await _gameService.StartGameAsync();

        // Act
        await _gameService.StopGameAsync();

        // Assert
        Assert.NotNull(_gameService.State.CurrentSession.EndTime);
        Assert.True(_gameService.State.CurrentSession.EndTime > _gameService.State.CurrentSession.StartTime);
    }

    [Fact]
    public async Task StopGameAsync_AddsSessionToHistory()
    {
        // Arrange
        await _gameService.InitializeAsync();
        await _gameService.StartGameAsync();
        var initialHistoryCount = _gameService.State.SessionHistory.Count;

        // Act
        await _gameService.StopGameAsync();

        // Assert
        Assert.Equal(initialHistoryCount + 1, _gameService.State.SessionHistory.Count);
        Assert.Contains(_gameService.State.CurrentSession, _gameService.State.SessionHistory);
    }

    [Fact]
    public async Task StopGameAsync_CallsSaveSession()
    {
        // Arrange
        await _gameService.InitializeAsync();
        await _gameService.StartGameAsync();

        // Act
        await _gameService.StopGameAsync();

        // Assert
        await _mockStorageService.Received(1).SaveSessionAsync(Arg.Any<GameSession>());
    }

    [Fact]
    public async Task OnAudioResponseAsync_WhenNotPlaying_DoesNothing()
    {
        // Arrange
        await _gameService.InitializeAsync();
        // State is NotStarted, not Playing

        // Act
        await _gameService.OnAudioResponseAsync();

        // Assert - No exceptions should be thrown, and no state changes
        Assert.Equal(GamePhase.NotStarted, _gameService.State.Phase);
    }

    [Fact]
    public async Task OnVisualResponseAsync_WhenNotPlaying_DoesNothing()
    {
        // Arrange
        await _gameService.InitializeAsync();
        // State is NotStarted, not Playing

        // Act
        await _gameService.OnVisualResponseAsync();

        // Assert - No exceptions should be thrown, and no state changes
        Assert.Equal(GamePhase.NotStarted, _gameService.State.Phase);
    }

    [Fact]
    public async Task SaveProgressAsync_CallsStorageServiceSaveSettings()
    {
        // Act
        await _gameService.SaveProgressAsync();

        // Assert
        await _mockStorageService.Received(1).SaveSettingsAsync(Arg.Any<GameSettings>());
    }

    [Fact]
    public async Task LoadProgressAsync_CallsStorageServiceLoadSettings()
    {
        // Act
        await _gameService.LoadProgressAsync();

        // Assert
        await _mockStorageService.Received(1).LoadSettingsAsync();
    }

    [Fact]
    public async Task LoadProgressAsync_CallsStorageServiceLoadSessionHistory()
    {
        // Act
        await _gameService.LoadProgressAsync();

        // Assert
        await _mockStorageService.Received(1).LoadSessionHistoryAsync();
    }

    [Fact]
    public void DefaultGameSettings_AreSet()
    {
        // Assert
        var settings = _gameService.State.Settings;
        Assert.Equal(2, settings.NBackLevel);
        Assert.Equal(20, settings.SequenceLength);
        Assert.Equal(500, settings.StimulusDisplayTime);
        Assert.Equal(2500, settings.InterStimulusInterval);
        Assert.True(settings.AudioEnabled);
        Assert.True(settings.VisualEnabled);
        Assert.Equal(0.7, settings.AudioVolume);
        Assert.True(settings.ShowFeedback);
        Assert.Equal(80, settings.MinAccuracyToAdvance);
        Assert.Equal(3, settings.ConsecutiveSessionsToAdvance);
    }

    [Fact]
    public void GameService_ImplementsIDisposable()
    {
        // Assert
        Assert.IsAssignableFrom<IDisposable>(_gameService);
    }

    [Fact]
    public void GameService_CanBeDisposed()
    {
        // Act & Assert - Should not throw
        _gameService.Dispose();
    }
}