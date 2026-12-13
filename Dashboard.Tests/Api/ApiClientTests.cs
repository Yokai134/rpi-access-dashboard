using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http.Json;
using Dashboard.Core.Abstractions;
using Dashboard.Infrastructure.Api;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Moq.Protected;

namespace Dashboard.Tests.Api;

/// <summary>
/// Тесты для HTTP-клиента (ApiClient).
/// </summary>
public class ApiClientTests
{
    /// <summary>
    /// Проверяем, что метод RequestAccessAsync отправляет POST-запрос с правильным URL и токеном.
    /// </summary>
    [Fact]
    public async Task RequestAccessAsync_SendsPostRequestWithToken()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent("{}")
        };

        // Настраиваем фейковый обработчик, чтобы он вернул 200 OK
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        var httpClient = new HttpClient(handlerMock.Object);
        var settings = new ApiSettings { SensorsBaseUrl = "https://localhost:7001" };
        var logger = new Mock<ILogger<ApiClient>>();
        var client = new ApiClient(httpClient, settings, logger.Object);

        var userId = Guid.NewGuid();
        var deviceId = Guid.NewGuid(); // ДОБАВЛЕНО: ID двери
        var token = "test-token";

        // Act
        var result = await client.RequestAccessAsync(userId, deviceId, token); // ИСПРАВЛЕНО: добавлен deviceId

        // Assert
        Assert.True(result);

        // Проверяем, что запрос был отправлен с правильным токеном
        handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.Headers.Authorization!.Scheme == "Bearer" &&
                req.Headers.Authorization.Parameter == token),
            ItExpr.IsAny<CancellationToken>());
    }
}