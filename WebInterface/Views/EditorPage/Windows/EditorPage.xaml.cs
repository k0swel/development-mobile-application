using WebInterface.ViewModel;
using static System.Net.WebRequestMethods;

namespace WebInterface.Views.Editor;

public partial class EditorPage : ContentPage
{
    
    public ViewModelEditorPage model { get; init; } = new();
    private readonly string[] formats = ["keep", "png", "jpg", "bmp", "tiff"];
    public CancellationTokenSource? active { get; set; }

    public EditorPage(FileCollection files)
    {
        InitializeComponent();
        InitializeAngle();
        InitializeFormat();
        SetBindingContext(ref files);
        int limit = Environment.ProcessorCount;
        CuncurrentTaskLabel.Text = $"Параллельных задач (1–{limit})";
        if (limit > 1) ConcurrentTaskAmount.Maximum = limit;
        else ConcurrentTaskAmount.IsEnabled = false;
        FilesContainer.ItemsSource = files.files;
        ((System.Collections.Specialized.INotifyCollectionChanged)files.files).CollectionChanged +=
            (_, _) => SyncSelection();
        UpdateCount();
    }

    void InitializeAngle() {
        Angle.ItemsSource = new[] { "0°", "90°", "180°", "270°" };
        Angle.SelectedIndex = 0;
    }

    void InitializeFormat() {
        Format.ItemsSource = new[] { "Как у оригинала", "PNG", "JPEG", "BMP", "TIFF" };
        Format.SelectedIndex = 1;
    }

    void SetBindingContext(ref FileCollection files) {
        model.Files = files;
        BindingContext = model;
    }

    private HashSet<global::Common.FileInformation> known = new();

    private void SyncSelection()
    {
        var selected = FilesContainer.SelectedItems?.ToHashSet() ?? new HashSet<object>();
        var next = model.Files.files.Where(f => !known.Contains(f) || selected.Contains(f)).Cast<object>().ToList();
        known = model.Files.files.ToHashSet();
        FilesContainer.UpdateSelectedItems(next);
        UpdateCount();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateCount();
    }
}
