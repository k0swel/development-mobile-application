using Network.L4.Parser;
using PacketDotNet;
using Network.L4.Parser;
using Network.L3;
using Network.L4;
public class TcpParser : IParserL4
{
    public bool CanParse(ProtocolType ether_type)
    {
        if (ether_type == ProtocolType.Tcp)
        {
            return true;
        }
        return false;
    }
    public IL4Packet Parse(ReadOnlyMemory<byte> PayloadData)
    {
        var tcp = new TcpPacket(new(PayloadData.ToArray()));
        return new TCPL4(tcp);
    }
}