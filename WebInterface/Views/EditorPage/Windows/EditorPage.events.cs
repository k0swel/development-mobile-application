using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Storage;
using Common;
using Batch;
using WebInterface.Models.Editor;

namespace WebInterface.Views.Editor;

public partial class EditorPage
{
    public EditorPageModel Model { get; init; }
    public event Action<string, IEnumerable<Batch.Result>>? ReportChanged;

    private void FormatChanged(object? sender, EventArgs e)
    {
        TiffPanel.IsVisible = Format.SelectedIndex == 4;
        JpegPanel.IsVisible = Format.SelectedIndex == 2;
    }

    private void Selection(object? sender, SelectionChangedEventArgs e) => UpdateCount();
    private void UpdateCount()
    {
        int count = FilesContainer.SelectedItems?.Count ?? 0;
        CountLabel.Text = $"Выбрано {count} из {model.Files.files.Count}";
        RunButton.IsEnabled = count > 0 && active == null;
    }
    private void All(object? sender, EventArgs e)
    {
        FilesContainer.UpdateSelectedItems(model.Files.files.Cast<object>().ToList());
        UpdateCount();
    }
    private void None(object? sender, EventArgs e) => FilesContainer.UpdateSelectedItems(new List<object>());

    private async void Rename(object? sender, EventArgs e)
    {
        if (sender is not MenuFlyoutItem { CommandParameter: FileInformation item }) return;
        var name = await DisplayPromptAsync("Имя копии", "Без расширения", "Применить", "Отмена",
            initialValue: item.OutputName);
        if (string.IsNullOrWhiteSpace(name)) return;
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            await DisplayAlertAsync("Имя копии", "Недопустимые символы", "ОК");
        else item.OutputName = name.Trim();
    }
    private void Remove(object? sender, EventArgs e)
    {
        if (sender is not MenuFlyoutItem { CommandParameter: FileInformation item }) return;
        FilesContainer.SelectedItems?.Remove(item);
        model.Files.Remove(item);
        UpdateCount();
    }
    private async void Browse(object? sender, EventArgs e)
    {
        try
        {
            var choice = await FolderPicker.Default.PickAsync(CancellationToken.None);
            if (choice.IsSuccessful) OutputDirectory.Text = choice.Folder!.Path;
        }
        catch (Exception ex) { await DisplayAlertAsync("Папка", ex.Message, "ОК"); }
    }

    private static int Number(Entry entry, int fallback = 0) =>
        string.IsNullOrWhiteSpace(entry.Text) ? fallback : int.Parse(entry.Text);

    private void Stop(object? sender, EventArgs e) => active?.Cancel();

    private async void Run(object? sender, EventArgs e)
    {
        if (active != null || FilesContainer.SelectedItems is not { Count: > 0 } selected) return;
        using var cancel = new CancellationTokenSource();
        try
        {
            var options = new Options(OutputDirectory.Text, formats[Format.SelectedIndex], Number(MaxW), Number(MaxH),
                Angle.SelectedIndex * 90, Mirror.IsChecked, Preserve.IsChecked,
                Raw.IsChecked ? "none" : Zip.IsChecked ? "zip" : "lzw",
                JpegPanel.IsVisible ? Number(Quality, 90) : 90, Convert.ToInt32(ConcurrentTaskAmount.Value), Prefix.Text ?? "");
            options.Validate();
            active = cancel;
            Settings.IsEnabled = RunButton.IsEnabled = false;
            StopButton.IsVisible = Log.IsVisible = true;
            Bar.Progress = 0;
            var rows = new ObservableCollection<string>();
            Log.ItemsSource = rows;
            int total = selected.Count;
            Status.Text = $"Обработка 0 / {total}";
            var results = new ObservableCollection<Batch.Result>();
            ReportChanged?.Invoke(Status.Text, results);
            var progress = new Progress<Batch.Result>(row =>
            {
                if (active != cancel) return;
                rows.Add(row.ToString());
                results.Add(row);
                Bar.Progress = (double)rows.Count / total;
                Status.Text = $"Обработка {rows.Count} / {total}     {Path.GetFileName(row.Source)}";
                ReportChanged?.Invoke(Status.Text, results);
            });
            var report = await model.ProcessAsync(selected.Cast<FileInformation>(), options, progress, cancel.Token);

            Log.ItemsSource = report.Rows.Select(r => r.ToString()).ToList();
            Bar.Progress = (double)report.Rows.Length / total;
            Status.Text = (cancel.IsCancellationRequested ? "Остановлено · " : "") + report;
            ReportChanged?.Invoke(Status.Text, report.Rows);
        }
        catch (Exception ex)
        {
            Status.Text = ex.Message;
            if (active != null) ReportChanged?.Invoke(ex.Message, Array.Empty<Batch.Result>());
            await Shell.Current.CurrentPage.DisplayAlertAsync("Обработка", ex.Message, "ОК");
        }
        finally
        {
            active = null;
            Settings.IsEnabled = true;
            StopButton.IsVisible = false;
            UpdateCount();
        }
    }
}
