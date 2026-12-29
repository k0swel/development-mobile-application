using Network.L3;
using Network.L3.ARP;
using Network.L3.Parser;
using Network.L4;
using Network.L4.Parser;
using PacketDotNet;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Network.L2.Parser
{
    public static class ParserL2
    {
        // Обрабатывает только Ethernet
        private static IL3Packet? ParseL3(byte[] Data, EthernetType type) {
            List<IParserL3> _l3_parsers = new() { new Ip4Parser(), new ArpParser(), new Ip6Parser() };
            foreach (var parser in _l3_parsers) {
                if (parser.CanParse(type) == true) { return parser.Parse(Data); }
            }
            return null;
        }
        private static IL4Packet? ParseL4(byte[] PayloadData, ProtocolType? protocol)
        {
            if (PayloadData is null || protocol is null) return null;
            List<IParserL4> _l4_parsers = new() { new IcmpParser(), new TcpParser(), new UdpParser() };
            foreach (var parser in _l4_parsers)
            {
                if (parser?.CanParse(protocol.Value) == true) { return parser.Parse(PayloadData); }
            }
            return null;
        }
        public static NetworkPacket? Parse(ReadOnlyMemory<byte> Data) {
            var frameBytes = Data.ToArray();
            var l2 = new EthernetPacket(
                new PacketDotNet.Utils.ByteArraySegment(frameBytes)
                );
            if (l2 == null) return null;
            IL3Packet? l3 = ParseL3(Data.Slice(l2.HeaderData.Length).ToArray(), l2.Type);
             // Не заставляем PacketDotNet разбирать пустую нагрузку IPv4.
            IL4Packet? l4 = l3 is IPv4L3 ip && ip.TotalLength <= ip.Ihl * 4
                ? null
                : ParseL4(l3?.PayloadData?.ToArray(), l3?.Protocol);
            if (l3 is ARPL3 arp)
            {
                arp.SourceAddress = BitConverter
    .ToString(l2.SourceHardwareAddress.GetAddressBytes())
    .Replace('-', ':');
                arp.DestinationAddress = BitConverter
    .ToString(l2.DestinationHardwareAddress.GetAddressBytes())
    .Replace('-', ':');
            }

            return new NetworkPacket(frameBytes, l2, l3, l4);
        }
    }
}
