using Network.L3.ARP;
using PacketDotNet;
using PacketDotNet.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Network.L3.Parser
{
    public class Ip4Parser: IParserL3
    {
        public bool CanParse(PacketDotNet.EthernetType ether_type) {
            if (ether_type == PacketDotNet.EthernetType.IPv4) {
                return true;
            }
            return false;
        }
        public IL3Packet Parse(byte[] PayloadData) {
            Debug.WriteLine("test2");
            var ip4 = new IPv4Packet(new(PayloadData));
            Debug.WriteLine("test3");
            return new IPv4L3(ip4);
        }
    }
}
