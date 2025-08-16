using Microsoft.JSInterop;
using NSubstitute;
using DualNBackTrainer.Services;
using DualNBackTrainer.Models;
using Xunit;

namespace DualNBackTrainer.IntegrationTests;

public class UserServiceIntegrationTests
{
    [Fact]
    public async Task UserRegistration_And_Login_Flow()
    {
        // Setup mock JSRuntime
        var mockJSRuntime = Substitute.For<IJSRuntime>();
        
        // Mock localStorage operations
        mockJSRuntime.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
            .Returns(ValueTask.FromResult<string>(null!));
            
        mockJSRuntime.InvokeVoidAsync("localStorage.setItem", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);
            
        mockJSRuntime.InvokeVoidAsync("localStorage.removeItem", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);

        var userService = new UserService(mockJSRuntime);

        // Test user registration
        var newUser = new User
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "password123",
            FirstName = "Test",
            LastName = "User"
        };

        var registered = await userService.RegisterAsync(newUser);
        Assert.True(registered);

        // Verify user is logged in after registration
        var isLoggedIn = await userService.IsLoggedInAsync();
        Assert.True(isLoggedIn);

        var currentUser = await userService.GetCurrentUserAsync();
        Assert.NotNull(currentUser);
        Assert.Equal("testuser", currentUser.Username);
        Assert.Equal("test@example.com", currentUser.Email);

        // Test logout
        await userService.LogoutAsync();
        var loggedOut = await userService.IsLoggedInAsync();
        Assert.False(loggedOut);

        // Test login
        var loginSuccess = await userService.LoginAsync("test@example.com", "password123");
        Assert.True(loginSuccess);

