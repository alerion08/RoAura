using System.Windows;
using System.Windows.Controls;

namespace RoAura.Controls;

public sealed class BuffPanelLayout : Panel
{
    public static readonly DependencyProperty RowLimitProperty = DependencyProperty.Register(
        nameof(RowLimit), typeof(int), typeof(BuffPanelLayout),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public static readonly DependencyProperty ColumnLimitProperty = DependencyProperty.Register(
        nameof(ColumnLimit), typeof(int), typeof(BuffPanelLayout),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public static readonly DependencyProperty IsVerticalProperty = DependencyProperty.Register(
        nameof(IsVertical), typeof(bool), typeof(BuffPanelLayout),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public static readonly DependencyProperty GapProperty = DependencyProperty.Register(
        nameof(Gap), typeof(double), typeof(BuffPanelLayout),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public double Gap { get => (double)GetValue(GapProperty); set => SetValue(GapProperty, value); }
    public int RowLimit { get => (int)GetValue(RowLimitProperty); set => SetValue(RowLimitProperty, value); }
    public int ColumnLimit { get => (int)GetValue(ColumnLimitProperty); set => SetValue(ColumnLimitProperty, value); }
    public bool IsVertical { get => (bool)GetValue(IsVerticalProperty); set => SetValue(IsVerticalProperty, value); }

    private Size _cellSize;

    protected override Size MeasureOverride(Size availableSize)
    {
        var count = 0;
        var width = 0d;
        var height = 0d;
        foreach (UIElement child in InternalChildren)
        {
            if (child.Visibility == Visibility.Collapsed) continue;
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            width = Math.Max(width, child.DesiredSize.Width);
            height = Math.Max(height, child.DesiredSize.Height);
            count++;
        }

        _cellSize = new Size(width, height);
        var (rows, columns) = GetDimensions(count, RowLimit, ColumnLimit, IsVertical);
        return new Size(columns * width + Math.Max(0, columns - 1) * Gap,
            rows * height + Math.Max(0, rows - 1) * Gap);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var count = InternalChildren.Cast<UIElement>().Count(child => child.Visibility != Visibility.Collapsed);
        var (rows, columns) = GetDimensions(count, RowLimit, ColumnLimit, IsVertical);
        var index = 0;
        foreach (UIElement child in InternalChildren)
        {
            if (child.Visibility == Visibility.Collapsed) continue;
            var column = IsVertical ? index / rows : index % columns;
            var row = IsVertical ? index % rows : index / columns;
            child.Arrange(new Rect(column * (_cellSize.Width + Gap), row * (_cellSize.Height + Gap),
                _cellSize.Width, _cellSize.Height));
            index++;
        }

        return finalSize;
    }

    internal static (int Rows, int Columns) GetDimensions(int count, int rows, int columns, bool vertical)
    {
        if (count == 0) return (0, 0);
        if (vertical)
        {
            var height = columns > 0 ? DivideUp(count, columns) : count;
            if (rows > 0) height = Math.Min(height, rows);
            height = Math.Min(count, height);
            return (height, DivideUp(count, height));
        }

        var width = rows > 0 ? DivideUp(count, rows) : count;
        if (columns > 0) width = Math.Min(width, columns);
        width = Math.Min(count, width);
        return (DivideUp(count, width), width);
    }

    private static int DivideUp(int count, int size) => (count - 1) / size + 1;
}
