using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L4
{
    public interface IL4Packet
    {
        public abstract ReadOnlyMemory<byte> HeaderData { get; }
        public abstract ReadOnlyMemory<byte> PayloadData { get; }
        public abstract string ProtocolName { get; }
    }
}
