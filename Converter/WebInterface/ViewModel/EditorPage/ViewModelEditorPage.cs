namespace WebInterface.ViewModel;

public class ViewModelEditorPage : ContentPage
{
    public FileCollection files { get; set; } = new();
    public ViewModelEditorPage(FileCollection files) {
        this.files = files;
    }
}