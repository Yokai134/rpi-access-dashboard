using System;

namespace Dashboard.Core.Models;

/// <summary>
/// DTO двери для отображения на сайте.
/// </summary>
public class DeviceDto
{
    /// <summary>ID двери.</summary>
    public Guid Id { get; set; }

    /// <summary>Название двери.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Тип устройства (0 - Обычная, 1 - Серверная, 2 - Админская).</summary>
    public int Type { get; set; }

    /// <summary>Флаг открытости двери.</summary>
    public bool IsOpen { get; set; }

    /// <summary>Флаг неисправности двери.</summary>
    public bool IsBroken { get; set; }
}