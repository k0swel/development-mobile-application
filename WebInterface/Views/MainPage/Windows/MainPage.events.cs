using Common;
using Windows.Storage;
using Windows.ApplicationModel.DataTransfer;

namespace WebInterface.Views;

public partial class MainPage
{
    private bool importing;
    private void Over(object? sender, DragEventArgs e) => DragContainer.BackgroundColor = Color.FromArgb("#DAD6FF");
    private void Leave(object? sender, DragEventArgs e) => ResetArea();
    private void ResetArea() => DragContainer.BackgroundColor = Color.FromArgb("#EBEAFE");

    private async void DropFiles(object? sender, DropEventArgs e)
    {
        ResetArea(); // сброс области куда нужно дропать файлы в значение по умолчанию
        try
        {
            var data = e.PlatformArgs?.DragEventArgs.DataView;
            if (data?.Contains(StandardDataFormats.StorageItems) != true) return;
            var items = await data.GetStorageItemsAsync();
            await Import(items.OfType<IStorageFile>().Select(f => f.Path));
        }
        catch (Exception ex) { await DisplayAlertAsync("Импорт", ex.Message, "ОК"); }
    }

    private async void Pick(object? sender, EventArgs e)
    {
        try
        {
            var files = await FilePicker.Default.PickMultipleAsync();
            if (files != null) await Import(files.Select(f => f.FullPath));
        }
        catch (Exception ex) { await DisplayAlertAsync("Импорт", ex.Message, "ОК"); }
    }

    private async Task Import(IEnumerable<string> paths)
    {
        if (importing) return;
        importing = true;
        int skipped = 0;
        try
        {
            foreach (var path in paths)
                if (!await _viewModel.AddAsync(path)) skipped++;
        }
        finally { importing = false; UpdateCount(); }
        if (skipped > 0) await DisplayAlertAsync("Пропущено: " + skipped,
            "Неподдерживаемые файлы.", "ОК");
    }

    private void UpdateCount()
    {
        int n = _viewModel.files.files.Count;
        CountLabel.Text = $"Добавлено файлов: {n}";
    }

    private void Remove(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: FileInformation item }) _viewModel.files.Remove(item);
        UpdateCount();
    }

    protected override void OnAppearing() { base.OnAppearing(); UpdateCount(); }
}
