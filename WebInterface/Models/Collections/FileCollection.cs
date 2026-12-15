using System.Collections.ObjectModel;
using Common;

public enum FileCollectionErrors { AlreadyExists, NotExists }

public class FileCollection
{
    private readonly ObservableCollection<FileInformation> items = new();
    public ReadOnlyObservableCollection<FileInformation> files { get; }
    public FileCollection() => files = new(items);

    private FileInformation? Find(FileInformation file) => items.FirstOrDefault(f =>
        string.Equals(f.FullName, file.FullName, StringComparison.OrdinalIgnoreCase));

    public Result<FileCollectionErrors> Add(FileInformation file)
    {
        if (Find(file) != null) return Result<FileCollectionErrors>.Failure(FileCollectionErrors.AlreadyExists);
        items.Add(file);
        return Result<FileCollectionErrors>.Success();
    }
    public Result<FileCollectionErrors> Remove(FileInformation file)
    {
        if (Find(file) is not { } found) return Result<FileCollectionErrors>.Failure(FileCollectionErrors.NotExists);
        items.Remove(found);
        return Result<FileCollectionErrors>.Success();
    }
}
