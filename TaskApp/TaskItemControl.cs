using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace TaskApp;

// Компонент 2: TaskItemControl (рядок завдання з чекбоксом, бейджем і кнопкою видалення)
public class TaskItemControl : UserControl
{
    public static readonly StyledProperty<string> TaskTitleProperty =
        AvaloniaProperty.Register<TaskItemControl, string>(nameof(TaskTitle), string.Empty);

    public static readonly StyledProperty<bool> IsCompletedProperty =
        AvaloniaProperty.Register<TaskItemControl, bool>(nameof(IsCompleted));

    public string TaskTitle
    {
        get => GetValue(TaskTitleProperty);
        set => SetValue(TaskTitleProperty, value);
    }

    public bool IsCompleted
    {
        get => GetValue(IsCompletedProperty);
        set => SetValue(IsCompletedProperty, value);
    }

    // Події для передачі дій у головне вікно
    public event EventHandler? StatusToggled;
    public event EventHandler? DeleteRequested;

    private readonly CheckBox _doneCheckBox;
    private readonly TextBlock _titleText;
    private readonly TaskStatusBadge _statusBadge;
    private bool _isInternalUpdate;

    public TaskItemControl()
    {
        var cardBorder = new Border
        {
            BorderBrush = Brush.Parse("#D5D8DC"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(12, 8),
            Margin = new Thickness(0, 0, 0, 8),
            Background = Brushes.White
        };

        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto, *, Auto, Auto")
        };

        _doneCheckBox = new CheckBox
        {
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 8, 0)
        };
        _doneCheckBox.IsCheckedChanged += (_, _) =>
        {
            if (_isInternalUpdate) return;
            IsCompleted = _doneCheckBox.IsChecked ?? false;
            StatusToggled?.Invoke(this, EventArgs.Empty);
        };
        Grid.SetColumn(_doneCheckBox, 0);

        _titleText = new TextBlock
        {
            FontSize = 14,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 10, 0)
        };
        Grid.SetColumn(_titleText, 1);

        // Вбудований повторно використовуваний компонент статусу
        _statusBadge = new TaskStatusBadge
        {
            Margin = new Thickness(0, 0, 10, 0)
        };
        Grid.SetColumn(_statusBadge, 2);

        var deleteButton = new Button
        {
            Content = "Видалити",
            Background = Brush.Parse("#FADBD8"),
            Foreground = Brush.Parse("#922B21"),
            Padding = new Thickness(10, 4)
        };
        deleteButton.Click += (_, _) => DeleteRequested?.Invoke(this, EventArgs.Empty);
        Grid.SetColumn(deleteButton, 3);

        grid.Children.Add(_doneCheckBox);
        grid.Children.Add(_titleText);
        grid.Children.Add(_statusBadge);
        grid.Children.Add(deleteButton);

        cardBorder.Child = grid;
        Content = cardBorder;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TaskTitleProperty)
        {
            _titleText.Text = TaskTitle;
        }
        else if (change.Property == IsCompletedProperty)
        {
            _isInternalUpdate = true;
            _doneCheckBox.IsChecked = IsCompleted;
            _statusBadge.IsCompleted = IsCompleted;
            _titleText.TextDecorations = IsCompleted ? TextDecorations.Strikethrough : null;
            _titleText.Foreground = IsCompleted ? Brushes.Gray : Brushes.Black;
            _isInternalUpdate = false;
        }
    }
}
