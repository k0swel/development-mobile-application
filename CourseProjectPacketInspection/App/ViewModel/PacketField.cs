using CommunityToolkit.Mvvm.ComponentModel;
using System.Net;
using System.Buffers.Binary;

namespace App.ViewModel;

public sealed class PacketField(int start, int end, string caption) : ObservableObject
{
    public int Start { get; } = start;
    public int End { get; } = end;
    public string Caption { get; } = $"{start:X4}–{end - 1:X4}   {caption}";
    private bool _active;
    public bool Active
    {
        get => _active;
        set => SetProperty(ref _active, value);
    }

    public static List<PacketField> Decode(byte[] bytes, IReadOnlyList<ByteRange> layers)
    {
        var fields = new List<PacketField>();
        foreach (var layer in layers)
        {
            int pos = layer.Start;
            int left() => layer.End - pos;
            int Word() => BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(pos, 2));

            void Add(string name, int size, string? value = null)
            {
                if (size <= 0 || left() <= 0) return;
                if (size > left())
                {
                    value = "неполное поле";
                    size = left();
                }
                var span = bytes.AsSpan(pos, size);
                value ??= size switch
                {
                    1 => span[0].ToString(),
                    2 => Word().ToString(),
                    4 => BinaryPrimitives.ReadUInt32BigEndian(span).ToString(),
                    _ => $"{size} Б"
                };
                fields.Add(new(pos, pos + size, $"{layer.Name}   ·   {name} = {value}"));
                pos += size;
            }
            void Hex(string name, int size) =>
                Add(name, size, left() >= size ? "0x" + Convert.ToHexString(bytes, pos, size) : null);
            void Address(string name, int size, bool mac = false)
            {
                string? value = null;
                if (size > 0 && left() >= size)
                    value = !mac && size is 4 or 16 ? new IPAddress(bytes.AsSpan(pos, size)).ToString()
                        : BitConverter.ToString(bytes, pos, size).Replace('-', ':');
                Add(name, size, value);
            }

            var h = bytes.AsSpan(pos, left());
            switch (layer.Name)
            {
                case "L2 Ethernet":
                    Address("Dst MAC", 6, true);
                    Address("Src MAC", 6, true);
                    Hex("EtherType", 2);
                    break;
                case "L3 IPv4" when h.Length >= 20:
                    Add("Version / IHL", 1, $"{h[0] >> 4} / {(h[0] & 15) * 4} Б");
                    Add("DSCP / ECN", 1, $"{h[1] >> 2} / {h[1] & 3}");
                    Add("Total length", 2);
                    Hex("Identification", 2);
                    Add("Flags / Fragment offset", 2, $"DF={(h[6] >> 6) & 1}, MF={(h[6] >> 5) & 1}, {(Word() & 8191) * 8} Б");
                    Add("TTL", 1);
                    Add("Protocol", 1);
                    Hex("Header checksum", 2);
                    Address("Src IP", 4);
                    Address("Dst IP", 4);
                    Add("Options / Padding", left());
                    break;
                case "L3 IPv6" when h.Length >= 40:
                    var first = BinaryPrimitives.ReadUInt32BigEndian(h);
                    Add("Version / Traffic class / Flow label", 4, $"{first >> 28} / {(first >> 20) & 255} / 0x{first & 0xFFFFF:X5}");
                    Add("Payload length", 2);
                    Add("Next header", 1);
                    Add("Hop limit", 1);
                    Address("Src IP", 16);
                    Address("Dst IP", 16);
                    break;
                case "L3 Arp" when h.Length >= 8:
                    Add("Hardware type", 2);
                    Hex("Protocol type", 2);
                    Add("Hardware size", 1);
                    Add("Protocol size", 1);
                    Add("Opcode", 2);
                    Address("Sender MAC", h[4], true);
                    Address("Sender IP", h[5]);
                    Address("Target MAC", h[4], true);
                    Address("Target IP", h[5]);
                    break;
                case "L4 TCP" when h.Length >= 20:
                    Add("Src port", 2);
                    Add("Dst port", 2);
                    Add("Sequence number", 4);
                    Add("Acknowledgment number", 4);
                    Add("Data offset / Reserved / NS", 1, $"{(h[12] >> 4) * 4} Б / {(h[12] >> 1) & 7} / {h[12] & 1}");
                    string[] names = ["FIN", "SYN", "RST", "PSH", "ACK", "URG", "ECE", "CWR"];
                    byte flags = h[13];
                    Add("Flags", 1, $"0x{flags:X2} " + string.Join(", ", names.Where((_, i) => (flags & (1 << i)) != 0)));
                    Add("Window size", 2);
                    Hex("Checksum", 2);
                    Add("Urgent pointer", 2);
                    Add("Options / Padding", left());
                    break;
                case "L4 UDP":
                    Add("Src port", 2);
                    Add("Dst port", 2);
                    Add("Length", 2);
                    Hex("Checksum", 2);
                    break;
                case "L4 ICMP" when h.Length >= 4:
                    Add("Type", 1);
                    Add("Code", 1);
                    Hex("Checksum", 2);
                    if (h[0] is 0 or 8)
                    {
                        Add("Identifier", 2);
                        Add("Sequence number", 2);
                    }
                    else if (h[0] == 5) Address("Gateway IP", 4);
                    else if (h[0] == 3 && h[1] == 4)
                    {
                        Hex("Unused", 2);
                        Add("Next-hop MTU", 2);
                    }
                    else if (h[0] == 12) Add("Pointer", 1);
                    break;
            }
            Add("Данные", left());
        }
        return fields;
    }
}
