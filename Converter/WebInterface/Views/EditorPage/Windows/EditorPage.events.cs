using Common;
using CommunityToolkit.Maui.Extensions;
using System.Collections;
using System.Diagnostics;
using WebInterface.Common;

namespace WebInterface.Views
{
    public partial class EditorPage: ContentPage, IQueryAttributable
    {
        private CollectionView _filesContainer;
        private Button _cancelAllButton;
        private View _last_focused_element;

        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            _filesContainer = (CollectionView)FindByName("FilesContainer");
            _cancelAllButton = (Button)FindByName("CancelAllButton");
        }

        private async void ClickedChooseAllImages(object? sender, EventArgs args)
        {
            if (_filesContainer.ItemsSource is not IEnumerable items) return;
            if (_filesContainer.SelectedItems.Count == Model.files.GetFiles().Count) return;
            var allPaths = new HashSet<FileInformation>(Model.files.GetFiles());
            var selectedPaths = new HashSet<FileInformation>(_filesContainer.SelectedItems.Cast<FileInformation>());
            var notSelected = allPaths.Except(selectedPaths).ToHashSet();
            foreach (var item in notSelected) {
                _filesContainer.SelectedItems.Add(item);
            }
            _cancelAllButton.IsEnabled = true;
            (this.FindByName("elementNumberLabel") as Label)?.Text = Plurarize.ToPlurarize(_filesContainer.SelectedItems.Count, "Выбран", "Выбраны", "Выбрано") + $" {_filesContainer.SelectedItems.Count} " + Plurarize.ToPlurarize(_filesContainer.SelectedItems.Count, "элемент", "элемента", "элементов");
        }

        private void ClickedCancelAllImages(object? sender, EventArgs args)
        {
            _filesContainer.SelectedItems.Clear();
            _cancelAllButton.IsEnabled = false;
            (this.FindByName("elementNumberLabel") as Label)?.Text = Plurarize.ToPlurarize(_filesContainer.SelectedItems.Count, "Выбран", "Выбраны", "Выбрано") + $" {_filesContainer.SelectedItems.Count} " + Plurarize.ToPlurarize(_filesContainer.SelectedItems.Count, "элемент", "элемента", "элементов");
        }

        private void OnSelectionChanged(object? sender, EventArgs e)
        {
            _cancelAllButton.IsEnabled = _filesContainer.SelectedItems.Count > 0;
            (this.FindByName("elementNumberLabel") as Label)?.Text = Plurarize.ToPlurarize(_filesContainer.SelectedItems.Count, "Выбран", "Выбраны", "Выбрано") + $" {_filesContainer.SelectedItems.Count} " + Plurarize.ToPlurarize(_filesContainer.SelectedItems.Count, "элемент", "элемента", "элементов");
        }

        private async void RenameFile(object? sender, EventArgs e)
        {
           var sender_menu = sender as MenuFlyoutItem;
            (sender_menu?.BindingContext as FileInformation)?.IsVisible = true;
            (this.FindByName("577d435e-78f7-4f05-844b-42c2b8fb3f52") as Entry)?.Focus(); // трюк чтобы работало переименование файлов
            Debug.WriteLine("Произошел вызов RenameFile()");

        }
        private async void RemoveFile(object? sender, EventArgs e)
        {
            var sender_menu = sender as MenuFlyoutItem;
            Debug.WriteLine((sender_menu?.BindingContext as FileInfo)?.Name);
        }
        private async void outFocusedEntry(object? sender, EventArgs e) {
            Entry? entry_object = sender as Entry;
            (entry_object?.BindingContext as FileInformation)?.IsVisible = false;
        }
        private async void onRootTap(object? sender, EventArgs e) {
            Debug.WriteLine("Произошел вызов onRootTap()");
            _last_focused_element?.Unfocus();
        }
    }
}