using App.Model;
using Network;
using Network.L3;
using PacketDotNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace App.ViewModel
{
    public class NetworkPacketViewModel
    {
        private NetworkPacket _packet { get; set; }
        private uint _number { get; }
        private PacketAnalyzerViewModule _parent { get; set; }
        public string? Source {
            get {
                if (_packet.L3 is not null)
                {
                    return (_packet.L3.SourceAddress);
                }
                else {
                    return _packet.L2.SourceHardwareAddress?.ToString();
                }
            }
        }
        public string? Destination
        {
            get
            {
                if (_packet.L3 is not null)
                {
                    return (_packet.L3.DestinationAddress);
                }
                else
                {
                    return _packet.L2.DestinationHardwareAddress?.ToString();
                }
            }
        }
        public string? Protocol
        {
            get
            {
                if (_packet.L4 is not null) {
                    return (_packet.L4).ProtocolName;
                }
                else  if (_packet.L3 is not null)
                {
                    return (_packet.L3).ProtocolBase.ToString();
                }
                else
                {
                    return _packet.L2.Type.ToString();
                }
            }
        }
        public bool IsIcmpV4 => _packet.L3 is IPv4L3 { Protocol: ProtocolType.Icmp };

        public string HexTitle => $"Пакет №{Number}  ·  {RawPacket.Length} Б";
        private IReadOnlyList<ByteRange>? _ranges;
        public IReadOnlyList<ByteRange> Layers => _ranges ??= ByteRange.ForPacket(_packet);
        private List<PacketField>? _fields;
        public List<PacketField> Fields => _fields ??= PacketField.Decode(RawPacket, Layers);
        public IEnumerable<PacketHexRow> HexRows => PacketHexRow.Format(RawPacket, Layers, Fields);

        public byte[] RawPacket {
            get {
                return _packet.FrameBytes;
            }
        }
        public string? Time {
            get {
                Debug.WriteLine($"{_packet.CaptureTime}");
                return $"{_packet.CaptureTime:F4}";
            }
        }
        public string Number {
            get {
                return $"{_number}";
            }
        }
        public NetworkPacketViewModel(NetworkPacket packet, uint number, PacketAnalyzerViewModule parent) {
            _packet = packet;
            _parent = parent;
            _number = number;
        }
    }
}
