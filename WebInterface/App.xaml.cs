namespace WebInterface;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        var template = (DataTemplate)Resources["MainTitleBar"];
        var titlebar = (TitleBar)template.CreateContent();
        return new Window(new AppShell())
        {
            TitleBar = titlebar
        };
    }
}