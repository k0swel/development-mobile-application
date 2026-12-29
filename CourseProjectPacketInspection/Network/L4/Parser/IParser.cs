using Network.L3;
using Network.L3.ARP;
using PacketDotNet;
using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L4.Parser
{
    public interface IParserL4
    {
        public bool CanParse(ProtocolType protocol);
        public IL4Packet Parse(ReadOnlyMemory<byte> PayloadData);
    }
}
