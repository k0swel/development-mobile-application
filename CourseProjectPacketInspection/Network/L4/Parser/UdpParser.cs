using Network.L4.Parser;
using PacketDotNet;
using Network.L4.Parser;
using Network.L3;
using Network.L4;
public class UdpParser : IParserL4
{
    public bool CanParse(ProtocolType ether_type)
    {
        if (ether_type == ProtocolType.Udp)
        {
            return true;
        }
        return false;
    }
    public IL4Packet Parse(ReadOnlyMemory<byte> PayloadData)
    {
        var udp = new UdpPacket(new(PayloadData.ToArray()));
        return new UDPL4(udp);
    }
}