using Network.L3.Parser;
using PacketDotNet;
using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L3
{
    public interface IL3Packet
    {
        public abstract ReadOnlyMemory<byte> HeaderData { get; }
        public abstract ReadOnlyMemory<byte>? PayloadData { get; }
        public abstract ProtocolType? Protocol { get; } // нижележащий протокол
        public abstract EthernetType ProtocolBase { get; } // текущий протокол
        public abstract string SourceAddress { get; }
        public abstract string DestinationAddress { get; }
    }
}
