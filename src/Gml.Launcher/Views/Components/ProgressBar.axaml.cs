using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Gml.Launcher.Views.Components;

public class ProgressBar : TemplatedControl
{
    private Border? _fillBar;

    public static readonly StyledProperty<string> PercentageProperty = AvaloniaProperty.Register<ProgressBar, string>(
        nameof(Percentage), "50");

    public static readonly StyledProperty<string> DescriptionProperty = AvaloniaProperty.Register<ProgressBar, string>(
        nameof(Description), "Загружено: 1596 / 6599");

    public static readonly StyledProperty<string> HeadlineProperty = AvaloniaProperty.Register<ProgressBar, string>(
        nameof(Headline), "Обновление");

    public static readonly StyledProperty<string> SpeedProperty = AvaloniaProperty.Register<ProgressBar, string>(
        nameof(Speed), string.Empty);

    public string Headline
    {
        get => GetValue(HeadlineProperty);
        set => SetValue(HeadlineProperty, value);
    }

    public string Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public string Percentage
    {
        get => GetValue(PercentageProperty);
        set => SetValue(PercentageProperty, value);
    }

    public string Speed
    {
        get => GetValue(SpeedProperty);
        set => SetValue(SpeedProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _fillBar = e.NameScope.Get<Border>("PART_FillBar");

        ApplyFillWidth();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == PercentageProperty)
            ApplyFillWidth();
    }

    private void ApplyFillWidth()
    {
        if (_fillBar is null) return;

        var text = Percentage?.Replace("%", "").Trim() ?? "0";
        if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var percent))
        {
            const double containerWidth = 56.0;
            _fillBar.Width = containerWidth * (percent / 100.0);
        }
    }
}
