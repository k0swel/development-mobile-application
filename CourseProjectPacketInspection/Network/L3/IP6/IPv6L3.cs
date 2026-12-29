using PacketDotNet;
using System;
using System.Net;

namespace Network.L3
{
    public record IPv6L3 : IL3Packet
    {
        private readonly IPv6Packet _original_packet;

        public IPv6L3(IPv6Packet o)
        {
            _original_packet = o ?? throw new ArgumentNullException(nameof(o));
        }

        public IPVersion Version => _original_packet.Version;
        public int Ihl => _original_packet.HeaderLength;
        public int TotalLength => _original_packet.TotalLength;
        public int TimeToLive => _original_packet.TimeToLive;
        public ProtocolType? Protocol => _original_packet.Protocol;

        public string SourceAddress => _original_packet.SourceAddress.ToString();
        public string DestinationAddress => _original_packet.DestinationAddress.ToString();
        public EthernetType ProtocolBase { get; init; } = EthernetType.IPv6;


        public ReadOnlyMemory<byte> HeaderData
            => _original_packet.HeaderData;

        public ReadOnlyMemory<byte>? PayloadData
        {
            get => _original_packet.PayloadPacket?.Bytes ?? _original_packet.PayloadData;
        }

        public override string ToString() => _original_packet.ToString();
        public string PrintHex() => _original_packet.PrintHex();
    }
}