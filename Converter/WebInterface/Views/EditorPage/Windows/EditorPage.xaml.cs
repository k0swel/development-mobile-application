using System.Diagnostics;

namespace WebInterface.Views;

public partial class EditorPage
{
	public WebInterface.ViewModel.ViewModelEditorPage Model { get; private set; }
	public EditorPage()
	{
		InitializeComponent();
        Loaded += OnPageLoaded;
	}
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("files", out var value) && value is FileCollection fc)
        {
            Model = new(fc);
        }
		BindingContext = Model; // ИЗМЕНЕНИЕ BIDNING CONTEXT
    }
    private void OnPageLoaded(object? sender, EventArgs args) {
        var elements = this.GetVisualTreeDescendants();
        foreach (var element in elements) {
            if (element is VisualElement ve) {
                ve.Focused += OnElementFocused;
            }
        }
        Debug.WriteLine("Произошел вызов OnPageLoaded()");
    }

    private void OnElementFocused(object? sender, FocusEventArgs e)
    {

        if (sender is View ve)
        {
            _last_focused_element = ve;
        }
        Debug.WriteLine("Произошел вызов OnElementFocused()");
    }
}