        var reLoggedInUser = await userService.GetCurrentUserAsync();
        Assert.NotNull(reLoggedInUser);
        Assert.Equal("testuser", reLoggedInUser.Username);
    }

    [Fact]
    public async Task UserProfile_Update_Flow()
    {
        var mockJSRuntime = Substitute.For<IJSRuntime>();
        
        mockJSRuntime.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
            .Returns(ValueTask.FromResult<string>(null!));
            
        mockJSRuntime.InvokeVoidAsync("localStorage.setItem", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);

        var userService = new UserService(mockJSRuntime);

        // Register user
        var user = new User
        {
            Username = "profileuser",
            Email = "profile@test.com",
            Password = "password123",
            FirstName = "Profile",
            LastName = "User",
            TotalGamesPlayed = 5,
            HighestLevel = 3,
            BestAccuracy = 85.0
        };

        await userService.RegisterAsync(user);

        // Update user profile
        var currentUser = await userService.GetCurrentUserAsync();
        Assert.NotNull(currentUser);

        currentUser.TotalGamesPlayed = 10;
        currentUser.HighestLevel = 4;
        currentUser.BestAccuracy = 90.0;
        currentUser.TotalScore = 5000;

        var updateSuccess = await userService.UpdateUserAsync(currentUser);
        Assert.True(updateSuccess);

        // Verify updates
        var updatedUser = await userService.GetCurrentUserAsync();
        Assert.NotNull(updatedUser);
        Assert.Equal(10, updatedUser.TotalGamesPlayed);
        Assert.Equal(4, updatedUser.HighestLevel);
        Assert.Equal(90.0, updatedUser.BestAccuracy);
        Assert.Equal(5000, updatedUser.TotalScore);
    }

    [Fact]
    public async Task ThemeService_Integration()
    {
        var mockJSRuntime = Substitute.For<IJSRuntime>();
        
        // Mock localStorage to return initial theme
        mockJSRuntime.InvokeAsync<string?>("localStorage.getItem", "dual-n-back-theme")
            .Returns(ValueTask.FromResult<string?>("dark"));
            
        mockJSRuntime.InvokeVoidAsync("localStorage.setItem", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);
            
        mockJSRuntime.InvokeVoidAsync("applyTheme", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);

        var themeService = new ThemeService(mockJSRuntime);

        // Test theme loading
        var currentTheme = await themeService.GetThemeAsync();
        Assert.Equal("dark", currentTheme);

        // Test available themes
        var availableThemes = themeService.GetAvailableThemes();
        Assert.NotEmpty(availableThemes);
        Assert.Contains(availableThemes, t => t.Key == "light");
        Assert.Contains(availableThemes, t => t.Key == "dark");
        Assert.Contains(availableThemes, t => t.Key == "neon");

        // Test theme change
        bool themeChangeEventFired = false;
        string? changedTheme = null;
        
        themeService.ThemeChanged += (theme) =>
        {
            themeChangeEventFired = true;
            changedTheme = theme;
        };

        await themeService.SetThemeAsync("neon");
        
        Assert.True(themeChangeEventFired);
        Assert.Equal("neon", changedTheme);
        Assert.Equal("neon", themeService.CurrentTheme);

        // Verify localStorage calls were made
        await mockJSRuntime.Received().InvokeVoidAsync("localStorage.setItem", "dual-n-back-theme", "neon");
        await mockJSRuntime.Received().InvokeVoidAsync("applyTheme", "neon");
    }

    [Fact]
    public async Task AudioService_Integration()
    {
        var mockJSRuntime = Substitute.For<IJSRuntime>();
        
        mockJSRuntime.InvokeVoidAsync("audioService.initialize", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);
        mockJSRuntime.InvokeVoidAsync("audioService.playLetter", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);
        mockJSRuntime.InvokeVoidAsync("audioService.setVolume", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);
        mockJSRuntime.InvokeAsync<bool>("audioService.isSupported")
            .Returns(ValueTask.FromResult(true));

        var audioService = new AudioService(mockJSRuntime);

        // Test audio support check
        var isSupported = await audioService.IsAudioSupportedAsync();
        Assert.True(isSupported);

        // Test audio playing
        await audioService.PlayLetterAsync("A");
        await mockJSRuntime.Received().InvokeVoidAsync("audioService.playLetter", "A");

        // Test volume setting
        await audioService.SetVolumeAsync(0.8);
        await mockJSRuntime.Received().InvokeVoidAsync("audioService.setVolume", 0.8);
    }

    [Fact]
    public async Task LocalStorageService_Integration()
    {
        var mockJSRuntime = Substitute.For<IJSRuntime>();
        
        // Setup mock to return JSON data
        var testData = new { Name = "Test", Value = 42 };
        var jsonData = System.Text.Json.JsonSerializer.Serialize(testData);
        
        mockJSRuntime.InvokeAsync<string>("localStorage.getItem", "test_key")
            .Returns(ValueTask.FromResult(jsonData));
            
        mockJSRuntime.InvokeVoidAsync("localStorage.setItem", Arg.Any<object[]>())
            .Returns(ValueTask.CompletedTask);

        var storageService = new LocalStorageService(mockJSRuntime);

        // Test storing data
        await storageService.SetItemAsync("test_key", testData);
        await mockJSRuntime.Received().InvokeVoidAsync("localStorage.setItem", "test_key", jsonData);

        // Test retrieving data
        var retrievedData = await storageService.GetItemAsync<dynamic>("test_key");
        Assert.NotNull(retrievedData);

        // Test removing data
        await storageService.RemoveItemAsync("test_key");
        await mockJSRuntime.Received().InvokeVoidAsync("localStorage.removeItem", "test_key");
    }

    [Fact]
    public async Task GameStorageService_Integration()
    {
        var mockStorageService = Substitute.For<IStorageService>();
        var mockApiService = Substitute.For<DualNBackTrainer.Services.Api.IApiService>();
        var gameStorageService = new GameStorageService(mockStorageService, mockApiService);

        // Test saving settings
        var settings = new GameSettings
        {
            NBackLevel = 3,
            SequenceLength = 20,
            AudioEnabled = true,
            VisualEnabled = true
        };

        await gameStorageService.SaveSettingsAsync(settings);
        await mockStorageService.Received().SetItemAsync(Arg.Any<string>(), settings);

        // Setup mock to return settings
        mockStorageService.GetItemAsync<GameSettings>(Arg.Any<string>())
            .Returns(Task.FromResult<GameSettings?>(settings));

        var retrievedSettings = await gameStorageService.LoadSettingsAsync();
        Assert.NotNull(retrievedSettings);
        Assert.Equal(3, retrievedSettings.NBackLevel);
        Assert.Equal(20, retrievedSettings.SequenceLength);
        Assert.True(retrievedSettings.AudioEnabled);
        Assert.True(retrievedSettings.VisualEnabled);
    }
}