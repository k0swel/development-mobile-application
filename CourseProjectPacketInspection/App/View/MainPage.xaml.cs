using App.Controls;
using App.ViewModel;

namespace App
{
    public partial class MainPage : ContentPage
    {
        public MainPageViewModel ViewModel { get; init; }
        public MainPage()
        {
            InitializeComponent();
            ViewModel = new ViewModel.MainPageViewModel(this);
            BindingContext = ViewModel;
        }
        public void OpenFileEventHandler(object? sender, EventArgs args) {
            ViewModel.OpenFileEventHandlerCommand.Execute(null);
        }
    }
}
