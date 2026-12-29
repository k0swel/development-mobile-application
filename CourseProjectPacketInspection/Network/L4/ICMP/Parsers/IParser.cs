using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L4.ICMP.Parsers
{
    internal interface IIcmpHeaderParser
    {
        public bool CanParse(byte type, byte code);
        public AbstractICMPHeader Parse(ReadOnlySpan<byte> data);
    }
}
