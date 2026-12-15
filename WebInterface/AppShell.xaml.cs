using System.Collections.Specialized;
using WebInterface.Views;

namespace WebInterface;

public partial class AppShell : Shell
{
    private readonly FileCollection files;

    public AppShell()
    {
        InitializeComponent();
        Title = "Image Converter";
        var main = new MainPage();
        files = main.Model.files;
        var editor = new global::WebInterface.Views.Editor.EditorPage(files);
        var report = new ReportPage();
        editor.ReportChanged += report.ShowReport;
        MainContentPage.Content = main;
        EditorContentPage.Content = editor;
        ReportContentPage.Content = report;

        ((INotifyCollectionChanged)files.files).CollectionChanged += (_, _) => UpdateEditorAccess();
        Navigating += GuardEditor;
        UpdateEditorAccess();
    }

    private void UpdateEditorAccess()
    {
        bool enabled = files.files.Count > 0;
        if (!enabled && Sections.CurrentItem == EditorTab)
            Sections.CurrentItem = ImagesTab;

        EditorTab.IsEnabled = enabled;
        EditorContentPage.IsEnabled = enabled;
    }

    private void GuardEditor(object? sender, ShellNavigatingEventArgs e)
    {
        if (files.files.Count != 0 || !e.CanCancel) return;
        var path = e.Target.Location.OriginalString.Split('?', '#')[0];
        if (path.Split('/').Contains(EditorContentPage.Route))
            e.Cancel();
    }
}
