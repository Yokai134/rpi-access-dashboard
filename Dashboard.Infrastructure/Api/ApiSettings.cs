using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dashboard.Core.Abstractions;

namespace Dashboard.Infrastructure.Api;

/// <summary>
/// Реализация настроек подключения к другим микросервисам.
/// </summary>
public class ApiSettings : IApiSettings
{
    /// <summary>Базовый URL сервиса Sensors.</summary>
    public string SensorsBaseUrl { get; set; } = "http://localhost:5001";

    /// <summary>Базовый URL сервиса Actuator.</summary>
    public string ActuatorBaseUrl { get; set; } = "http://localhost:5002";
}
