using Study.LabWork1.Shared.Abstractions;
using Study.LabWork1.Features.Task1;
using System;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1()
    {
        Console.WriteLine("=== Задание 1. HSL пиксель (Вариант 4) ===\n");

        var hsl1 = new HslPixel(210, 50, 60);
        var hsl2 = new HslPixel(120, 80, 40);
        var hsl3 = new HslPixel(210, 50, 60);

        Console.WriteLine($"hsl1: {hsl1}");
        Console.WriteLine($"hsl2: {hsl2}");
        Console.WriteLine($"hsl1 в RGB: ({hsl1.ToRgb().R}, {hsl1.ToRgb().G}, {hsl1.ToRgb().B})");
        Console.WriteLine($"hsl1 в HEX: {hsl1.ToHex()}\n");

        Console.WriteLine($"hsl1 + hsl2 = {hsl1 + hsl2}");
        Console.WriteLine($"hsl1 - hsl2 = {hsl1 - hsl2}");
        Console.WriteLine($"hsl1 * 2 = {hsl1 * 2}");
        Console.WriteLine($"hsl1 * hsl2 = {hsl1 * hsl2}");
        Console.WriteLine($"hsl1 / 2 = {hsl1 / 2}\n");

        Console.WriteLine($"hsl1 == hsl3: {hsl1 == hsl3}");
        Console.WriteLine($"hsl1 == hsl2: {hsl1 == hsl2}");
        Console.WriteLine($"hsl1 != hsl2: {hsl1 != hsl2}\n");

        var clamped = new HslPixel(500, 200, -50);
        Console.WriteLine($"Проверка ограничения значений (500, 200, -50): {clamped}");
    }

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2() => throw new NotImplementedException();

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3() => throw new NotImplementedException();
}
