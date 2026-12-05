using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace TaskApp;

public class TaskItem
{
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}

public partial class MainWindow : Window
{
    private readonly List<TaskItem> _tasks = new();
    private readonly TextBox _taskInput;
    private readonly StackPanel _tasksContainer;
    private readonly TextBlock _errorText;
    private readonly TextBlock _counterText;

    public MainWindow()
    {
        Title = "Менеджер завдань — Компоненти UserControl (ПР16)";
        Width = 600;
        Height = 480;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var rootGrid = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto, Auto, *, Auto, Auto"),
            Margin = new Thickness(20)
        };

        var header = new TextBlock
        {
            Text = "Менеджер завдань (UserControl)",
            FontSize = 20,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(0, 0, 0, 15)
        };
        Grid.SetRow(header, 0);

        var inputGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*, Auto"),
            Margin = new Thickness(0, 0, 0, 10)
        };
        Grid.SetRow(inputGrid, 1);

        _taskInput = new TextBox
        {
            PlaceholderText = "Введіть назву нового завдання...",
            VerticalContentAlignment = VerticalAlignment.Center,
            Height = 36,
            Margin = new Thickness(0, 0, 10, 0)
        };
        Grid.SetColumn(_taskInput, 0);

        var addButton = new Button
        {
            Content = "Додати",
            Height = 36,
            Padding = new Thickness(18, 0)
        };
        addButton.Click += OnAddClick;
        Grid.SetColumn(addButton, 1);

        inputGrid.Children.Add(_taskInput);
        inputGrid.Children.Add(addButton);

        // Контейнер для повторно використовуваних карток TaskItemControl
        _tasksContainer = new StackPanel();
        var scrollViewer = new ScrollViewer
        {
            Content = _tasksContainer,
            Margin = new Thickness(0, 5, 0, 10)
        };
        Grid.SetRow(scrollViewer, 2);

        _errorText = new TextBlock
        {
            Foreground = Brushes.Red,
            FontSize = 13,
            IsVisible = false,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(_errorText, 3);

        _counterText = new TextBlock
        {
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetRow(_counterText, 4);

        rootGrid.Children.Add(header);
        rootGrid.Children.Add(inputGrid);
        rootGrid.Children.Add(scrollViewer);
        rootGrid.Children.Add(_errorText);
        rootGrid.Children.Add(_counterText);

        Content = rootGrid;

        // Початкові два завдання для демонстрації двох екземплярів компонентів
        _tasks.Add(new TaskItem { Title = "Підготувати конспект", IsCompleted = false });
        _tasks.Add(new TaskItem { Title = "Зробити практичну", IsCompleted = false });
        RenderTasks();
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        string text = _taskInput.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            _errorText.Text = "Введіть назву завдання! Поле не може бути порожнім.";
            _errorText.IsVisible = true;
            return;
        }

        _errorText.IsVisible = false;
        _tasks.Add(new TaskItem { Title = text, IsCompleted = false });
        _taskInput.Text = string.Empty;
        RenderTasks();
    }

    // Повторне використання TaskItemControl для кожного елемента списку
    private void RenderTasks()
    {
        _tasksContainer.Children.Clear();

        foreach (var task in _tasks)
        {
            var itemControl = new TaskItemControl
            {
                TaskTitle = task.Title,
                IsCompleted = task.IsCompleted
            };

            // Підписка на подію зміни статусу в компоненті
            itemControl.StatusToggled += (_, _) =>
            {
                task.IsCompleted = itemControl.IsCompleted;
                UpdatePendingCounter();
            };

            // Підписка на подію видалення в компоненті
            itemControl.DeleteRequested += (_, _) =>
            {
                _tasks.Remove(task);
                RenderTasks();
            };

            _tasksContainer.Children.Add(itemControl);
        }

        UpdatePendingCounter();
    }

    private void UpdatePendingCounter()
    {
        int pending = _tasks.Count(t => !t.IsCompleted);
        _counterText.Text = $"Всього завдань: {_tasks.Count} | Невиконаних: {pending}";
    }
}
