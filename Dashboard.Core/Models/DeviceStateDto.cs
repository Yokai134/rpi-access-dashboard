using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Core.Models;

/// <summary>
/// DTO для отображения состояния двери на сайте.
/// </summary>
public class DeviceStateDto
{
    /// <summary>
    /// Флаг, указывающий, открыта ли дверь в данный момент.
    /// </summary>
    public bool IsOpen { get; set; }

    /// <summary>
    /// Флаг, указывающий, сломана ли дверь.
    /// </summary>
    public bool IsBroken { get; set; }
}
