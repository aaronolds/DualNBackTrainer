using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using DualNBackTrainer.Services;
using DualNBackTrainer.Models;
using DualNBackTrainer.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace DualNBackTrainer.Tests.Components;

public class ProfileTests : TestContext
{
    private IUserService _mockUserService;
    private IJSRuntime _mockJSRuntime;

    public ProfileTests()
    {
        _mockUserService = Substitute.For<IUserService>();
        _mockJSRuntime = Substitute.For<IJSRuntime>();
        
        Services.AddSingleton(_mockUserService);
        Services.AddSingleton(_mockJSRuntime);
    }

    [Fact]
    public void Profile_ShowsLoginFormWhenNotLoggedIn()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));

        // Act
        var component = RenderComponent<Profile>();

        // Assert
        Assert.NotNull(component.Find(".auth-container"));
        Assert.NotNull(component.Find("h1"));
        Assert.Equal("Login", component.Find("h1").TextContent);
        
        // Should show login form fields
        Assert.NotNull(component.Find("input[type='email']"));
        Assert.NotNull(component.Find("input[type='password']"));
        Assert.NotNull(component.Find("button:contains('Login')"));
        
        // Should not show profile content
        Assert.Empty(component.FindAll(".profile-container .profile-header"));
    }

    [Fact]
    public void Profile_ShowsRegisterFormWhenSwitchingToRegister()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));

        var component = RenderComponent<Profile>();

        // Act - Click "Create one" link to switch to register mode
        var createAccountButton = component.Find("button:contains('Create one')");
        createAccountButton.Click();

        // Assert
        Assert.Equal("Create Account", component.Find("h1").TextContent);
        
        // Should show additional registration fields
        Assert.NotNull(component.Find("input#regUsername"));
        Assert.NotNull(component.Find("input#regFirstName"));
        Assert.NotNull(component.Find("input#regLastName"));
        Assert.NotNull(component.Find("button:contains('Register')"));
        
        // Should show "Already have an account?" link
        Assert.NotNull(component.Find("button:contains('Login')"));
    }

    [Fact]
    public void Profile_ShowsUserProfileWhenLoggedIn()
    {
        // Arrange
        var testUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = "testuser",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            HighestLevel = 5,
            BestAccuracy = 0.87,
            TotalGamesPlayed = 25,
            TotalScore = 1250
        };

        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(true));
        _mockUserService.GetCurrentUserAsync().Returns(Task.FromResult<User?>(testUser));

        // Act
        var component = RenderComponent<Profile>();

        // Assert
        Assert.NotNull(component.Find(".profile-header"));
        Assert.Equal("John Doe's Profile", component.Find(".profile-header h1").TextContent);
        
        // Check profile form fields are populated
        var usernameInput = component.Find("input#username");
        Assert.Equal("testuser", usernameInput.GetAttribute("value"));
        
        var emailInput = component.Find("input#email");
        Assert.Equal("john@example.com", emailInput.GetAttribute("value"));
        
        var firstNameInput = component.Find("input#firstName");
        Assert.Equal("John", firstNameInput.GetAttribute("value"));
        
        var lastNameInput = component.Find("input#lastName");
        Assert.Equal("Doe", lastNameInput.GetAttribute("value"));
        
        // Should not show auth container
        Assert.Empty(component.FindAll(".auth-container"));
    }

    [Fact]
    public void Profile_ShowsGameStatistics()
    {
        // Arrange
        var testUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = "testuser",
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@example.com",
            HighestLevel = 7,
            BestAccuracy = 0.92,
            TotalGamesPlayed = 50,
            TotalScore = 2500
        };

        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(true));
        _mockUserService.GetCurrentUserAsync().Returns(Task.FromResult<User?>(testUser));

        // Act
        var component = RenderComponent<Profile>();

        // Assert
        var statCards = component.FindAll(".stat-card");
        Assert.Equal(4, statCards.Count);

        // Check individual stat cards
        Assert.Contains(statCards, card => card.TextContent.Contains("7") && card.TextContent.Contains("Highest Level"));
        Assert.Contains(statCards, card => card.TextContent.Contains("92.0%") && card.TextContent.Contains("Best Accuracy"));
        Assert.Contains(statCards, card => card.TextContent.Contains("50") && card.TextContent.Contains("Games Played"));
        Assert.Contains(statCards, card => card.TextContent.Contains("2500") && card.TextContent.Contains("Total Score"));
    }

    [Fact]
    public void Profile_ShowsUserInitialsWhenNoProfilePicture()
    {
        // Arrange
        var testUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = "testuser",
            FirstName = "Alice",
            LastName = "Brown",
            Email = "alice@example.com"
        };

        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(true));
        _mockUserService.GetCurrentUserAsync().Returns(Task.FromResult<User?>(testUser));

        // Act
        var component = RenderComponent<Profile>();

        // Assert
        var profileInitials = component.Find(".profile-initials");
        Assert.NotNull(profileInitials);
        Assert.Equal("AB", profileInitials.TextContent);
        
        // Should not show profile image
        Assert.Empty(component.FindAll(".profile-avatar img"));
    }

    [Fact]
    public void Profile_ShowsProfilePictureWhenAvailable()
    {
        // Arrange
        var testUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = "testuser",
            FirstName = "Bob",
            LastName = "Wilson",
            Email = "bob@example.com",
            ProfilePicture = "https://example.com/bob.jpg"
        };

        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(true));
        _mockUserService.GetCurrentUserAsync().Returns(Task.FromResult<User?>(testUser));

        // Act
        var component = RenderComponent<Profile>();

        // Assert
        var profileImg = component.Find(".profile-avatar img");
        Assert.NotNull(profileImg);
        Assert.Equal("https://example.com/bob.jpg", profileImg.GetAttribute("src"));
        Assert.Equal("Profile Picture", profileImg.GetAttribute("alt"));
        
        // Should not show profile initials
        Assert.Empty(component.FindAll(".profile-initials"));
    }

    [Fact]
    public void Profile_LoginWithValidCredentials()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));
        _mockUserService.LoginAsync("test@example.com", "password123").Returns(Task.FromResult(true));

        var component = RenderComponent<Profile>();

        // Act
        var emailInput = component.Find("input[type='email']");
        var passwordInput = component.Find("input[type='password']");
        var loginButton = component.Find("button:contains('Login')");

        emailInput.Change("test@example.com");
        passwordInput.Change("password123");
        loginButton.Click();

        // Assert
        _mockUserService.Received(1).LoginAsync("test@example.com", "password123");
    }

    [Fact]
    public void Profile_LoginWithInvalidCredentials()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));
        _mockUserService.LoginAsync("wrong@example.com", "wrongpass").Returns(Task.FromResult(false));

        var component = RenderComponent<Profile>();

        // Act
        var emailInput = component.Find("input[type='email']");
        var passwordInput = component.Find("input[type='password']");
        var loginButton = component.Find("button:contains('Login')");

        emailInput.Change("wrong@example.com");
        passwordInput.Change("wrongpass");
        loginButton.Click();

        // Assert
        _mockUserService.Received(1).LoginAsync("wrong@example.com", "wrongpass");
        
        // Should show error message
        var errorAlert = component.Find(".alert-danger");
        Assert.NotNull(errorAlert);
        Assert.Equal("Invalid email or password.", errorAlert.TextContent);
    }

    [Fact]
    public void Profile_ShowsErrorForEmptyLoginFields()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));

        var component = RenderComponent<Profile>();

        // Act - Click login without entering credentials
        var loginButton = component.Find("button:contains('Login')");
        loginButton.Click();

        // Assert
        var errorAlert = component.Find(".alert-danger");
        Assert.NotNull(errorAlert);
        Assert.Equal("Please enter both email and password.", errorAlert.TextContent);
        
        // Should not call LoginAsync
        _mockUserService.DidNotReceive().LoginAsync(Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public void Profile_RegisterWithValidData()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));
        _mockUserService.RegisterAsync(Arg.Any<User>()).Returns(Task.FromResult(true));

        var component = RenderComponent<Profile>();

        // Switch to register mode
        var createAccountButton = component.Find("button:contains('Create one')");
        createAccountButton.Click();

        // Act
        var usernameInput = component.Find("input#regUsername");
        var firstNameInput = component.Find("input#regFirstName");
        var lastNameInput = component.Find("input#regLastName");
        var emailInput = component.Find("input[type='email']");
        var passwordInput = component.Find("input[type='password']");
        var registerButton = component.Find("button:contains('Register')");

        usernameInput.Change("newuser");
        firstNameInput.Change("New");
        lastNameInput.Change("User");
        emailInput.Change("new@example.com");
        passwordInput.Change("newpass123");
        registerButton.Click();

        // Assert
        _mockUserService.Received(1).RegisterAsync(Arg.Is<User>(u => 
            u.Username == "newuser" && 
            u.FirstName == "New" && 
            u.LastName == "User" && 
            u.Email == "new@example.com" && 
            u.Password == "newpass123"));
    }

    [Fact]
    public void Profile_ShowsErrorForIncompleteRegistration()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));

        var component = RenderComponent<Profile>();

        // Switch to register mode
        var createAccountButton = component.Find("button:contains('Create one')");
        createAccountButton.Click();

        // Act - Click register without filling required fields
        var registerButton = component.Find("button:contains('Register')");
        registerButton.Click();

        // Assert
        var errorAlert = component.Find(".alert-danger");
        Assert.NotNull(errorAlert);
        Assert.Equal("Please fill in all required fields.", errorAlert.TextContent);
        
        // Should not call RegisterAsync
        _mockUserService.DidNotReceive().RegisterAsync(Arg.Any<User>());
    }

    [Fact]
    public void Profile_UpdateProfileCallsUserService()
    {
        // Arrange
        var testUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = "testuser",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com"
        };

        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(true));
        _mockUserService.GetCurrentUserAsync().Returns(Task.FromResult<User?>(testUser));
        _mockUserService.UpdateUserAsync(Arg.Any<User>()).Returns(Task.FromResult(true));

        var component = RenderComponent<Profile>();

        // Act
        var updateButton = component.Find("button:contains('Update Profile')");
        updateButton.Click();

        // Assert
        _mockUserService.Received(1).UpdateUserAsync(testUser);
    }

    [Fact]
    public void Profile_ShowsLoadingStatesDuringOperations()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));
        
        // Create a TaskCompletionSource to control when the async operation completes
        var loginTcs = new TaskCompletionSource<bool>();
        _mockUserService.LoginAsync(Arg.Any<string>(), Arg.Any<string>()).Returns(loginTcs.Task);

        var component = RenderComponent<Profile>();

        // Act
        var emailInput = component.Find("input[type='email']");
        var passwordInput = component.Find("input[type='password']");
        var loginButton = component.Find("button:contains('Login')");

        emailInput.Change("test@example.com");
        passwordInput.Change("password123");
        loginButton.Click();

        // Assert - Should show loading state
        Assert.True(loginButton.HasAttribute("disabled"));
        Assert.NotNull(component.Find(".spinner"));

        // Complete the async operation
        loginTcs.SetResult(true);
    }

    [Fact]
    public void Profile_LogoutCallsUserService()
    {
        // Arrange
        var testUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = "testuser",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com"
        };

        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(true));
        _mockUserService.GetCurrentUserAsync().Returns(Task.FromResult<User?>(testUser));
        _mockUserService.LogoutAsync().Returns(Task.CompletedTask);

        var component = RenderComponent<Profile>();

        // Act
        var logoutButton = component.Find("button:contains('Logout')");
        logoutButton.Click();

        // Assert
        _mockUserService.Received(1).LogoutAsync();
    }

    [Fact]
    public void Profile_HandlesUserServiceException()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromException<bool>(new Exception("Service error")));

        // Act & Assert - Should not throw
        var exception = Record.Exception(() => RenderComponent<Profile>());
        Assert.Null(exception);
    }

    [Fact]
    public void Profile_HandlesSwitchBetweenLoginAndRegister()
    {
        // Arrange
        _mockUserService.IsLoggedInAsync().Returns(Task.FromResult(false));

        var component = RenderComponent<Profile>();

        // Initially in login mode
        Assert.Equal("Login", component.Find("h1").TextContent);

        // Act - Switch to register
        var createAccountButton = component.Find("button:contains('Create one')");
        createAccountButton.Click();

        // Assert - Now in register mode
        Assert.Equal("Create Account", component.Find("h1").TextContent);

        // Act - Switch back to login
        var loginButton = component.Find("button:contains('Login')");
        loginButton.Click();

        // Assert - Back to login mode
        Assert.Equal("Login", component.Find("h1").TextContent);
    }
}