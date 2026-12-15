using System.ComponentModel;

namespace Common;

public sealed class FileInformation(string path) : INotifyPropertyChanged
{
    private readonly FileInfo file = new(path);
    public string Name => file.Name;
    public string FullName => file.FullName;
    public string Extension => file.Extension;
    private string stem = Path.GetFileNameWithoutExtension(path);
    public string OutputName
    {
        get => stem;
        set
        {
            if (value == stem) return;
            stem = value;
            PropertyChanged?.Invoke(this, new(nameof(OutputName)));
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
}
