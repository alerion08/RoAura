using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using RoAura.Models;
using RoAura.Services;

namespace RoAura;

public partial class MainWindow
{
    private const string ReorderFormat = "RoAura.ListReorder";
    private FrameworkElement? _reorderOrigin;
    private object? _reorderingItem;
    private Point _reorderStart;

    private void ReorderItem_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _reorderOrigin = null;
        if (sender is not FrameworkElement item) return;
        for (var element = e.OriginalSource as Visual; element != null && element != item;
             element = VisualTreeHelper.GetParent(element) as Visual)
        {
            if (element is CheckBox) return;
        }

        _reorderOrigin = item;
        _reorderStart = e.GetPosition(this);
    }

    private void ReorderItem_MouseUp(object sender, MouseButtonEventArgs e) => _reorderOrigin = null;

    private void ReorderItem_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            _reorderOrigin = null;
            return;
        }

        if (_reorderOrigin is not { DataContext: TrackedEffect or MvpTimer } item) return;
        var distance = e.GetPosition(this) - _reorderStart;
        if (Math.Abs(distance.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(distance.Y) < SystemParameters.MinimumVerticalDragDistance) return;

        _reorderOrigin = null;
        _reorderingItem = item.DataContext;
        try
        {
            DragDrop.DoDragDrop(item, new DataObject(ReorderFormat, "move"), DragDropEffects.Move);
        }
        finally { _reorderingItem = null; }
    }

    private void ReorderItem_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = DragDropEffects.None;
        if (e.Data.GetDataPresent(ReorderFormat) && sender is FrameworkElement item &&
            _reorderingItem?.GetType() == item.DataContext?.GetType() &&
            !ReferenceEquals(_reorderingItem, item.DataContext))
            e.Effects = DragDropEffects.Move;
        e.Handled = true;
    }

    private void ReorderItem_Drop(object sender, DragEventArgs e)
    {
        ReorderItem_DragOver(sender, e);
        if (e.Effects != DragDropEffects.Move || sender is not FrameworkElement item) return;
        if (_reorderingItem is TrackedEffect source && item.DataContext is TrackedEffect target &&
            BuffPanelGroupBox.SelectedItem is BuffPanelGroup group)
        {
            if (Settings.MoveBuffPanelEffect(group, source, group.Effects.IndexOf(target))) RequestSave();
        }
        else if (_reorderingItem is MvpTimer timer && item.DataContext is MvpTimer targetTimer)
        {
            var timers = Settings.ActiveMvpTimers;
            var from = timers.IndexOf(timer);
            var to = timers.IndexOf(targetTimer);
            if (from < 0 || to < 0 || Settings.EffectiveTimerTab(timer) != Settings.ActiveTimerTab ||
                Settings.EffectiveTimerTab(targetTimer) != Settings.ActiveTimerTab) return;

            timers.Move(from, to);
            MvpTimerHotkeys.RefreshNumbers(timers);
            MvpTimersGrid.SelectedItem = timer;
            RequestSave();
        }
    }

    private void MovePanelEffectUp_Click(object sender, RoutedEventArgs e) => MovePanelEffect(sender, -1);

    private void MovePanelEffectDown_Click(object sender, RoutedEventArgs e) => MovePanelEffect(sender, 1);

    private void MovePanelEffect(object sender, int offset)
    {
        if (sender is Button { Tag: TrackedEffect effect } &&
            BuffPanelGroupBox.SelectedItem is BuffPanelGroup group &&
            Settings.MoveBuffPanelEffect(group, effect, group.Effects.IndexOf(effect) + offset))
            RequestSave();
    }

    private void BuffPanelGrid_SourceUpdated(object sender, DataTransferEventArgs e) => RequestSave();
}
