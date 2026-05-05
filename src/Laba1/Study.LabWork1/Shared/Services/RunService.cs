using Study.LabWork1.Shared.Abstractions;
using Study.LabWork1.Features.Task3;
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
    /// Задание 2
    /// </summary>
    public void RunTask2() => throw new NotImplementedException();

    /// <summary>
    /// Задание 3. Дерево
    /// </summary>
    public void RunTask3()
    {
        Console.WriteLine("\n=== Задание 3. Реализация дерева ===\n");

        var root = new TreeNode<string>("Корень");

        var child1 = new TreeNode<string>("Потомок 1");
        var child2 = new TreeNode<string>("Потомок 2");
        var child3 = new TreeNode<string>("Потомок 3");

        root.AddChild(child1);
        root.AddChild(child2);
        root.AddChild(child3);

        var grandChild1 = new TreeNode<string>("Внук 1.1");
        var grandChild2 = new TreeNode<string>("Внук 1.2");
        child1.AddChild(grandChild1);
        child1.AddChild(grandChild2);

        var grandChild3 = new TreeNode<string>("Внук 2.1");
        child2.AddChild(grandChild3);

        Console.WriteLine("Структура дерева:");
        root.PrintTree();

        Console.WriteLine($"\nЗначение корня: {root.Value}");
        Console.WriteLine($"Количество потомков корня: {root.Children.Count}");
        Console.WriteLine($"Первый потомок: {child1.Value}, у него {child1.Children.Count} внуков");
    }
}
