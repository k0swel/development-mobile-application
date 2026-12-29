using App.ViewModel;
using InterpretatorFilter;
using NetworkInspector.Core;
using System.Collections.ObjectModel;
using System.Diagnostics;
using zoft.MauiExtensions.Controls;
using zoft.MauiExtensions.Core.Extensions;

namespace App.Controls;

public partial class FilterInput : ContentView
{
	private Brush? DefaultColorOfBorder { get; set; } = new SolidColorBrush(new Color(0, 0, 0));
    public static readonly BindableProperty ElementsOfInputProperty =
    BindableProperty.Create(
        nameof(ElementsOfInput),        // имя свойства
        typeof(IEnumerable<string>),    // тип свойства
        typeof(FilterInput),            // тип владельца
        defaultValue: null);            // значение по умолчанию
    public IEnumerable<string> ElementsOfInput
    {
        get => (IEnumerable<string>)GetValue(ElementsOfInputProperty);
        set => SetValue(ElementsOfInputProperty, value);
    }
	public ObservableCollection<string> ElementShow { get; set; } = new();
    public FilterInput()
	{
		InitializeComponent();
		Input.BindingContext = this;
		Input.TextChanged += (object? sender, zoft.MauiExtensions.Controls.AutoCompleteEntryTextChangedEventArgs args) => {  ResetBorder(); };	}

    private void Button_Clicked_Clear_Filter(object sender, EventArgs e)
    {
		Input.Text = "";
		//SetWarningBorder();
		ClickedCancel?.Invoke(this, e);
    }

	public void SetWarningBorder() {
		Border.Stroke = Brush.DarkRed;
    }
	public void ResetBorder() {
		Border.Stroke = DefaultColorOfBorder;
	}
	private void OnInnerButtonClicked(object? sender, EventArgs? args) {
        ClickedApply?.Invoke(this, args ?? throw new Exception("EventArgs is null"));
	}
	private void TextChanged(object? sender, AutoCompleteEntryTextChangedEventArgs? arg) {
		var new_text = Input.Text;
		if (arg.Reason == AutoCompleteEntryTextChangeReason.UserInput) {
			ElementShow.Clear();
			if (new_text == "") {
				ElementShow.AddRange<string>(ElementsOfInput);
				return;
			}
			var last_incomplete_operator = new_text.Split()[^1];
            IEnumerable<string> suggestions =  ElementsOfInput.Where((operator_var) => operator_var.StartsWith(last_incomplete_operator));
			ElementShow.AddRange(suggestions);
		}
	}

    public event EventHandler ClickedApply;
    public event EventHandler ClickedCancel;
}