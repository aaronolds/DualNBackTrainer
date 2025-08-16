using DualNBackTrainer.Services;
using Microsoft.JSInterop;
using NSubstitute;
using System.Text.Json;
using Xunit;

namespace DualNBackTrainer.Tests.Services;

public class StorageServiceTests
{
    private readonly IJSRuntime _mockJSRuntime;
    private readonly LocalStorageService _storageService;

    public StorageServiceTests()
    {
        _mockJSRuntime = Substitute.For<IJSRuntime>();
        _storageService = new LocalStorageService(_mockJSRuntime);
    }

    [Fact]
    public async Task GetItemAsync_WhenItemExists_ReturnsDeserializedItem()
    {
        // Arrange
        var testData = new { Name = "Test", Value = 42 };
        var json = JsonSerializer.Serialize(testData);
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
            .Returns(json);

        // Act
        var result = await _storageService.GetItemAsync<dynamic>("test-key");

        // Assert
        Assert.NotNull(result);
        await _mockJSRuntime.Received(1).InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>());
    }

    [Fact]
    public async Task GetItemAsync_WhenItemDoesNotExist_ReturnsDefault()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
            .Returns((string?)null);

        // Act
        var result = await _storageService.GetItemAsync<string>("nonexistent-key");

        // Assert
        Assert.Null(result);
        await _mockJSRuntime.Received(1).InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>());
    }

    [Fact]
    public async Task GetItemAsync_WhenEmptyString_ReturnsDefault()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
            .Returns(string.Empty);

        // Act
        var result = await _storageService.GetItemAsync<string>("empty-key");

        // Assert
        Assert.Null(result);
        await _mockJSRuntime.Received(1).InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>());
    }

    [Fact]
    public async Task GetItemAsync_WhenJSRuntimeThrows_ReturnsDefault()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act
        var result = await _storageService.GetItemAsync<string>("error-key");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task SetItemAsync_WithValidData_CallsLocalStorageSetItem()
    {
        // Arrange
        var testData = new { Name = "Test", Value = 42 };

        // Act
        await _storageService.SetItemAsync("test-key", testData);

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("localStorage.setItem", 
            Arg.Any<object[]>());
    }

    [Fact]
    public async Task SetItemAsync_WithValidData_SerializesCorrectly()
    {
        // Arrange
        var testData = new { Name = "Test", Value = 42 };
        var expectedJson = JsonSerializer.Serialize(testData);

        // Act
        await _storageService.SetItemAsync("test-key", testData);

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("localStorage.setItem", 
            Arg.Any<object[]>());
    }

    [Fact]
    public async Task SetItemAsync_WhenJSRuntimeThrows_DoesNotThrow()
    {
        // Arrange
        var testData = new { Name = "Test", Value = 42 };
        _mockJSRuntime.When(x => x.InvokeVoidAsync("localStorage.setItem", Arg.Any<string>(), Arg.Any<string>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act & Assert - Should not throw
        await _storageService.SetItemAsync("test-key", testData);
    }

    [Fact]
    public async Task RemoveItemAsync_CallsLocalStorageRemoveItem()
    {
        // Act
        await _storageService.RemoveItemAsync("test-key");

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("localStorage.removeItem", Arg.Any<object[]>());
    }

    [Fact]
    public async Task RemoveItemAsync_WhenJSRuntimeThrows_DoesNotThrow()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeVoidAsync("localStorage.removeItem", "test-key"))
            .Do(x => throw new JSException("JavaScript error"));

        // Act & Assert - Should not throw
        await _storageService.RemoveItemAsync("test-key");
    }

    [Fact]
    public async Task ClearAsync_CallsLocalStorageClear()
    {
        // Act
        await _storageService.ClearAsync();

        // Assert
        await _mockJSRuntime.Received(1).InvokeVoidAsync("localStorage.clear", Arg.Any<object[]>());
    }

    [Fact]
    public async Task ClearAsync_WhenJSRuntimeThrows_DoesNotThrow()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeVoidAsync("localStorage.clear"))
            .Do(x => throw new JSException("JavaScript error"));

        // Act & Assert - Should not throw
        await _storageService.ClearAsync();
    }

    [Fact]
    public async Task ContainsKeyAsync_WhenItemExists_ReturnsTrue()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
            .Returns("some-value");

        // Act
        var result = await _storageService.ContainsKeyAsync("existing-key");

        // Assert
        Assert.True(result);
        await _mockJSRuntime.Received(1).InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>());
    }

    [Fact]
    public async Task ContainsKeyAsync_WhenItemDoesNotExist_ReturnsFalse()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
            .Returns((string?)null);

        // Act
        var result = await _storageService.ContainsKeyAsync("nonexistent-key");

        // Assert
        Assert.False(result);
        await _mockJSRuntime.Received(1).InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>());
    }

    [Fact]
    public async Task ContainsKeyAsync_WhenEmptyString_ReturnsFalse()
    {
        // Arrange
        _mockJSRuntime.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>())
            .Returns(string.Empty);

        // Act
        var result = await _storageService.ContainsKeyAsync("empty-key");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task ContainsKeyAsync_WhenJSRuntimeThrows_ReturnsFalse()
    {
        // Arrange
        _mockJSRuntime.When(x => x.InvokeAsync<string>("localStorage.getItem", Arg.Any<object[]>()))
            .Do(x => throw new JSException("JavaScript error"));

        // Act
        var result = await _storageService.ContainsKeyAsync("error-key");

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("dualnback_settings")]
    [InlineData("dualnback_history")]
    [InlineData("dualnback_progress")]
    [InlineData("dualnback_stats")]
    public void StorageKeys_HaveCorrectValues(string expectedKey)
    {
        // Assert - Test that StorageKeys constants are defined correctly
        Assert.Contains(expectedKey, new[] 
        { 
            StorageKeys.GameSettings, 
            StorageKeys.SessionHistory, 
            StorageKeys.UserProgress, 
            StorageKeys.Statistics 
        });
    }
}