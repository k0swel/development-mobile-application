using Batch;
using CommandLine;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

return await Parser.Default
    .ParseArguments<CliOptions>(args)
    .MapResult(
        RunAsync,
        errors => Task.FromResult(
            errors.All(e => e is HelpRequestedError or VersionRequestedError)
                ? 0 : 2)
    );

static async Task<int> RunAsync(CliOptions cli)
{
    try
    {
        var options = new Options(
            Output: cli.Output,
            Format: cli.Format.ToLowerInvariant(),
            Width: cli.Width,
            Height: cli.Height,
            Rotation: cli.Rotation,
            Mirror: cli.Mirror,
            Preserve: cli.Preserve,
            Compression: cli.Compression.ToLowerInvariant(),
            Quality: cli.Quality,
            Jobs: cli.Jobs,
            Prefix: cli.Prefix
        );

        options.Validate();

        var files = GetFiles(cli.Inputs, cli.Recursive);

        if (files.Length == 0)
            throw new ArgumentException("Нет входных изображений.");

        using var cancellation = new CancellationTokenSource();

        void OnCancel(object? sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            cancellation.Cancel();
        }

        Console.CancelKeyPress += OnCancel;

        try
        {
            var report = await Processor.RunAsync(
                files,
                options,
                new ConsoleProgress(),
                cancellation.Token
            );

            Console.WriteLine(report);

            if (cancellation.IsCancellationRequested)
                return 130;

            return report.Failed > 0 ? 1 : 0;
        }
        finally
        {
            Console.CancelKeyPress -= OnCancel;
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex.Message);
        return 2;
    }
}

static Item[] GetFiles(IEnumerable<string> inputs, bool recursive)
{
    var paths = new HashSet<string>(
        StringComparer.OrdinalIgnoreCase
    );

    var searchOptions = new EnumerationOptions
    {
        RecurseSubdirectories = recursive,
        AttributesToSkip = FileAttributes.ReparsePoint,
        IgnoreInaccessible = false
    };

    foreach (var input in inputs)
    {
        string path = Path.GetFullPath(input);

        if (Directory.Exists(path))
        {
            var files = Directory
                .EnumerateFiles(path, "*", searchOptions)
                .Where(Processor.Supported);

            paths.UnionWith(files);
        }
        else
        {
            paths.Add(path);
        }
    }

    return paths.Select(path => new Item(path)).ToArray();
}

sealed class ConsoleProgress : IProgress<Result>
{
    public void Report(Result result)
    {
        Console.WriteLine($"{result.Source} | {result}");
    }
}

public sealed class CliOptions
{
    [Value(0, Required = true,
        HelpText = "Входные файлы или директории")]
    public IEnumerable<string> Inputs { get; set; } = [];

    [Option('o', "out", Required = true,
        HelpText = "Директория сохранения")]
    public string Output { get; set; } = string.Empty;

    [Option('w', "width", Default = 0,
        HelpText = "Максимальная ширина изображения")]
    public int Width { get; set; }

    [Option("height", Default = 0,
        HelpText = "Максимальная высота изображения")]
    public int Height { get; set; }

    [Option('r', "rotate", Default = 0,
        HelpText = "Угол поворота: 0, 90, 180, 270")]
    public int Rotation { get; set; }

    [Option('f', "format", Default = "keep",
        HelpText = "Формат: keep, jpg, png, bmp, tiff")]
    public string Format { get; set; } = "keep";

    [Option('q', "quality", Default = 90,
        HelpText = "Качество JPEG (1–100)")]
    public int Quality { get; set; }

    [Option('c', "compression", Default = "lzw",
        HelpText = "Сжатие TIFF: none, lzw, zip")]
    public string Compression { get; set; } = "lzw";

    [Option('j', "jobs", Default = 2,
        HelpText = "Количество параллельных задач (1–32)")]
    public int Jobs { get; set; }

    [Option('p', "prefix", Default = "",
        HelpText = "Префикс имени файла")]
    public string Prefix { get; set; } = string.Empty;

    [Option("mirror",
        HelpText = "Зеркальное отражение")]
    public bool Mirror { get; set; }

    [Option("preserve",
        HelpText = "Сохранить дату и время файлов")]
    public bool Preserve { get; set; }

    [Option("recursive",
        HelpText = "Обрабатывать вложенные директории")]
    public bool Recursive { get; set; }
}