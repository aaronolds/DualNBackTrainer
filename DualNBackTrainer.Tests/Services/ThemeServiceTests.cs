using DualNBackTrainer.Services;
using Microsoft.JSInterop;
using NSubstitute;
using Xunit;

namespace DualNBackTrainer.Tests.Services;

public class ThemeServiceTests
{
    private readonly IJSRuntime _mockJSRuntime;
    private readonly ThemeService _themeService;

    public ThemeServiceTests()
    {
        _mockJSRuntime = Substitute.For<IJSRuntime>();
        _themeService = new ThemeService(_mockJSRuntime);
    }

    [Fact]
    public void CurrentTheme_InitialValue_ReturnsLight()
    {
        // Act & Assert
        Assert.Equal("light", _themeService.CurrentTheme);
    }

    [Fact]
    public void GetAvailableThemes_ReturnsAllExpectedThemes()
    {
        // Act
        var themes = _themeService.GetAvailableThemes().ToList();

        // Assert
        Assert.Equal(4, themes.Count);
        Assert.Contains(themes, t => t.Key == "light" && t.DisplayName == "Light");
        Assert.Contains(themes, t => t.Key == "dark" && t.DisplayName == "Dark");
        Assert.Contains(themes, t => t.Key == "neon" && t.DisplayName == "Neon");
        Assert.Contains(themes, t => t.Key == "hotdog" && t.DisplayName == "Hot Dog Stand");
    }

    [Fact]
    public async Task GetThemeAsync_WhenNoStoredTheme_ReturnsDefaultLight()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string?>("localStorage.getItem", Arg.Any<object[]>())
            .Returns((string?)null);

        // Act
        var theme = await _themeService.GetThemeAsync();

        // Assert
        Assert.Equal("light", theme);
        Assert.Equal("light", _themeService.CurrentTheme);
    }

    [Fact]
    public async Task GetThemeAsync_WhenValidStoredTheme_ReturnsStoredTheme()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string?>("localStorage.getItem", Arg.Any<object[]>())
            .Returns("dark");

        // Act
        var theme = await _themeService.GetThemeAsync();

        // Assert
        Assert.Equal("dark", theme);
        Assert.Equal("dark", _themeService.CurrentTheme);
    }

    [Fact]
    public async Task GetThemeAsync_WhenInvalidStoredTheme_ReturnsDefaultLight()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string?>("localStorage.getItem", Arg.Any<object[]>())
            .Returns("invalid-theme");

        // Act
        var theme = await _themeService.GetThemeAsync();

        // Assert
        Assert.Equal("light", theme);
        Assert.Equal("light", _themeService.CurrentTheme);
    }

    [Fact]
    public async Task SetThemeAsync_WithValidTheme_UpdatesCurrentTheme()
    {
        // Act
        await _themeService.SetThemeAsync("dark");

        // Assert
        Assert.Equal("dark", _themeService.CurrentTheme);
    }

    [Fact]
    public async Task SetThemeAsync_WithValidTheme_CallsLocalStorageSetItem()
    {
        // Act
        await _themeService.SetThemeAsync("neon");

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("localStorage.setItem", Arg.Any<object[]>());
    }

    [Fact]
    public async Task SetThemeAsync_WithValidTheme_CallsApplyTheme()
    {
        // Act
        await _themeService.SetThemeAsync("hotdog");

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("applyTheme", Arg.Any<object[]>());
    }

    [Fact]
    public async Task SetThemeAsync_WithValidTheme_RaisesThemeChangedEvent()
    {
        // Arrange
        string? changedTheme = null;
        _themeService.ThemeChanged += theme => changedTheme = theme;

        // Act
        await _themeService.SetThemeAsync("dark");

        // Assert
        Assert.Equal("dark", changedTheme);
    }

    [Fact]
    public async Task SetThemeAsync_WithInvalidTheme_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _themeService.SetThemeAsync("invalid-theme"));
    }

    [Fact]
    public async Task SetThemeAsync_WithInvalidTheme_DoesNotUpdateCurrentTheme()
    {
        // Arrange
        var originalTheme = _themeService.CurrentTheme;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _themeService.SetThemeAsync("invalid-theme"));
        Assert.Equal(originalTheme, _themeService.CurrentTheme);
    }

    [Fact]
    public async Task SetThemeAsync_WithInvalidTheme_DoesNotRaiseThemeChangedEvent()
    {
        // Arrange
        bool eventRaised = false;
        _themeService.ThemeChanged += _ => eventRaised = true;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _themeService.SetThemeAsync("invalid-theme"));
        Assert.False(eventRaised);
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("neon")]
    [InlineData("hotdog")]
    public async Task SetThemeAsync_WithAllValidThemes_UpdatesCurrentTheme(string theme)
    {
        // Act
        await _themeService.SetThemeAsync(theme);

        // Assert
        Assert.Equal(theme, _themeService.CurrentTheme);
    }

    [Fact]
    public async Task GetThemeAsync_WhenJSRuntimeThrows_ReturnsDefaultLight()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeAsync<string?>("localStorage.getItem", Arg.Any<object[]>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act
        var theme = await _themeService.GetThemeAsync();

        // Assert
        Assert.Equal("light", theme);
        Assert.Equal("light", _themeService.CurrentTheme);
    }

    [Fact]
    public async Task SetThemeAsync_WhenJSRuntimeThrows_StillUpdatesCurrentTheme()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeVoidAsync("localStorage.setItem", Arg.Any<object[]>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act
        await _themeService.SetThemeAsync("dark");

        // Assert
        Assert.Equal("dark", _themeService.CurrentTheme);
    }
}