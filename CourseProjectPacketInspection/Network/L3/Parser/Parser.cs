using Network.L3.ARP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L3.Parser
{
    public interface IParserL3 {
        public bool CanParse(PacketDotNet.EthernetType ether_type);
        public IL3Packet Parse(byte[] PayloadData);
    }

}
