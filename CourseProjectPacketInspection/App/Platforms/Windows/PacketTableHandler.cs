using App.Controls;
using App.ViewModel;
using Microsoft.Maui.Handlers;
#if WINDOWS
using Xaml = Microsoft.UI.Xaml;
using NativeTable = WinUI.TableView.TableView;
using TextColumn = WinUI.TableView.TableViewTextColumn;
using WinUI.TableView;
#endif
using zoft.MauiExtensions.Core.Extensions;

namespace App;

public sealed class PacketTableHandler : ViewHandler<PacketTable, NativeTable>
{
    private static readonly IPropertyMapper<PacketTable, PacketTableHandler> Properties =
        new PropertyMapper<PacketTable, PacketTableHandler>(ViewMapper)
        {
            [nameof(PacketTable.ItemsSource)] = (handler, view) =>
            handler.PlatformView.ItemsSource = view.ItemsSource
        };
    public PacketTableHandler() : base(Properties) { }
    protected override NativeTable CreatePlatformView()
    {
        var table = new NativeTable
        {
            AutoGenerateColumns = false,
            HeadersVisibility = global::WinUI.TableView.TableViewHeadersVisibility.Columns,
            IsReadOnly = true,
            SelectionUnit = global::WinUI.TableView.TableViewSelectionUnit.Row,
            SelectionMode = Xaml.Controls.ListViewSelectionMode.Single,
            CanSortColumns = true,
            CornerButtonMode = TableViewCornerButtonMode.None,
            CanFilterColumns = false,
            AllowLiveShaping = true,
            VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Stretch
        };

        table.Columns.Add(Column(nameof(NetworkPacketViewModel.Number), new Xaml.GridLength(90)));
        table.Columns.Add(Column(nameof(NetworkPacketViewModel.Time), new Xaml.GridLength(120)));
        table.Columns.Add(Column(nameof(NetworkPacketViewModel.Source), new Xaml.GridLength(1, Xaml.GridUnitType.Star)));
        table.Columns.Add(Column(nameof(NetworkPacketViewModel.Destination), new Xaml.GridLength(1, Xaml.GridUnitType.Star)));
        table.Columns.Add(Column(nameof(NetworkPacketViewModel.Protocol), new Xaml.GridLength(120)));
        return table;
    }

    private static TextColumn Column(string name, Xaml.GridLength width) => new()
    {
        Header = name,
        Width = width,
        Binding = new Xaml.Data.Binding { Path = new Xaml.PropertyPath(name) }
    };

    protected override void ConnectHandler(NativeTable platformView)
    {
        base.ConnectHandler(platformView);
        platformView.SelectionChanged += OnSelectionChanged;
    }

    private void OnSelectionChanged(object sender, Xaml.Controls.SelectionChangedEventArgs args)
    {
        VirtualView.SelectedItem = PlatformView.SelectedItem as NetworkPacketViewModel;
    }

    protected override void DisconnectHandler(NativeTable platformView)
    {
        platformView.SelectionChanged -= OnSelectionChanged;
        platformView.ItemsSource = null;
        base.DisconnectHandler(platformView);
    }
    public void ApplyFilter<T>(string PropertyName, Predicate<T> predicate) {
        //PlatformView.ClearAllFilters();
        PlatformView.FilterDescriptions.Add(
            new FilterDescription(
                PropertyName,
                item => (item is T value) && predicate(value)
            )
        );
    }
    public void ClearFilter(string PropertyName) {
        var filtered_filters = PlatformView.FilterDescriptions.Where((FilterDescription desc) => desc.PropertyName == PropertyName);
        PlatformView.FilterDescriptions.RemoveAll((FilterDescription desc) => filtered_filters.Contains(desc));
        PlatformView.RefreshView();
    }
}
