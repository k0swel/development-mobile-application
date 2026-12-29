using PacketDotNet;
using System;
using System.Net;

namespace Network.L3
{
    public record IPv4L3 : IL3Packet
    {
        private readonly IPv4Packet _original_packet;

        public IPv4L3(IPv4Packet o)
        {
            _original_packet = o ?? throw new ArgumentNullException(nameof(o));
        }

        public IPVersion Version => _original_packet.Version;
        public int Ihl => _original_packet.HeaderLength;
        public int DscpEcn => _original_packet.TypeOfService;
        public int TotalLength => _original_packet.TotalLength;
        public ushort Id => _original_packet.Id;
        public bool Reserved => (_original_packet.FragmentFlags & 0b100) != 0;
        public bool DontFragment => (_original_packet.FragmentFlags & 0b010) != 0;
        public bool MoreFragments => (_original_packet.FragmentFlags & 0b001) != 0;
        public int FragmentOffset => _original_packet.FragmentOffset;
        public int TimeToLive => _original_packet.TimeToLive;
        public ProtocolType? Protocol => _original_packet.Protocol;
        public ushort Checksum => _original_packet.Checksum;

        public string SourceAddress => _original_packet.SourceAddress.ToString();
        public string DestinationAddress => _original_packet.DestinationAddress.ToString();
        public EthernetType ProtocolBase { get; init; } = EthernetType.IPv4;


        public ReadOnlyMemory<byte> HeaderData
            => _original_packet.HeaderData;

        public ReadOnlyMemory<byte>? PayloadData
        {
            get => _original_packet.PayloadPacket?.Bytes ?? _original_packet.PayloadData;
        }

        public override string ToString() => _original_packet.ToString();
        public string PrintHex() => _original_packet.PrintHex();
        public ushort CalculateIPChecksum() => _original_packet.CalculateIPChecksum();
    }
}