using Microsoft.AspNetCore.Mvc;
using DualNBackTrainer.Server.Controllers;

namespace DualNBackTrainer.Server.Tests.Controllers;

public class StatisticsControllerTests
{
    private readonly StatisticsController _controller;

    public StatisticsControllerTests()
    {
        _controller = new StatisticsController();
    }

    [Fact]
    public void GetStatistics_ReturnsOkResult()
    {
        // Act
        var result = _controller.GetStatistics();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void GetStatistics_ReturnsExpectedStatisticsData()
    {
        // Act
        var result = _controller.GetStatistics() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var statisticsData = result.Value;
        var statisticsType = statisticsData.GetType();
        
        // Check if the returned object has expected properties
        Assert.NotNull(statisticsType.GetProperty("TotalSessions"));
        Assert.NotNull(statisticsType.GetProperty("BestAccuracy"));
        Assert.NotNull(statisticsType.GetProperty("AverageLevel"));
    }

    [Fact]
    public void GetStatistics_ReturnsCorrectStatusCode()
    {
        // Act
        var result = _controller.GetStatistics() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public void GetStatistics_ReturnsConsistentData()
    {
        // Act
        var result1 = _controller.GetStatistics() as OkObjectResult;
        var result2 = _controller.GetStatistics() as OkObjectResult;

        // Assert
        Assert.NotNull(result1);
        Assert.NotNull(result2);
        Assert.NotNull(result1.Value);
        Assert.NotNull(result2.Value);
        
        // Since this is a placeholder implementation, it should return the same data
        var data1 = result1.Value.ToString();
        var data2 = result2.Value.ToString();
        Assert.Equal(data1, data2);
    }

    [Fact]
    public void GetStatistics_HasTotalSessionsProperty()
    {
        // Act
        var result = _controller.GetStatistics() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var statisticsData = result.Value;
        var totalSessionsProperty = statisticsData.GetType().GetProperty("TotalSessions");
        
        Assert.NotNull(totalSessionsProperty);
        var totalSessionsValue = totalSessionsProperty.GetValue(statisticsData);
        Assert.NotNull(totalSessionsValue);
        Assert.IsType<int>(totalSessionsValue);
    }

    [Fact]
    public void GetStatistics_HasBestAccuracyProperty()
    {
        // Act
        var result = _controller.GetStatistics() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var statisticsData = result.Value;
        var bestAccuracyProperty = statisticsData.GetType().GetProperty("BestAccuracy");
        
        Assert.NotNull(bestAccuracyProperty);
        var bestAccuracyValue = bestAccuracyProperty.GetValue(statisticsData);
        Assert.NotNull(bestAccuracyValue);
        Assert.IsType<double>(bestAccuracyValue);
    }

    [Fact]
    public void GetStatistics_HasAverageLevelProperty()
    {
        // Act
        var result = _controller.GetStatistics() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var statisticsData = result.Value;
        var averageLevelProperty = statisticsData.GetType().GetProperty("AverageLevel");
        
        Assert.NotNull(averageLevelProperty);
        var averageLevelValue = averageLevelProperty.GetValue(statisticsData);
        Assert.NotNull(averageLevelValue);
        Assert.IsType<int>(averageLevelValue);
    }

    [Fact]
    public void GetStatistics_ReturnsValidStatisticsRange()
    {
        // Act
        var result = _controller.GetStatistics() as OkObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Value);
        
        var statisticsData = result.Value;
        var dataType = statisticsData.GetType();
        
        // Verify TotalSessions is non-negative
        var totalSessions = (int)dataType.GetProperty("TotalSessions")!.GetValue(statisticsData)!;
        Assert.True(totalSessions >= 0, "Total sessions should be non-negative");
        
        // Verify BestAccuracy is within valid range
        var bestAccuracy = (double)dataType.GetProperty("BestAccuracy")!.GetValue(statisticsData)!;
        Assert.True(bestAccuracy >= 0.0 && bestAccuracy <= 100.0, "Best accuracy should be between 0 and 100");
        
        // Verify AverageLevel is positive for valid data
        var averageLevel = (int)dataType.GetProperty("AverageLevel")!.GetValue(statisticsData)!;
        Assert.True(averageLevel > 0, "Average level should be positive");
    }

    [Fact]
    public void GetStatistics_MultipleCallsReturnSameResult()
    {
        // Act
        var result1 = _controller.GetStatistics() as OkObjectResult;
        var result2 = _controller.GetStatistics() as OkObjectResult;
        var result3 = _controller.GetStatistics() as OkObjectResult;

        // Assert
        Assert.NotNull(result1);
        Assert.NotNull(result2);
        Assert.NotNull(result3);
        
        // All should return the same status code
        Assert.Equal(result1.StatusCode, result2.StatusCode);
        Assert.Equal(result2.StatusCode, result3.StatusCode);
        
        // All should have non-null values
        Assert.NotNull(result1.Value);
        Assert.NotNull(result2.Value);
        Assert.NotNull(result3.Value);
    }
}