using Network.L4;
using Network.L4.ICMP;
using Network.L4.ICMP.Parsers;
using Network.L4.Parser;
using PacketDotNet;
using System;
using System.Collections.Generic;
using System.Text;
public class IcmpParser: IParserL4
{
    private static readonly List<IIcmpHeaderParser> _parsers = new() {
        new EchoParser(), new ParameterProblemParser(), new RedirectParser(), new ReplyParser(), new TimeExceededParser(), new DestinationUnreachableParser()
    };
    public bool CanParse(ProtocolType protocol) {
        if (protocol == ProtocolType.Icmp) {
            return true;
        }
        return false;
    }
    public IL4Packet Parse(ReadOnlyMemory<byte> Data) {
        if (Data.Length < 4) throw new InvalidDataException("Неполный заголовок ICMPv4.");
        byte Type = Data.ToArray()[0];
        byte Code = Data.ToArray()[1];
        var icmp_vendor = new IcmpV4Packet(new(Data.ToArray()));
        foreach (var parser in _parsers) {
            if (parser.CanParse(Type, Code)) {
                var icmp_packet = parser.Parse(Data.ToArray()) with { HeaderData = icmp_vendor.HeaderData, PayloadData = icmp_vendor.PayloadData };
                return icmp_packet;
            }
        }

        return new ICMPV4UnknownMessage(Data.ToArray()) with { HeaderData = icmp_vendor.HeaderData, PayloadData = icmp_vendor.PayloadData };
    }
}


