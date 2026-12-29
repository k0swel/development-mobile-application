using App.ViewModel;
using InterpretatorFilter;
using Network;
using System.Diagnostics;
using App;
namespace App.View;

public partial class PacketAnalyzer : ContentPage, IDisposable
{
	public PacketAnalyzerViewModule ViewModule { get; set; }
	public PacketAnalyzer(NetworkDevice selected_device)
	{
		InitializeComponent();
        ViewModule = new PacketAnalyzerViewModule(selected_device, this);
		BindingContext = ViewModule;
        ViewModule.StartSniffing();
	}
	public PacketAnalyzer(IReadOnlyList<NetworkPacket> packets)
    {
        InitializeComponent();
        StopCapturingButton.IsVisible = false;
        ContinueCapturingButton.IsVisible = false;
        MenuBarItems.RemoveAt(0); // не имеет смысла ибо мы запускаем уже существующий файл в readonly
        ViewModule = new PacketAnalyzerViewModule(packets, this);
        BindingContext = ViewModule;
    }

    public void Dispose() {
		ViewModule.Dispose(); // сниффинг прекратится после уничтожения структуры
	}
	~PacketAnalyzer() {
		Debug.WriteLine("VIEW УНИЧТОЖЕН");
	}

	private void handler_stop_button(object? sender, EventArgs? args) {
		ViewModule.SelectedDevice?.StopSniffing();
		Debug.WriteLine("Сниффинг остановлен");
		StopCapturingButton.IsVisible = false;
		ContinueCapturingButton.IsVisible = true;
		
	}
	private void handler_continue_button(object? sender, EventArgs? args) {
        ViewModule.SelectedDevice?.StartSniffing();
		ContinueCapturingButton.IsVisible = false;
		StopCapturingButton.IsVisible = true;
    }
	private void Button_Clicked_Apply_BPF(object sender, EventArgs? e)
	{
		var filter_text = (InputField.FindByName("Input") as Entry)?.Text;
		ViewModule.ApplyFilterCommand.Execute(filter_text);
	}
	private void Button_Clicked_Cancel_BPF(object sender, EventArgs? e) {
		ViewModule.CancelFilterCommand.Execute(null);
    }
	private void SavePacketsToFile(object sender, EventArgs? e) {
		ViewModule.SavePacketsToFileCommand.Execute(null);
    }
	private void MouseOverHexSymbol(object? sender, PointerEventArgs e)
    {
        if (sender is Border { BindingContext: HexSymbol symbol })
        {
            ViewModule.MouseOverHexSymbolCommand.Execute(symbol);
            ShowField(symbol.Field);
        }
    }

    private void MouseExitHexSymbol(object? sender, PointerEventArgs e)
    {
        ViewModule.MouseOverHexSymbolCommand.Execute(null);
        ShowField(FieldPicker.SelectedItem as PacketField);
    }

    private PacketField? _activeField;

    private void ShowField(PacketField? field)
    {
        if (ReferenceEquals(_activeField, field)) return;
        if (_activeField != null) _activeField.Active = false;
        _activeField = field;
        if (field != null) field.Active = true;
        FieldInfo.Text = field?.Caption ?? "Наведите курсор на байт или выберите поле";
    }

    private void OnPacketChanged(object? sender, EventArgs e)
    {
        if (FieldPicker == null) return;
        ViewModule?.MouseOverHexSymbolCommand.Execute(null);
        FieldPicker.SelectedIndex = -1;
        ShowField(null);
    }

    private void OnFieldSelected(object? sender, EventArgs e)
    {
        var field = FieldPicker.SelectedItem as PacketField;
        ShowField(field);
        if (field != null)
            HexDump.ScrollTo(field.Start / 16, position: ScrollToPosition.MakeVisible, animate: false);
    }
    


}