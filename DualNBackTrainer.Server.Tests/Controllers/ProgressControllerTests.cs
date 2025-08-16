using Microsoft.AspNetCore.Mvc;
using DualNBackTrainer.Server.Controllers;

namespace DualNBackTrainer.Server.Tests.Controllers;

public class ProgressControllerTests
{
    private readonly ProgressController _controller;

    public ProgressControllerTests()
    {
        _controller = new ProgressController();
    }

    [Fact]
    public void GetProgress_ReturnsOkResult()
    {
        // Act
        var result = _controller.GetProgress();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void GetProgress_ReturnsExpectedProgressData()
    {
        // Act
        var result = _controller.GetProgress() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var progressData = result.Value;
        var progressType = progressData.GetType();
        
        // Check if the returned object has expected properties
        Assert.NotNull(progressType.GetProperty("Level"));
        Assert.NotNull(progressType.GetProperty("Accuracy"));
        Assert.NotNull(progressType.GetProperty("Sessions"));
    }

    [Fact]
    public void GetProgress_ReturnsCorrectStatusCode()
    {
        // Act
        var result = _controller.GetProgress() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public void SaveProgress_WithValidData_ReturnsOkResult()
    {
        // Arrange
        var progressDto = new ProgressDto
        {
            Level = 3,
            Accuracy = 92.5,
            Sessions = 15
        };

        // Act
        var result = _controller.SaveProgress(progressDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveProgress_WithValidData_ReturnsSuccessResponse()
    {
        // Arrange
        var progressDto = new ProgressDto
        {
            Level = 2,
            Accuracy = 87.5,
            Sessions = 10
        };

        // Act
        var result = _controller.SaveProgress(progressDto) as OkObjectResult;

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
    public void SaveProgress_WithNullData_HandlesGracefully()
    {
        // Act
        var result = _controller.SaveProgress(null!);

        // Assert
        // Should still return Ok since controller doesn't validate null input
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveProgress_WithNegativeLevel_AcceptsInput()
    {
        // Arrange
        var progressDto = new ProgressDto
        {
            Level = -1,
            Accuracy = 50.0,
            Sessions = 5
        };

        // Act
        var result = _controller.SaveProgress(progressDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveProgress_WithZeroAccuracy_AcceptsInput()
    {
        // Arrange
        var progressDto = new ProgressDto
        {
            Level = 1,
            Accuracy = 0.0,
            Sessions = 1
        };

        // Act
        var result = _controller.SaveProgress(progressDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveProgress_WithHighAccuracy_AcceptsInput()
    {
        // Arrange
        var progressDto = new ProgressDto
        {
            Level = 5,
            Accuracy = 100.0,
            Sessions = 25
        };

        // Act
        var result = _controller.SaveProgress(progressDto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void SaveProgress_ReturnsCorrectStatusCode()
    {
        // Arrange
        var progressDto = new ProgressDto
        {
            Level = 2,
            Accuracy = 85.0,
            Sessions = 8
        };

        // Act
        var result = _controller.SaveProgress(progressDto) as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}