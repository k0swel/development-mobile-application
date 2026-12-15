using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Batch;

public record Options(string Output, string Format = "keep", int Width = 0, int Height = 0,
    int Rotation = 0, bool Mirror = false, bool Preserve = false,
    string Compression = "lzw", int Quality = 90, int Jobs = 2, string Prefix = "")
{
    public void Validate()
    {
        if (Format is not ("keep" or "png" or "jpg" or "bmp" or "tiff") ||
            Rotation is not (0 or 90 or 180 or 270) || Compression is not ("none" or "lzw" or "zip"))
            throw new ArgumentException("Проверьте формат, угол поворота и сжатие TIFF.");
        if (Width is < 0 or > 32000 || Height is < 0 or > 32000 ||
            Jobs is < 1 or > 32 || Quality is < 1 or > 100)
            throw new ArgumentException("Размеры 0–32000, потоки 1–32, качество JPEG 1–100.");
        if (string.IsNullOrWhiteSpace(Output) || Prefix.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("Проверьте папку вывода и префикс.");
    }
}

public record Item(string Source, string? Name = null);
public record Result(string Source, string? Target, long Before, long After, TimeSpan Time, string? Error)
{
    public static string Sizes(long before, long after) =>
        $"{before:N0} → {after:N0} Б   .   " + (before == 0 ? "—" : $"{(double)after / before:P1}");
    public override string ToString() => Path.GetFileName(Source) + "  →  " +
        (Error ?? $"{Path.GetFileName(Target)}   {Sizes(Before, After)}") + $"   ·   {Time.TotalSeconds:F2} с";
}

public record Report(Result[] Rows, TimeSpan Elapsed)
{
    public int Failed => Rows.Count(x => x.Error != null);
    public override string ToString() =>
        $"Готово {Rows.Length-Failed}   .   Ошибок {Failed}   .   " +
        Result.Sizes(Rows.Where(x => x.Error == null).Sum(x => x.Before), Rows.Sum(x => x.After)) +
        $"   .   {Elapsed.TotalSeconds:F2} с";
}

public static class Processor
{
    public static bool Supported(string path) => Path.GetExtension(path).ToLowerInvariant()
        is ".tif" or ".tiff" or ".jpg" or ".jpeg" or ".png" or ".bmp";

    public static Task<Report> RunAsync(Item[] items, Options options, IProgress<Result>? progress = null,
        CancellationToken token = default) => Task.Run(() =>
    {
        options.Validate();
        var clock = Stopwatch.StartNew();
        var dir = Directory.CreateDirectory(options.Output).FullName;
        var rows = new Result?[items.Length];
        var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var targets = items.Select(item =>
        {
            string stem = options.Prefix + (item.Name ?? Path.GetFileNameWithoutExtension(item.Source));
            if (string.IsNullOrWhiteSpace(stem) || stem.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException("Недопустимое имя файла.");
            string ext = options.Format == "keep" ? Path.GetExtension(item.Source) : "." + options.Format;
            string dest = Path.Combine(dir, stem + ext);
            for (int n = 2; File.Exists(dest) || Directory.Exists(dest) || !reserved.Add(dest); n++)
                dest = Path.Combine(dir, $"{stem} ({n}){ext}");
            return dest;
        }).ToArray();

        Parallel.For(0, items.Length, new ParallelOptions { MaxDegreeOfParallelism = options.Jobs }, (i, state) =>
        {
            if (token.IsCancellationRequested) { state.Stop(); return; }
            var row = Process(items[i].Source, targets[i], options, token);
            rows[i] = row;
            progress?.Report(row);
        });
        return new Report(rows.OfType<Result>().ToArray(), clock.Elapsed);
    });

    private static Result Process(string path, string target, Options o, CancellationToken token)
    {
        var clock = Stopwatch.StartNew();
        var temp = Path.Combine(Path.GetDirectoryName(target)!, Guid.NewGuid() + ".part");
        long before = 0;
        try
        {
            if (!Supported(path)) throw new NotSupportedException("Формат не поддерживается");
            var file = new FileInfo(path);
            before = file.Length;
            var created = file.CreationTimeUtc;
            var modified = file.LastWriteTimeUtc;
            using (var input = File.OpenRead(path))
            using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.ReadWrite))
            {
                var decoder = BitmapDecoder.Create(input, BitmapCreateOptions.PreservePixelFormat |
                    BitmapCreateOptions.IgnoreColorProfile, BitmapCacheOption.OnDemand);
                BitmapEncoder encoder = Path.GetExtension(target).ToLowerInvariant() switch
                {
                    ".tif" or ".tiff" => new TiffBitmapEncoder { Compression = o.Compression switch
                    {
                        "none" => TiffCompressOption.None, "zip" => TiffCompressOption.Zip,
                        _ => TiffCompressOption.Lzw
                    }},
                    ".png" => new PngBitmapEncoder(),
                    ".jpg" or ".jpeg" => new JpegBitmapEncoder { QualityLevel = o.Quality },
                    ".bmp" => new BmpBitmapEncoder(),
                    _ => throw new NotSupportedException()
                };
                if (decoder.Frames.Count > 1 && encoder is not TiffBitmapEncoder)
                    throw new InvalidOperationException("Для многостраничного файла выберите TIFF");
                foreach (var frame in decoder.Frames)
                {
                    token.ThrowIfCancellationRequested();
                    BitmapSource image = frame;
                    if (o.Rotation != 0) image = new TransformedBitmap(image, new RotateTransform(o.Rotation));
                    if (o.Mirror) image = new TransformedBitmap(image, new ScaleTransform(-1, 1));
                    double scale = Math.Min(o.Width == 0 ? 1 : (double)o.Width / image.PixelWidth,
                                            o.Height == 0 ? 1 : (double)o.Height / image.PixelHeight);
                    if (scale < 1)
                        image = new TransformedBitmap(image, new ScaleTransform(
                            Math.Max(scale, 1d / image.PixelWidth), Math.Max(scale, 1d / image.PixelHeight)));
                    encoder.Frames.Add(BitmapFrame.Create(image, null, null, null));
                }
                encoder.Save(output);
            }
            token.ThrowIfCancellationRequested();
            long after = new FileInfo(temp).Length;
            if (o.Preserve)
            {
                File.SetCreationTimeUtc(temp, created);
                File.SetLastWriteTimeUtc(temp, modified);
            }
            File.Move(temp, target);
            return new(path, target, before, after, clock.Elapsed, null);
        }
        catch (Exception ex)
        {
            try { File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            return new(path, null, before, 0, clock.Elapsed,
                ex is OperationCanceledException ? "Отменено" : ex.Message);
        }
    }
}
