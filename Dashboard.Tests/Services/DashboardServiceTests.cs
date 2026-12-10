using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        // Передаем все три зависимости
        _service = new DashboardService(_mockApiClient.Object, _mockDeviceService.Object, _mockAuthService.Object);
    }

    /// <summary>
    /// Проверяем, что GetHistoryAsync передает userId в ApiClient.
    /// </summary>
    [Fact]
    public async Task GetHistoryAsync_PassesUserIdToApiClient()
    {
        // Arrange
        var testEvents = new List<AccessEventDto> { new() { Id = Guid.NewGuid() } };
        var userId = Guid.NewGuid();

        // Настраиваем мок: ApiClient должен вернуть события при вызове с userId
        _mockApiClient.Setup(x => x.GetEventsAsync(userId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(testEvents);

        // Act
        await _service.GetHistoryAsync(userId);

        // Assert
        // Проверяем, что ApiClient был вызван именно с этим userId
        _mockApiClient.Verify(x => x.GetEventsAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Проверяем, что запрос на доступ передает правильные данные в ApiClient.
    /// </summary>
    [Fact]
    public async Task RequestAccessAsync_CallsApiClientWithCorrectData()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = "test-token";

        _mockApiClient.Setup(x => x.RequestAccessAsync(userId, token, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(true);

        // Act
        var result = await _service.RequestAccessAsync(userId, token);

        // Assert
        Assert.True(result);
        _mockApiClient.Verify(x => x.RequestAccessAsync(userId, token, It.IsAny<CancellationToken>()), Times.Once);
    }
}}