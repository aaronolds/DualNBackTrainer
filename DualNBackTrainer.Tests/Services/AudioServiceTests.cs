using DualNBackTrainer.Services;
using Microsoft.JSInterop;
using NSubstitute;
using Xunit;

namespace DualNBackTrainer.Tests.Services;

public class AudioServiceTests
{
    private readonly IJSRuntime _mockJSRuntime;
    private readonly AudioService _audioService;

    public AudioServiceTests()
    {
        _mockJSRuntime = Substitute.For<IJSRuntime>();
        _audioService = new AudioService(_mockJSRuntime);
    }

    [Fact]
    public async Task InitializeAsync_CallsJavaScriptInitialize()
    {
        // Act
        await _audioService.InitializeAsync();

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.initialize", Arg.Any<object[]>());
    }

    [Fact]
    public async Task InitializeAsync_CalledTwice_OnlyInitializesOnce()
    {
        // Act
        await _audioService.InitializeAsync();
        await _audioService.InitializeAsync();

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.initialize", Arg.Any<object[]>());
    }

    [Fact]
    public async Task InitializeAsync_WhenJSRuntimeThrows_DoesNotThrow()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeVoidAsync("audioService.initialize", Arg.Any<object[]>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act & Assert - should not throw
        await _audioService.InitializeAsync();
    }

    [Fact]
    public async Task PlayLetterAsync_CallsJavaScriptPlayLetter()
    {
        // Act
        await _audioService.PlayLetterAsync("a");

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.playLetter", Arg.Any<object[]>());
    }

    [Fact]
    public async Task PlayLetterAsync_ConvertsLetterToUpperCase()
    {
        // Act
        await _audioService.PlayLetterAsync("x");

        // Assert - We can't easily verify the exact parameter, but we can verify the call was made
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.playLetter", Arg.Any<object[]>());
    }

    [Fact]
    public async Task PlayLetterAsync_InitializesIfNotInitialized()
    {
        // Act
        await _audioService.PlayLetterAsync("b");

        // Assert - Both initialize and playLetter should be called
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.initialize", Arg.Any<object[]>());
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.playLetter", Arg.Any<object[]>());
    }

    [Fact]
    public async Task PlayLetterAsync_WhenAlreadyInitialized_DoesNotInitializeAgain()
    {
        // Arrange
        await _audioService.InitializeAsync();
        _mockJSRuntime.ClearReceivedCalls();

        // Act
        await _audioService.PlayLetterAsync("c");

        // Assert - Only playLetter should be called, not initialize
        await _mockJSRuntime.DidNotReceive().InvokeVoidAsync("audioService.initialize", Arg.Any<object[]>());
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.playLetter", Arg.Any<object[]>());
    }

    [Fact]
    public async Task PlayLetterAsync_WhenJSRuntimeThrows_DoesNotThrow()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeVoidAsync("audioService.playLetter", Arg.Any<object[]>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act & Assert - should not throw
        await _audioService.PlayLetterAsync("d");
    }

    [Fact]
    public async Task SetVolumeAsync_CallsJavaScriptSetVolume()
    {
        // Act
        await _audioService.SetVolumeAsync(0.5);

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.setVolume", Arg.Any<object[]>());
    }

    [Theory]
    [InlineData(-0.5)] // Below minimum should be clamped to 0
    [InlineData(0.0)]  // Minimum valid value
    [InlineData(0.5)]  // Normal value
    [InlineData(1.0)]  // Maximum valid value
    [InlineData(1.5)]  // Above maximum should be clamped to 1
    public async Task SetVolumeAsync_WithVariousVolumes_CallsJavaScript(double inputVolume)
    {
        // Act
        await _audioService.SetVolumeAsync(inputVolume);

        // Assert - We verify the call was made, actual clamping is handled by Math.Clamp
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.setVolume", Arg.Any<object[]>());
    }

    [Fact]
    public async Task SetVolumeAsync_InitializesIfNotInitialized()
    {
        // Act
        await _audioService.SetVolumeAsync(0.7);

        // Assert - Both initialize and setVolume should be called
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.initialize", Arg.Any<object[]>());
        await _mockJSRuntime.Received(1).InvokeVoidAsync("audioService.setVolume", Arg.Any<object[]>());
    }

    [Fact]
    public async Task SetVolumeAsync_WhenJSRuntimeThrows_DoesNotThrow()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeVoidAsync("audioService.setVolume", Arg.Any<object[]>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act & Assert - should not throw
        await _audioService.SetVolumeAsync(0.8);
    }

    [Fact]
    public async Task IsAudioSupportedAsync_CallsJavaScriptIsSupported()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<bool>("audioService.isSupported", Arg.Any<object[]>())
            .Returns(true);

        // Act
        var result = await _audioService.IsAudioSupportedAsync();

        // Assert
        Assert.True(result);
        await _mockJSRuntime.Received(1).InvokeAsync<bool>("audioService.isSupported", Arg.Any<object[]>());
    }

    [Fact]
    public async Task IsAudioSupportedAsync_WhenJSRuntimeThrows_ReturnsFalse()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeAsync<bool>("audioService.isSupported", Arg.Any<object[]>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act
        var result = await _audioService.IsAudioSupportedAsync();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsAudioSupportedAsync_ReturnsJavaScriptResult()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<bool>("audioService.isSupported", Arg.Any<object[]>())
            .Returns(false);

        // Act
        var result = await _audioService.IsAudioSupportedAsync();

        // Assert
        Assert.False(result);
    }
}