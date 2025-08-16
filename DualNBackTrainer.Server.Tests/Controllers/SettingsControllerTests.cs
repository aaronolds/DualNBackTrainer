using Microsoft.AspNetCore.Mvc;
using DualNBackTrainer.Server.Controllers;

namespace DualNBackTrainer.Server.Tests.Controllers;

public class SettingsControllerTests
{
    private readonly SettingsController _controller;

    public SettingsControllerTests()
    {
        _controller = new SettingsController();
    }

    [Fact]
    public void GetSettings_ReturnsOkResult()
    {
        // Act
        var result = _controller.GetSettings();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void GetSettings_ReturnsExpectedSettingsData()
    {
        // Act
        var result = _controller.GetSettings() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var settingsData = result.Value;
        var settingsType = settingsData.GetType();
        
        // Check if the returned object has expected properties
        Assert.NotNull(settingsType.GetProperty("NBackLevel"));
        Assert.NotNull(settingsType.GetProperty("SequenceLength"));
        Assert.NotNull(settingsType.GetProperty("AudioEnabled"));
        Assert.NotNull(settingsType.GetProperty("VisualEnabled"));
    }

    [Fact]
    public void GetSettings_ReturnsCorrectStatusCode()
    {
        // Act
        var result = _controller.GetSettings() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public void SaveSettings_WithValidData_ReturnsOkResult()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 3,
            SequenceLength = 25,
            AudioEnabled = true,
            VisualEnabled = false
        };

        // Act
        var result = _controller.SaveSettings(settingsDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveSettings_WithValidData_ReturnsSuccessResponse()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 2,
            SequenceLength = 20,
            AudioEnabled = true,
            VisualEnabled = true
        };

        // Act
        var result = _controller.SaveSettings(settingsDto) as OkObjectResult;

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
    public void SaveSettings_WithNullData_HandlesGracefully()
    {
        // Act
        var result = _controller.SaveSettings(null!);

        // Assert
        // Should still return Ok since controller doesn't validate null input
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveSettings_WithMinimumNBackLevel_AcceptsInput()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 1,
            SequenceLength = 10,
            AudioEnabled = false,
            VisualEnabled = true
        };

        // Act
        var result = _controller.SaveSettings(settingsDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveSettings_WithMaximumNBackLevel_AcceptsInput()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 10,
            SequenceLength = 50,
            AudioEnabled = true,
            VisualEnabled = true
        };

        // Act
        var result = _controller.SaveSettings(settingsDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveSettings_WithBothModalitiesDisabled_AcceptsInput()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 2,
            SequenceLength = 15,
            AudioEnabled = false,
            VisualEnabled = false
        };

        // Act
        var result = _controller.SaveSettings(settingsDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveSettings_WithShortSequence_AcceptsInput()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 1,
            SequenceLength = 5,
            AudioEnabled = true,
            VisualEnabled = false
        };

        // Act
        var result = _controller.SaveSettings(settingsDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveSettings_WithLongSequence_AcceptsInput()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 4,
            SequenceLength = 100,
            AudioEnabled = true,
            VisualEnabled = true
        };

        // Act
        var result = _controller.SaveSettings(settingsDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveSettings_ReturnsCorrectStatusCode()
    {
        // Arrange
        var settingsDto = new SettingsDto
        {
            NBackLevel = 3,
            SequenceLength = 30,
            AudioEnabled = true,
            VisualEnabled = false
        };

        // Act
        var result = _controller.SaveSettings(settingsDto) as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}