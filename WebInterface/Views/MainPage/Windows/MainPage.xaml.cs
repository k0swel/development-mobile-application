using System.Collections.ObjectModel;
using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;

namespace WebInterface.Views
{
    public partial class MainPage : ContentPage
    {
       private readonly WebInterface.ViewModel.ViewModelMainPage _viewModel = new();
        public WebInterface.ViewModel.ViewModelMainPage Model { get { return this._viewModel; } }
       public MainPage() {
            InitializeComponent();
            BindingContext = _viewModel;
        }
    }
}