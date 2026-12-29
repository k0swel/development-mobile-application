using System.Collections;
using App.ViewModel;

namespace App.Controls;

#if WINDOWS
public sealed class PacketTable : Microsoft.Maui.Controls.View
{
    public static readonly BindableProperty SelectedItemProperty =
        BindableProperty.Create(nameof(SelectedItem), typeof(NetworkPacketViewModel), typeof(PacketTable));

    public NetworkPacketViewModel? SelectedItem
    {
        get => (NetworkPacketViewModel?)GetValue(SelectedItemProperty);
        internal set => SetValue(SelectedItemProperty, value);
    }

    public static readonly BindableProperty ItemsSourceProperty =
        BindableProperty.Create(nameof(ItemsSource), typeof(IEnumerable), typeof(PacketTable));

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }
}
#else
public sealed class PacketTable : CollectionView
{
    public PacketTable()
    {
        ItemsUpdatingScrollMode = ItemsUpdatingScrollMode.KeepScrollOffset;
        SelectionMode = Microsoft.Maui.Controls.SelectionMode.Single;
        Header = CreateRow(true);
        ItemTemplate = new DataTemplate(() => CreateRow(false));
    }
    private static Grid CreateRow(bool header)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitionCollection(
            new ColumnDefinition(80), new ColumnDefinition(110),
            new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star),
            new ColumnDefinition(100)) };
        foreach (var name in new[] { nameof(NetworkPacketViewModel.Number),
            nameof(NetworkPacketViewModel.Time), nameof(NetworkPacketViewModel.Source),
            nameof(NetworkPacketViewModel.Destination), nameof(NetworkPacketViewModel.Protocol) })
        {
            var label = new Label { LineBreakMode = LineBreakMode.TailTruncation };
            if (header) label.Text = name;
            else label.SetBinding(Label.TextProperty, name);
            row.Add(label, row.Children.Count, 0);
        }
        
        return row;
    }
}
#endif
