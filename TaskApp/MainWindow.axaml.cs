using System.Collections.ObjectModel;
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
    public override string ToString() => IsCompleted ? $"[✓] {Title} (Виконано)" : $"[ ] {Title}";
}

public partial class MainWindow : Window
{
    private readonly ObservableCollection<TaskItem> _tasks = new();
    private readonly TextBox _taskInput;
    private readonly ListBox _tasksListBox;
    private readonly TextBlock _errorText;
    private readonly TextBlock _counterText;

    public MainWindow()
    {
        Title = "Менеджер завдань (C# / Avalonia UI)";
        Width = 520;
        Height = 460;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var rootGrid = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto, Auto, *, Auto, Auto"),
            Margin = new Thickness(20)
        };

        var header = new TextBlock
        {
            Text = "Менеджер завдань",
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
            Watermark = "Введіть назву нового завдання...",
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

        _tasksListBox = new ListBox
        {
            ItemsSource = _tasks,
            Margin = new Thickness(0, 5, 0, 10),
            BorderThickness = new Thickness(1),
            BorderBrush = Brushes.Gray
        };
        Grid.SetRow(_tasksListBox, 2);

        _errorText = new TextBlock
        {
            Foreground = Brushes.Red,
            FontSize = 13,
            IsVisible = false,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(_errorText, 3);

        var bottomGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*, Auto, Auto")
        };
        Grid.SetRow(bottomGrid, 4);

        _counterText = new TextBlock
        {
            Text = "Невиконаних завдань: 0",
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetColumn(_counterText, 0);

        var toggleButton = new Button
        {
            Content = "Виконано / Скасувати",
            Margin = new Thickness(0, 0, 10, 0)
        };
        toggleButton.Click += OnToggleDoneClick;
        Grid.SetColumn(toggleButton, 1);

        var deleteButton = new Button
        {
            Content = "Видалити"
        };
        deleteButton.Click += OnDeleteClick;
        Grid.SetColumn(deleteButton, 2);

        bottomGrid.Children.Add(_counterText);
        bottomGrid.Children.Add(toggleButton);
        bottomGrid.Children.Add(deleteButton);

        rootGrid.Children.Add(header);
        rootGrid.Children.Add(inputGrid);
        rootGrid.Children.Add(_tasksListBox);
        rootGrid.Children.Add(_errorText);
        rootGrid.Children.Add(bottomGrid);

        Content = rootGrid;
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
        UpdatePendingCounter();
    }

    private void OnToggleDoneClick(object? sender, RoutedEventArgs e)
    {
        if (_tasksListBox.SelectedItem is not TaskItem selectedTask)
        {
            _errorText.Text = "Оберіть завдання зі списку.";
            _errorText.IsVisible = true;
            return;
        }
        _errorText.IsVisible = false;
        selectedTask.IsCompleted = !selectedTask.IsCompleted;
        int index = _tasks.IndexOf(selectedTask);
        if (index >= 0) { _tasks[index] = selectedTask; _tasksListBox.SelectedIndex = index; }
        UpdatePendingCounter();
    }

    private void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (_tasksListBox.SelectedItem is not TaskItem selectedTask)
        {
            _errorText.Text = "Оберіть завдання для видалення.";
            _errorText.IsVisible = true;
            return;
        }
        _errorText.IsVisible = false;
        _tasks.Remove(selectedTask);
        UpdatePendingCounter();
    }

    private void UpdatePendingCounter() => _counterText.Text = $"Невиконаних завдань: {_tasks.Count(t => !t.IsCompleted)}";
}
