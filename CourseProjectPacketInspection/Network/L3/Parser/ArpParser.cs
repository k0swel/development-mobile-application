using Network.L3;
using Network.L3.ARP;
using Network.L3.Parser;
using PacketDotNet;

public class ArpParser : IParserL3
{
    public bool CanParse(EthernetType ether_type)
    {
        if (ether_type == EthernetType.Arp)
        {
            return true;
        }
        return false;
    }
    public IL3Packet Parse(byte[] PayloadData)
    {
        var arp = new ArpPacket(new(PayloadData.ToArray()));
        var header_data = arp.HeaderData;
        var payload_data = arp.PayloadData;
        return new ARPL3(header_data, payload_data ?? null);
    }
}