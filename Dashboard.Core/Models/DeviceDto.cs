using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Core.Models;

/// <summary>
/// Упрощенная модель двери для отображения на сайте.
/// </summary>
public class DeviceDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsOpen { get; set; }
    public bool IsBroken { get; set; }
}
