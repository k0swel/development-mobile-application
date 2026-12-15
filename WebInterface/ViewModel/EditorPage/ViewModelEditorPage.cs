using Batch;
using Common;

namespace WebInterface.ViewModel;
public sealed class ViewModelEditorPage
{
    public FileCollection Files { get; set; } = new();
    public Task<Report> ProcessAsync(IEnumerable<FileInformation> selected, Options settings,
        IProgress<Batch.Result> progress, CancellationToken token)
    {
        var items = selected.Select(f => new Item(f.FullName, f.OutputName)).ToArray();
        return Processor.RunAsync(items, settings, progress, token);
    }
}
