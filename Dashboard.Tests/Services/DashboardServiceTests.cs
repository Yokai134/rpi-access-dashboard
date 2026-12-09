using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dashboard.Core.Abstractions;
using Dashboard.Core.Models;
using Dashboard.Core.Services;
using Microsoft.Extensions.Caching.Memory;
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
    private readonly IMemoryCache _cache;
    private readonly DashboardService _service;

    public DashboardServiceTests()
    {
        _mockApiClient = new Mock<IApiClient>();
        _mockDeviceService = new Mock<IDeviceService>();
        _mockAuthService = new Mock<IAuthService>();
        _cache = new MemoryCache(new MemoryCacheOptions());

        // Передаем все три зависимости, как в реальном конструкторе
        _service = new DashboardService(_mockApiClient.Object, _mockDeviceService.Object, _mockAuthService.Object);
    }

    /// <summary>
    /// Проверяем, что GetHistoryAsync всегда запрашивает свежие данные из API.
    /// </summary>
    [Fact]
    public async Task GetHistoryAsync_AlwaysCallsApi()
    {
        // Arrange
        var testEvents = new List<AccessEventDto> { new() { Id = Guid.NewGuid() } };
        _mockApiClient.Setup(x => x.GetEventsAsync(It.IsAny<CancellationToken>()))
                      .ReturnsAsync(testEvents);

        // Act
        await _service.GetHistoryAsync();
        await _service.GetHistoryAsync();

        // Assert
        // Так как кэша нет, API должен быть вызван 2 раза
        _mockApiClient.Verify(x => x.GetEventsAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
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
}