using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;


namespace Network.L4.ICMP.Parsers
{
    public class DestinationUnreachableParser : IIcmpHeaderParser
    {
        public bool CanParse(byte Type, byte Code)
        {
            if ((Type == (byte)ICMPv4Type.DestinationUnreachable) && (Enum.IsDefined(typeof(ICMPV4UnreachableCode), Code)))
            {
                return true;
            }
            return false;
        }
        public AbstractICMPHeader Parse(ReadOnlySpan<byte> data)
            => new ICMPV4DestinationUncreachable(data);
    }
}
