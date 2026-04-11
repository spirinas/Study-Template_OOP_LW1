using Study.LabWork1.Shared.Abstractions;
using Study.LabWork1.Features.Task2;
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
    public void RunTask1() => throw new NotImplementedException();

    /// <summary>
    /// Задание 2. Паттерн Фасад
    /// </summary>
    public void RunTask2()
    {
        Console.WriteLine("\n=== Задание 2. Паттерн Фасад (Оформление заказа) ===\n");

        var facade = new OrderFacade();

        var order1 = new Order
        {
            Id = 1,
            CustomerName = "Иван Петров",
            Products = new System.Collections.Generic.List<string> { "Ноутбук", "Мышь" },
            TotalPrice = 55000
        };

        var order2 = new Order
        {
            Id = 2,
            CustomerName = "Мария Сидорова",
            Products = new System.Collections.Generic.List<string> { "Телефон", "Чехол" },
            TotalPrice = 30000
        };

        facade.PlaceOrder(order1);
        facade.PlaceOrder(order2);
    }

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3() => throw new NotImplementedException();
}
