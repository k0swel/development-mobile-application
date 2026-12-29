using Common;
using System.Diagnostics;
#if WINDOWS
namespace WebInterface.Views
{
    public partial class MainPage
    {
        private bool isDragged = false;
        private async void overDropArea(object? sender, DragEventArgs args)
        {
            DragContainer.Stroke = Colors.Black;
            if (!isDragged)
            {
                var primary_text = ((Label)this.FindByName("PrimaryTextLabel"));
                var sub_text = ((Label)this.FindByName("SubTextLabel"));
                await Task.WhenAll(primary_text.ScaleToAsync(1.05, 250, Easing.CubicOut),
                sub_text.ScaleToAsync(1.05, 200, Easing.CubicOut));

                isDragged = true;
            }
        }

        private async void leaveDropArea(object? sender, DragEventArgs args)
        {
            DragContainer.Stroke = Colors.Gray;
            if (isDragged)
            {
                var primary_text = ((Label)this.FindByName("PrimaryTextLabel"));
                var sub_text = ((Label)this.FindByName("SubTextLabel"));
                await Task.WhenAll(primary_text.ScaleToAsync(1.05, 250, Easing.CubicOut),
                sub_text.ScaleToAsync(1.0, 200, Easing.CubicOut));
                isDragged = false;
            }
        }

        private async void dropToArea(object? sender, DropEventArgs args)
        {
            DragContainer.Stroke = Colors.Gray;
            var data = args.PlatformArgs?.DragEventArgs.DataView;
            var files = await data.GetStorageItemsAsync();
            for (int i = 0; i < files.Count; i++)
            {
                await _viewModel.AddFile(new FileInformation(files[i].Path));
            }
        }
        private async void onClickRemoveButton(object? sender, EventArgs args)
        {
            var button = ((ImageButton)(sender));
            string filePath = ((string)button.CommandParameter);
            await _viewModel.RemoveFile(new FileInformation(filePath));
        }
        private async void SubmitFilesButton(object? sender, EventArgs args)
        {
            var button = ((Button)(sender));
            var count = _viewModel.GetFiles().Count;
            if (count == 0) { await DisplayAlertAsync("Ошибка", "Выберите файлы!", "Ок"); return; }
            await Shell.Current.GoToAsync(nameof(EditorPage), new Dictionary<string,object> { ["files"] = _viewModel.files } );
        }
    }
}
#endif