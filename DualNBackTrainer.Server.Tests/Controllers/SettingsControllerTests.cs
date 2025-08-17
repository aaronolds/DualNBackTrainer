using Microsoft.AspNetCore.Mvc;
using DualNBackTrainer.Server.Controllers;
using DualNBackTrainer.Server.Tests.Helpers;
using DualNBackTrainer.Server.Data;
using DualNBackTrainer.Server.Repositories;

namespace DualNBackTrainer.Server.Tests.Controllers;

public class SettingsControllerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly IUserRepository _userRepository;
    private readonly IUserSettingsRepository _settingsRepository;
    private readonly SettingsController _controller;

    public SettingsControllerTests()
    {
        (_context, _userRepository, _settingsRepository) = TestDbHelper.CreateTestRepositories();
        _controller = new SettingsController(_settingsRepository, _userRepository);
        
        // Seed test data
        TestDbHelper.SeedTestDataAsync(_context).Wait();
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GetSettings_ReturnsOkResult()
    {
        // Act
        var result = await _controller.GetSettings();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetSettings_ReturnsExpectedSettingsData()
    {
        // Act
        var result = await _controller.GetSettings() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var settingsData = result.Value as SettingsDto;
        Assert.NotNull(settingsData);
        Assert.Equal(2, settingsData.NBackLevel);
        Assert.Equal(20, settingsData.SequenceLength);
        Assert.True(settingsData.AudioEnabled);
        Assert.True(settingsData.VisualEnabled);
        Assert.False(settingsData.SpatialEnabled);
    }

    [Fact]
    public async Task GetSettings_ReturnsCorrectStatusCode()
    {
        // Act
        var result = await _controller.GetSettings() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public async Task SaveSettings_WithValidData_ReturnsOkResult()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 3,
            SequenceLength = 25,
            AudioEnabled = true,
            VisualEnabled = false,
            SpatialEnabled = true
        };

        // Act
        var result = await _controller.SaveSettings(settingsDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task SaveSettings_WithValidData_ReturnsSuccessResponse()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 2,
            SequenceLength = 20,
            AudioEnabled = true,
            VisualEnabled = true,
            SpatialEnabled = false
        };

        // Act
        var result = await _controller.SaveSettings(settingsDto) as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var responseData = result.Value;
        var responseType = responseData.GetType();
        var successProperty = responseType.GetProperty("Success");
        
        Assert.NotNull(successProperty);
        var successValue = successProperty.GetValue(responseData);
        Assert.NotNull(successValue);
        Assert.True((bool)successValue);
    }

    [Fact]
    public async Task SaveSettings_PersistsToDatabase()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 5,
            SequenceLength = 30,
            AudioEnabled = false,
            VisualEnabled = true,
            SpatialEnabled = true
        };

        // Act
        await _controller.SaveSettings(settingsDto);

        // Assert - Verify settings were saved to database
        var savedSettings = await _settingsRepository.GetByUserIdAsync(1);
        Assert.NotNull(savedSettings);
        Assert.Equal(5, savedSettings.NBackLevel);
        Assert.Equal(30, savedSettings.SequenceLength);
        Assert.False(savedSettings.AudioEnabled);
        Assert.True(savedSettings.VisualEnabled);
        Assert.True(savedSettings.SpatialEnabled);
    }

    [Fact]
    public async Task SaveSettings_WithNonExistentUser_ReturnsNotFound()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 3,
            SequenceLength = 25,
            AudioEnabled = true,
            VisualEnabled = false,
            SpatialEnabled = false
        };

        // Act
        var result = await _controller.SaveSettings(settingsDto, 999); // Non-existent user

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetSettings_WithNonExistentUser_ReturnsDefaults()
    {
        // Act
        var result = await _controller.GetSettings(999) as OkObjectResult; // Non-existent user

        // Assert
        Assert.NotNull(result);
        var settingsData = result.Value as SettingsDto;
        Assert.NotNull(settingsData);
        Assert.Equal(2, settingsData.NBackLevel); // Default values
        Assert.Equal(20, settingsData.SequenceLength);
        Assert.True(settingsData.AudioEnabled);
        Assert.True(settingsData.VisualEnabled);
        Assert.False(settingsData.SpatialEnabled);
    }

    [Fact]
    public async Task SaveSettings_UpdatesExistingSettings()
    {
        // Arrange - First save some settings
        var initialSettings = new SettingsDto
        {
            NBackLevel = 2,
            SequenceLength = 20,
            AudioEnabled = true,
            VisualEnabled = true,
            SpatialEnabled = false
        };
        await _controller.SaveSettings(initialSettings);

        // Act - Update with new settings
        var updatedSettings = new SettingsDto
        {
            NBackLevel = 4,
            SequenceLength = 40,
            AudioEnabled = false,
            VisualEnabled = false,
            SpatialEnabled = true
        };
        var result = await _controller.SaveSettings(updatedSettings);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        
        // Verify updated settings in database
        var savedSettings = await _settingsRepository.GetByUserIdAsync(1);
        Assert.NotNull(savedSettings);
        Assert.Equal(4, savedSettings.NBackLevel);
        Assert.Equal(40, savedSettings.SequenceLength);
        Assert.False(savedSettings.AudioEnabled);
        Assert.False(savedSettings.VisualEnabled);
        Assert.True(savedSettings.SpatialEnabled);
    }
}