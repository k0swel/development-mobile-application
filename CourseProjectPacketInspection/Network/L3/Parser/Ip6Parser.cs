using Network.L3.ARP;
using PacketDotNet;
using PacketDotNet.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Network.L3.Parser
{
    public class Ip6Parser: IParserL3
    {
        public bool CanParse(PacketDotNet.EthernetType ether_type) {
            if (ether_type == PacketDotNet.EthernetType.IPv6) {
                return true;
            }
            return false;
        }
        public IL3Packet Parse(byte[] PayloadData) {
            var ip6 = new IPv6Packet(new(PayloadData));
            return new IPv6L3(ip6);
        }
    }
}
