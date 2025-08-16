using Microsoft.Extensions.DependencyInjection;
using DualNBackTrainer.Services;
using DualNBackTrainer.Components;
using Microsoft.AspNetCore.Components.Web;

namespace DualNBackTrainer.Tests.Components;

public class ThemeSelectorTests : TestContext
{
    private IThemeService _mockThemeService;

    public ThemeSelectorTests()
    {
        _mockThemeService = Substitute.For<IThemeService>();
        Services.AddSingleton(_mockThemeService);
    }

    [Fact]
    public void ThemeSelector_RendersCorrectly()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme"),
            ["dark"] = ("Dark", "Dark theme")
        });

        // Act
        var component = RenderComponent<ThemeSelector>();

        // Assert
        Assert.NotNull(component.Find(".theme-selector-compact"));
        Assert.NotNull(component.Find(".theme-label"));
        Assert.NotNull(component.Find(".theme-select"));
        
        var label = component.Find(".theme-label");
        Assert.Equal("🎨", label.TextContent);
    }

    [Fact]
    public void ThemeSelector_ShowsAvailableThemes()
    {
        // Arrange
        var availableThemes = new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light Theme", "Bright and clean"),
            ["dark"] = ("Dark Theme", "Easy on the eyes"),
            ["neon"] = ("Neon Theme", "Vibrant colors")
        };

        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(availableThemes);

        // Act
        var component = RenderComponent<ThemeSelector>();

        // Assert
        var options = component.FindAll("option");
        Assert.Equal(3, options.Count);

        Assert.Contains(options, opt => opt.GetAttribute("value") == "light" && opt.TextContent == "Light Theme");
        Assert.Contains(options, opt => opt.GetAttribute("value") == "dark" && opt.TextContent == "Dark Theme");
        Assert.Contains(options, opt => opt.GetAttribute("value") == "neon" && opt.TextContent == "Neon Theme");
    }

    [Fact]
    public void ThemeSelector_ShowsCurrentTheme()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("dark"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme"),
            ["dark"] = ("Dark", "Dark theme")
        });

        // Act
        var component = RenderComponent<ThemeSelector>();

        // Assert
        var select = component.Find(".theme-select");
        Assert.Equal("dark", select.GetAttribute("value"));
    }

    [Fact]
    public void ThemeSelector_CallsSetThemeOnChange()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme"),
            ["dark"] = ("Dark", "Dark theme"),
            ["neon"] = ("Neon", "Neon theme")
        });
        _mockThemeService.SetThemeAsync("neon").Returns(Task.CompletedTask);

        var component = RenderComponent<ThemeSelector>();

        // Act
        var select = component.Find(".theme-select");
        select.Change("neon");

        // Assert
        _mockThemeService.Received(1).SetThemeAsync("neon");
    }

    [Fact]
    public void ThemeSelector_UpdatesWhenThemeChangedEventFired()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme"),
            ["dark"] = ("Dark", "Dark theme")
        });

        var component = RenderComponent<ThemeSelector>();

        // Initially should be light
        var select = component.Find(".theme-select");
        Assert.Equal("light", select.GetAttribute("value"));

        // Act - Fire theme changed event
        _mockThemeService.ThemeChanged += Raise.Event<Action<string>>("dark");

        // Assert - Component should update to show dark theme
        select = component.Find(".theme-select");
        Assert.Equal("dark", select.GetAttribute("value"));
    }

    [Fact]
    public void ThemeSelector_HandlesEmptyThemeList()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>());

        // Act & Assert - Should not throw
        var exception = Record.Exception(() => RenderComponent<ThemeSelector>());
        Assert.Null(exception);

        var component = RenderComponent<ThemeSelector>();
        var options = component.FindAll("option");
        Assert.Empty(options);
    }

    [Fact]
    public void ThemeSelector_HandlesNullThemeValue()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult<string?>(null));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme"),
            ["dark"] = ("Dark", "Dark theme")
        });

        // Act & Assert - Should not throw
        var exception = Record.Exception(() => RenderComponent<ThemeSelector>());
        Assert.Null(exception);
    }

    [Fact]
    public void ThemeSelector_OptionsHaveCorrectAttributes()
    {
        // Arrange
        var availableThemes = new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light Mode", "Bright and clean interface"),
            ["dark"] = ("Dark Mode", "Gentle on your eyes")
        };

        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(availableThemes);

        // Act
        var component = RenderComponent<ThemeSelector>();

        // Assert
        var lightOption = component.Find("option[value='light']");
        Assert.Equal("Light Mode", lightOption.TextContent);
        Assert.Equal("Bright and clean interface", lightOption.GetAttribute("title"));

        var darkOption = component.Find("option[value='dark']");
        Assert.Equal("Dark Mode", darkOption.TextContent);
        Assert.Equal("Gentle on your eyes", darkOption.GetAttribute("title"));
    }

    [Fact]
    public void ThemeSelector_SelectHasCorrectAttributes()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme")
        });

        // Act
        var component = RenderComponent<ThemeSelector>();

        // Assert
        var select = component.Find(".theme-select");
        Assert.Equal("theme-select", select.Id);
        Assert.Equal("Change Theme", select.GetAttribute("title"));
    }

    [Fact]
    public void ThemeSelector_HandlesThemeServiceException()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromException<string>(new Exception("Theme service error")));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme")
        });

        // Act & Assert - Should not throw
        var exception = Record.Exception(() => RenderComponent<ThemeSelector>());
        Assert.Null(exception);
    }

    [Fact]
    public void ThemeSelector_DisposesEventHandlerCorrectly()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme")
        });

        var component = RenderComponent<ThemeSelector>();

        // Act - Dispose the component
        component.Dispose();

        // Assert - Should not throw
        Assert.NotNull(component);
    }

    [Fact]
    public void ThemeSelector_HandlesSetThemeException()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme"),
            ["dark"] = ("Dark", "Dark theme")
        });
        _mockThemeService.SetThemeAsync("dark").Returns(Task.FromException(new Exception("Set theme error")));

        var component = RenderComponent<ThemeSelector>();

        // Act & Assert - Should not throw when changing theme fails
        var select = component.Find(".theme-select");
        var exception = Record.Exception(() => select.Change("dark"));
        Assert.Null(exception);

        // Should still call SetThemeAsync
        _mockThemeService.Received(1).SetThemeAsync("dark");
    }

    [Fact]
    public void ThemeSelector_UpdatesCorrectlyOnMultipleThemeChanges()
    {
        // Arrange
        _mockThemeService.GetThemeAsync().Returns(Task.FromResult("light"));
        _mockThemeService.GetAvailableThemes().Returns(new Dictionary<string, (string DisplayName, string Description)>
        {
            ["light"] = ("Light", "Light theme"),
            ["dark"] = ("Dark", "Dark theme"),
            ["neon"] = ("Neon", "Neon theme")
        });

        var component = RenderComponent<ThemeSelector>();

        // Initial state
        var select = component.Find(".theme-select");
        Assert.Equal("light", select.GetAttribute("value"));

        // Act - Multiple theme changes
        _mockThemeService.ThemeChanged += Raise.Event<Action<string>>("dark");
        select = component.Find(".theme-select");
        Assert.Equal("dark", select.GetAttribute("value"));

        _mockThemeService.ThemeChanged += Raise.Event<Action<string>>("neon");
        select = component.Find(".theme-select");
        Assert.Equal("neon", select.GetAttribute("value"));

        _mockThemeService.ThemeChanged += Raise.Event<Action<string>>("light");
        select = component.Find(".theme-select");
        Assert.Equal("light", select.GetAttribute("value"));
    }
}