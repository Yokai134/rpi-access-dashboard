using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Core.Abstractions;

/// <summary>
/// Настройки для подключения к другим микросервисам.
/// </summary>
public interface IApiSettings
{
    /// <summary>Базовый URL сервиса Sensors.</summary>
    string SensorsBaseUrl { get; }

    /// <summary>Базовый URL сервиса Actuator.</summary>
    string ActuatorBaseUrl { get; }
}
