namespace App.View;

public partial class AboutProgram : ContentPage
{
	public static void ShowWindow()
    {
        if (Application.Current is not { } app) return;

        var existing = app.Windows.FirstOrDefault(window => window.Page is AboutProgram);
        if (existing != null)
        {
            app.ActivateWindow(existing);
            return;
        }

        app.OpenWindow(new Window(new AboutProgram()) { Height = 500, Width = 900 });
    }

    public AboutProgram()
	{
		InitializeComponent();
	}
}