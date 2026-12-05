using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace TaskApp;

// Компонент 1: TaskStatusBadge (бейдж статусу «Виконано» / «Не виконано»)
public class TaskStatusBadge : UserControl
{
    public static readonly StyledProperty<bool> IsCompletedProperty =
        AvaloniaProperty.Register<TaskStatusBadge, bool>(nameof(IsCompleted));

    public bool IsCompleted
    {
        get => GetValue(IsCompletedProperty);
        set => SetValue(IsCompletedProperty, value);
    }

    private readonly Border _badgeBorder;
    private readonly TextBlock _statusText;

    public TaskStatusBadge()
    {
        _statusText = new TextBlock
        {
            FontSize = 12,
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        };

        _badgeBorder = new Border
        {
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(10, 4),
            VerticalAlignment = VerticalAlignment.Center,
            Child = _statusText
        };

        Content = _badgeBorder;
        UpdateAppearance();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsCompletedProperty)
        {
            UpdateAppearance();
        }
    }

    private void UpdateAppearance()
    {
        if (IsCompleted)
        {
            _statusText.Text = "Виконано";
            _statusText.Foreground = Brushes.DarkGreen;
            _badgeBorder.Background = Brush.Parse("#D4EFDF");
        }
        else
        {
            _statusText.Text = "Не виконано";
            _statusText.Foreground = Brush.Parse("#9A7D0A");
            _badgeBorder.Background = Brush.Parse("#FCF3CF");
        }
    }
}
