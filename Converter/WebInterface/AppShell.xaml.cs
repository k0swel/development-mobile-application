namespace WebInterface
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(WebInterface.Views.EditorPage), typeof(WebInterface.Views.EditorPage));
        }
    }
}
