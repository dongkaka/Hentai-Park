using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Park.App.Theme;
using Park.Core.Models;

namespace Park.App.Controls;

/// <summary>
/// Virtualized work grids and rows. The repeater must be the direct child of a ScrollViewer
/// that has a finite viewport, otherwise every item is realized up front.
/// </summary>
internal static class VirtualWorkList
{
    internal static ItemsRepeater Works(
        System.Collections.IEnumerable items,
        WorkNavigationCallbacks callbacks,
        bool rows,
        double cardWidth = 186,
        int columns = 0,
        bool showSource = true,
        Func<WorkItem, string?>? shelfStatus = null,
        Action<Button, TextBlock>? bindTitle = null,
        bool novelAsRow = false)
    {
        var factory = new CardFactory(callbacks, rows, cardWidth, columns, showSource, shelfStatus, bindTitle, novelAsRow, references: false);
        var repeater = new ItemsRepeater
        {
            ItemsSource = items,
            ItemTemplate = factory,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Top,
        };
        if (rows)
        {
            repeater.Layout = new StackLayout { Orientation = Orientation.Vertical, Spacing = 8 };
            return repeater;
        }

        var layout = new UniformGridLayout
        {
            MinItemWidth = cardWidth,
            MinItemHeight = Math.Max(160, cardWidth * 1.36 + 72),
            MinColumnSpacing = 12,
            MinRowSpacing = 12,
            ItemsStretch = columns > 0 ? UniformGridLayoutItemsStretch.Fill : UniformGridLayoutItemsStretch.None,
        };
        repeater.Layout = layout;
        if (columns > 0)
        {
            repeater.SizeChanged += (_, _) =>
            {
                if (repeater.ActualWidth <= 1) return;
                var width = Math.Max(120, Math.Floor((repeater.ActualWidth - 12d * (columns - 1)) / columns));
                if (Math.Abs(layout.MinItemWidth - width) < 1) return;
                layout.MinItemWidth = width;
                layout.MinItemHeight = Math.Max(160, width * 1.36 + 72);
            };
        }
        return repeater;
    }

    internal static ItemsRepeater Horizontal(
        System.Collections.IEnumerable items,
        WorkNavigationCallbacks callbacks,
        double cardWidth,
        Action<Button, TextBlock>? bindTitle = null)
    {
        return new ItemsRepeater
        {
            ItemsSource = items,
            ItemTemplate = new CardFactory(callbacks, rows: false, cardWidth, columns: 0, showSource: true, shelfStatus: null, bindTitle, novelAsRow: false, references: false),
            Layout = new StackLayout { Orientation = Orientation.Horizontal, Spacing = 8 },
            VerticalAlignment = VerticalAlignment.Top,
        };
    }

    internal static ItemsRepeater References(System.Collections.IEnumerable items, WorkNavigationCallbacks callbacks)
    {
        return new ItemsRepeater
        {
            ItemsSource = items,
            ItemTemplate = new CardFactory(callbacks, rows: true, cardWidth: 0, columns: 0, showSource: false, shelfStatus: null, bindTitle: null, novelAsRow: false, references: true),
            Layout = new StackLayout { Orientation = Orientation.Vertical, Spacing = 8 },
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
    }

    internal static ItemsRepeater Checks(System.Collections.IEnumerable items, ISet<string> selected)
    {
        return new ItemsRepeater
        {
            ItemsSource = items,
            ItemTemplate = new CheckFactory(selected),
            Layout = new StackLayout { Orientation = Orientation.Vertical, Spacing = 4 },
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
    }

    private static void CancelCovers(DependencyObject node)
    {
        if (node is Image image) WorkCardBuilder.CancelCoverLoad(image);
        var count = VisualTreeHelper.GetChildrenCount(node);
        for (var i = 0; i < count; i++) CancelCovers(VisualTreeHelper.GetChild(node, i));
    }

    private sealed class CardFactory(
        WorkNavigationCallbacks callbacks,
        bool rows,
        double cardWidth,
        int columns,
        bool showSource,
        Func<WorkItem, string?>? shelfStatus,
        Action<Button, TextBlock>? bindTitle,
        bool novelAsRow,
        bool references) : ElementFactory
    {
        protected override UIElement GetElementCore(ElementFactoryGetArgs args)
        {
            var item = (WorkItem)args.Data;
            if (references)
                return ParkKit.TonalButton(item.Title, onClick: () => callbacks.OpenWork(item, false));
            var status = shelfStatus?.Invoke(item);
            if (rows || (novelAsRow && item.MediaKind == "novel" && string.IsNullOrEmpty(item.Cover)))
                return WorkCardBuilder.CreateListRow(item, callbacks, showSource, status);
            var width = columns > 0 ? double.NaN : cardWidth;
            return WorkCardBuilder.CreateCard(item, callbacks, width, showSource, status, bindTitle);
        }

        protected override void RecycleElementCore(ElementFactoryRecycleArgs args) => CancelCovers(args.Element);
    }

    private sealed class CheckFactory(ISet<string> selected) : ElementFactory
    {
        protected override UIElement GetElementCore(ElementFactoryGetArgs args)
        {
            var item = (WorkItem)args.Data;
            var box = new CheckBox { Content = item.Title, IsChecked = selected.Contains(item.Uid) };
            box.Checked += (_, _) => selected.Add(item.Uid);
            box.Unchecked += (_, _) => selected.Remove(item.Uid);
            return box;
        }

        protected override void RecycleElementCore(ElementFactoryRecycleArgs args) { }
    }
}
