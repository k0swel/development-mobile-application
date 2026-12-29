using CommunityToolkit.Mvvm.ComponentModel;

namespace App.ViewModel;

public sealed record ByteRange(string Name, int Start, int End, Color Tint)
{
    public string Caption => $"{Name}  {Start:X4}–{End - 1:X4}";

    public static IReadOnlyList<ByteRange> ForPacket(Network.NetworkPacket packet)
    {
        var ranges = new List<ByteRange>(4);
        int offset = 0;
        void Add(string name, int length, string color)
        {
            int end = offset + Math.Min(length, packet.FrameBytes.Length - offset);
            if (end <= offset) return;
            ranges.Add(new(name, offset, end, Color.FromArgb(color)));
            offset = end;
        }

        Add("L2 Ethernet", packet.L2.HeaderData.Length, "#83C5FF");
        if (packet.L3 is { } l3)
        {
            Add($"L3 {l3.ProtocolBase}", l3.HeaderData.Length, "#79E2B5");
            if (packet.L4 is { } l4)
                Add($"L4 {l4.ProtocolName}", l4.HeaderData.Length, "#FFD080");
        }
        Add("Остаток", packet.FrameBytes.Length - offset, "#DFE5F0");
        return ranges;
    }
}

public sealed class HexSymbol(byte value, int index, ByteRange range, PacketField field) : ObservableObject
{
    public PacketField Field { get; } = field;
    public Color Tint { get; } = range.Tint;
    public int Index { get; } = index;
    public string Symbol { get; } = value.ToString("X2");
    public string Ascii { get; } = value is >= 32 and <= 126 ? ((char)value).ToString() : ".";

    private bool _isHovered;
    public bool IsHovered
    {
        get => _isHovered;
        set => SetProperty(ref _isHovered, value);
    }

    public override string ToString() => $"{Symbol} ";
}

public sealed record PacketHexRow(string Offset, HexSymbol[] Hex)
{
    public static IEnumerable<PacketHexRow> Format(byte[] bytes, IReadOnlyList<ByteRange> ranges, IReadOnlyList<PacketField> fields)
    {
        int current = 0, field = 0;
        for (int offset = 0; offset < bytes.Length; offset += 16)
        {
            var row = new HexSymbol[Math.Min(16, bytes.Length - offset)];
            for (int i = 0; i < row.Length; i++)
            {
                int position = offset + i;
                while (position >= ranges[current].End) current++;
                while (position >= fields[field].End) field++;
                row[i] = new HexSymbol(bytes[position], i, ranges[current], fields[field]);
            }

            yield return new PacketHexRow(offset.ToString("X4"), row);
        }
    }
}
