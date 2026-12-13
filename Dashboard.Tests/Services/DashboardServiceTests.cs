using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;
using Dashboard.Core.Services;
using Moq;
using Xunit;

namespace Dashboard.Tests.Services;

/// <summary>
/// Тесты для главного сервиса дашборда (DashboardService).
/// </summary>
public class DashboardServiceTests
{
    private readonly Mock<IApiClient> _mockApiClient;
    private readonly Mock<IDeviceService> _mockDeviceService;
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly DashboardService _service;

    public DashboardServiceTests()
    {
        _mockApiClient = new Mock<IApiClient>();
        _mockDeviceService = new Mock<IDeviceService>();
        _mockAuthService = new Mock<IAuthService>();
        _service = new DashboardService(_mockApiClient.Object, _mockDeviceService.Object, _mockAuthService.Object);
    }

    /// <summary>
    /// Проверяем, что GetHistoryAsync передаёт userId, token, dateFrom и granted в ApiClient.
    /// </summary>
    [Fact]
    public async Task GetHistoryAsync_PassesAllParametersToApiClient()
    {
        // Arrange
        var testEvents = new List<AccessEventDto> { new() { Id = Guid.NewGuid() } };
        var userId = Guid.NewGuid();
        var token = "test-token";
        var dateFrom = new DateTime(2026, 12, 1);
        var granted = true;

        _mockApiClient.Setup(x => x.GetEventsAsync(userId, token, dateFrom, granted, It.IsAny<CancellationToken>()))
            .ReturnsAsync(testEvents);

        // Act
        await _service.GetHistoryAsync(userId, token, dateFrom, granted);

        // Assert
        _mockApiClient.Verify(x => x.GetEventsAsync(userId, token, dateFrom, granted, It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Проверяем, что OpenDoorAsync передаёт userId, deviceId и token в ApiClient.
    /// </summary>
    [Fact]
    public async Task OpenDoorAsync_CallsApiClientWithCorrectData()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();
        var token = "test-token";

        _mockApiClient.Setup(x => x.RequestAccessAsync(userId, deviceId, token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.OpenDoorAsync(userId, deviceId, token);

        // Assert
        Assert.True(result);
        _mockApiClient.Verify(x => x.RequestAccessAsync(userId, deviceId, token, It.IsAny<CancellationToken>()), Times.Once);
    }
}