using System.Buffers.Binary;
using System.Net;

namespace Network.L4.ICMP;

public abstract record AbstractICMPHeader : IL4Packet
{
    public string ProtocolName => "ICMP";
    public ReadOnlyMemory<byte> HeaderData { get; set; }
    public ReadOnlyMemory<byte> PayloadData { get; set; }
    public ICMPv4Type Type => (ICMPv4Type)HeaderData.Span[0];
    public byte Code => HeaderData.Span[1];
    public ushort Checksum => BinaryPrimitives.ReadUInt16BigEndian(HeaderData.Span[2..]);

    protected AbstractICMPHeader(ReadOnlySpan<byte> message, int headerSize = 8)
    {
        if (message.Length < headerSize)
            throw new InvalidDataException("Неполный заголовок ICMPv4.");

        var bytes = message.ToArray();
        HeaderData = bytes.AsMemory(0, headerSize);
        PayloadData = bytes.AsMemory(headerSize);
    }

    protected AbstractICMPHeader(ICMPv4Type type, byte code, ushort checksum,
        uint detail, byte[] payload)
    {
        var header = new byte[8];
        header[0] = (byte)type;
        header[1] = code;
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(2), checksum);
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(4), detail);
        HeaderData = header;
        PayloadData = payload.ToArray();
    }
}

public record ICMPV4DestinationUncreachable : AbstractICMPHeader, IL4Packet
{
    public byte[] InternetHeaderAnd64BitsData => PayloadData.ToArray();

    internal ICMPV4DestinationUncreachable(ReadOnlySpan<byte> data) : base(data) { }

    public ICMPV4DestinationUncreachable(byte code, ushort checksum,
        byte[] internet_header_and_64_bits_datagram)
        : base(ICMPv4Type.DestinationUnreachable, code, checksum,
            0, internet_header_and_64_bits_datagram) { }
}

public record ICMPV4TimeExceededMessage : AbstractICMPHeader, IL4Packet
{
    public byte[] InternetHeaderAnd64BitsData => PayloadData.ToArray();

    internal ICMPV4TimeExceededMessage(ReadOnlySpan<byte> data) : base(data) { }

    public ICMPV4TimeExceededMessage(byte code, ushort checksum,
        byte[] internet_header_and_64_bits_datagram)
        : base(ICMPv4Type.TimeExceededMessage, code, checksum,
            0, internet_header_and_64_bits_datagram) { }
}

public record ICMPV4ParameterProblemMessage : AbstractICMPHeader, IL4Packet
{
    public byte Pointer => HeaderData.Span[4];

    internal ICMPV4ParameterProblemMessage(ReadOnlySpan<byte> data) : base(data) { }

    public ICMPV4ParameterProblemMessage(byte code, ushort checksum,
        byte pointer, byte[] internet_header_and_64_bits_datagram)
        : base(ICMPv4Type.ParameterProblemMessage, code, checksum,
            (uint)pointer << 24, internet_header_and_64_bits_datagram) { }
}

public record ICMPV4RedirectMessage : AbstractICMPHeader, IL4Packet
{
    public IPAddress GatewayInternetAddress => new(HeaderData.Span[4..8]);

    internal ICMPV4RedirectMessage(ReadOnlySpan<byte> data) : base(data) { }

    public ICMPV4RedirectMessage(byte code, ushort checksum,
        IPAddress ip, byte[] internet_header)
        : base(ICMPv4Type.RedirectMessage, code, checksum,
            BinaryPrimitives.ReadUInt32BigEndian(ip.GetAddressBytes()), internet_header) { }
}

public record ICMPV4EchoMessage : AbstractICMPHeader, IL4Packet
{
    public ushort Identifier => BinaryPrimitives.ReadUInt16BigEndian(HeaderData.Span[4..]);
    public ushort SequenceNumber => BinaryPrimitives.ReadUInt16BigEndian(HeaderData.Span[6..]);

    internal ICMPV4EchoMessage(ReadOnlySpan<byte> data) : base(data) { }

    public ICMPV4EchoMessage(byte code, ushort checksum,
        ushort identifier, ushort sequence_number, byte[] payload)
        : base(ICMPv4Type.EchoMessage, code, checksum,
            ((uint)identifier << 16) | sequence_number, payload) { }
}

public record ICMPV4ReplyMessage : AbstractICMPHeader, IL4Packet
{
    public ushort Identifier => BinaryPrimitives.ReadUInt16BigEndian(HeaderData.Span[4..]);
    public ushort SequenceNumber => BinaryPrimitives.ReadUInt16BigEndian(HeaderData.Span[6..]);

    internal ICMPV4ReplyMessage(ReadOnlySpan<byte> data) : base(data) { }

    public ICMPV4ReplyMessage(byte code, ushort checksum,
        ushort identifier, ushort sequence_number, byte[] payload)
        : base(ICMPv4Type.ReplyMessage, code, checksum,
            ((uint)identifier << 16) | sequence_number, payload) { }
}

public record ICMPV4UnknownMessage : AbstractICMPHeader, IL4Packet
{
    public ICMPV4UnknownMessage(ReadOnlySpan<byte> data) : base(data, 4) { }
    public ICMPV4UnknownMessage() : this(new byte[] { 255, 255, 0, 0 }) { }
}
