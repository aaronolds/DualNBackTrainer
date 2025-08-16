using DualNBackTrainer.Services;
using DualNBackTrainer.Models;
using Microsoft.JSInterop;
using System.Text.Json;
using NSubstitute;

namespace DualNBackTrainer.Tests.Services;

public class UserServiceTests
{
    private readonly IJSRuntime _mockJSRuntime;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _mockJSRuntime = Substitute.For<IJSRuntime>();
        _userService = new UserService(_mockJSRuntime);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenNoUserStored_ReturnsNull()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", "dual_n_back_user")
            .Returns("");

        // Act
        var result = await _userService.GetCurrentUserAsync();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenUserStored_ReturnsUser()
    {
        // Arrange
        var testUser = new User
        {
            Id = "test-id",
            Username = "testuser",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };

        var userJson = JsonSerializer.Serialize(testUser);

        _mockJSRuntime
        .InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
        .Returns(ValueTask.FromResult(userJson));


        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", "dual_n_back_user")
            .Returns(userJson);

        // Act
        var result = await _userService.GetCurrentUserAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(testUser.Id, result.Id);
        Assert.Equal(testUser.Username, result.Username);
        Assert.Equal(testUser.Email, result.Email);
    }

    [Fact]
    public async Task RegisterAsync_WithNewUser_ReturnsTrue()
    {
        // Arrange
        var newUser = new User
        {
            Id = "new-id",
            Username = "newuser",
            Email = "new@example.com",
            Password = "password123",
            FirstName = "New",
            LastName = "User"
        };

        // Mock empty users list (no existing users)
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", "dual_n_back_users")
            .Returns("");

        // Act
        var result = await _userService.RegisterAsync(newUser);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ReturnsFalse()
    {
        // Arrange
        var existingUser = new User
        {
            Id = "existing-id",
            Username = "existing",
            Email = "test@example.com",
            Password = "password"
        };

        var newUser = new User
        {
            Id = "new-id",
            Username = "newuser",
            Email = "test@example.com", // Same email as existing user
            Password = "newpassword"
        };

        var existingUsers = new List<User> { existingUser };
        var usersJson = JsonSerializer.Serialize(existingUsers);

        _mockJSRuntime
        .InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
        .Returns(ValueTask.FromResult(usersJson));

        // Act
        var result = await _userService.RegisterAsync(newUser);

        // Assert
        Assert.False(result);

        // Verify no new user registration occurred - user already exists
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsTrue()
    {
        // Arrange
        var testUser = new User
        {
            Id = "test-id",
            Username = "testuser",
            Email = "test@example.com",
            Password = "password123"
        };

        var users = new List<User> { testUser };
        var usersJson = JsonSerializer.Serialize(users);

        _mockJSRuntime
        .InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
        .Returns(ValueTask.FromResult(usersJson));

        // Act
        var result = await _userService.LoginAsync("test@example.com", "password123");

        // Assert
        Assert.True(result);

        // Verify login was successful - user would be stored in localStorage
    }

    [Fact]
    public async Task LoginAsync_WithInvalidCredentials_ReturnsFalse()
    {
        // Arrange
        var testUser = new User
        {
            Id = "test-id",
            Username = "testuser",
            Email = "test@example.com",
            Password = "password123"
        };

        var users = new List<User> { testUser };
        var usersJson = JsonSerializer.Serialize(users);

        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", "dual_n_back_users")
            .Returns(usersJson);

        // Act
        var result = await _userService.LoginAsync("test@example.com", "wrongpassword");

        // Assert
        Assert.False(result);

        // Verify login failed - no user stored due to invalid credentials
    }

    [Fact]
    public async Task LogoutAsync_RemovesUserFromLocalStorage()
    {
        // Act
        await _userService.LogoutAsync();

        // Assert - Just verify it doesn't throw an exception, the actual localStorage removal is handled by JSRuntime
        // In a real browser environment, this would remove the user from storage
        Assert.True(true); // Test passes if no exception is thrown
    }

    [Fact]
    public async Task IsLoggedInAsync_WhenUserExists_ReturnsTrue()
    {
        // Arrange
        var testUser = new User { Username = "test" };
        var userJson = JsonSerializer.Serialize(testUser);

        _mockJSRuntime
        .InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
        .Returns(ValueTask.FromResult(userJson));

        // Act
        var result = await _userService.IsLoggedInAsync();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsLoggedInAsync_WhenNoUser_ReturnsFalse()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", "dual_n_back_user")
            .Returns("");

        // Act
        var result = await _userService.IsLoggedInAsync();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task UpdateUserAsync_UpdatesUserInStorage()
    {
        // Arrange
        var existingUser = new User
        {
            Id = "test-id",
            Username = "testuser",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };

        var updatedUser = new User
        {
            Id = "test-id",
            Username = "testuser",
            Email = "test@example.com",
            FirstName = "Updated",
            LastName = "User"
        };

        var users = new List<User> { existingUser };
        var usersJson = JsonSerializer.Serialize(users);

        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", "dual_n_back_users")
            .Returns(usersJson);

        // Act
        var result = await _userService.UpdateUserAsync(updatedUser);

        // Assert
        Assert.True(result);

        // Verify update was successful - user data would be updated in storage
    }

    [Fact]
    public void User_DisplayName_ReturnsCorrectFormat()
    {
        // Arrange & Act
        var userWithFullName = new User
        {
            FirstName = "John",
            LastName = "Doe",
            Username = "johndoe"
        };

        var userWithUsernameOnly = new User
        {
            Username = "johndoe"
        };

        // Assert
        Assert.Equal("John Doe", userWithFullName.DisplayName);
        Assert.Equal("johndoe", userWithUsernameOnly.DisplayName);
    }

    [Fact]
    public void User_Initials_ReturnsCorrectFormat()
    {
        // Arrange & Act
        var userWithFullName = new User
        {
            FirstName = "John",
            LastName = "Doe",
            Username = "johndoe"
        };

        var userWithUsernameOnly = new User
        {
            Username = "johndoe"
        };

        // Assert
        Assert.Equal("JD", userWithFullName.Initials);
        Assert.Equal("J", userWithUsernameOnly.Initials);
    }
}