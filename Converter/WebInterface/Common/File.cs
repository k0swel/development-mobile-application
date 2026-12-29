using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace Common;

public class FileInformation : INotifyPropertyChanged {
    private bool isvisible;
    public bool IsVisible { get => isvisible; set {
            if (isvisible == value) return;
            isvisible = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsHidden));
        } }
    public bool IsHidden
    {
        get => !isvisible; set
        {
            if (isvisible == !value) return;
            isvisible = !value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsVisible));
        }
    }
    public string Name { get { return this.File.Name; } }
    public string Extension { get { return this.File.Extension; } }
    public string FullName { get { return this.File.FullName; } }
    private System.IO.FileInfo File { get; set; }
    public FileInformation(string path) {
        File = new(path);
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    public void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
};