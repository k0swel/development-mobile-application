using PacketDotNet;
using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L4
{
    public record TCPL4: IL4Packet {
        public ushort SourcePort { get; init; }
        public ushort DestinationPort { get; init; }
        public ushort WindowSize { get; init; }
        public ushort Checksum { get; init; }
        public uint SequenceNumber { get; init; }
        public uint AcknowledgmentNumber { get; init; }
        private byte[] _payloadData { get; }
        private byte[] _headerData { get; }
        public string ProtocolName => "TCP";
        public ReadOnlyMemory<byte> PayloadData => _payloadData;
        public ReadOnlyMemory<byte> HeaderData => _headerData;
        public TCPL4(ushort sourcePort, ushort destinationPort, ushort windowSize, ushort checksum, uint sequenceNumber, uint acknowledgmentNumber, byte[] _payload_Data, byte[] _header_Data) {
            SourcePort = sourcePort;
            DestinationPort = destinationPort;
            WindowSize = windowSize;
            Checksum = checksum;
            SequenceNumber = sequenceNumber;
            AcknowledgmentNumber = acknowledgmentNumber;
            _payloadData = _payload_Data;
            _headerData = _header_Data;
        }
        public TCPL4(TcpPacket packet) {
            this.SourcePort = packet.SourcePort;
            this.DestinationPort = packet.DestinationPort;
            this.WindowSize =  packet.WindowSize;
            this.Checksum =  packet.Checksum;
            this.SequenceNumber =  packet.SequenceNumber;
            this.AcknowledgmentNumber = packet.AcknowledgmentNumber;
            this._payloadData =  packet.PayloadData;
            this._headerData = packet.HeaderData;
        }
    };

}
