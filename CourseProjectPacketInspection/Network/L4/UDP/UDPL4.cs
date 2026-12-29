using PacketDotNet;
using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L4
{
    public record UDPL4 : IL4Packet
    {
        public ushort SourcePort { get; }
        public ushort DestinationPort { get; }
        public ushort Checksum { get; }
        private byte[] _payloadData { get; }
        private byte[] _headerData { get; }
        private UdpPacket? _original { get; init; }
        public string ProtocolName => "UDP";
        public ReadOnlyMemory<byte> PayloadData => _payloadData;
        public ReadOnlyMemory<byte> HeaderData => _headerData;
        public UDPL4(ushort sourcePort, ushort destinationPort, ushort checksum, byte[] _payload_Data, byte[] _header_Data)
        {
            SourcePort = sourcePort;
            DestinationPort = destinationPort;
            Checksum = checksum;
            _payloadData = _payload_Data;
            _headerData = _header_Data;
        }
        public UDPL4(UdpPacket packet)
        {
            this.SourcePort = packet.SourcePort;
            this.DestinationPort = packet.DestinationPort;
            this.Checksum = packet.Checksum;
            this._payloadData = packet.PayloadData;
            this._headerData = packet.HeaderData;
            _original = packet;
        }
        public string? PrintHex() => _original?.PrintHex();
    };

}
