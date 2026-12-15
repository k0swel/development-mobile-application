using Common;
using FileValidator;

namespace WebInterface.ViewModel;
public class ViewModelMainPage
{
    public FileCollection files { get; } = new();
    private readonly FileImageValidator validator = new();

    public async Task<bool> AddAsync(string path)
    {
        try
        {
            if (!Batch.Processor.Supported(path) ||
                !await Task.Run(() => validator.IsCorrect(new FileInfo(path)).Result)) return false;
            return files.Add(new FileInformation(path)).Error == null;
        }
        catch (Exception) { return false; }
    }
}
