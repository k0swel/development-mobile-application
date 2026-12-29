using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L4.ICMP
{
    public enum ICMPv4Type {
        DestinationUnreachable = 0x03,
        TimeExceededMessage = 0x0B,
        ParameterProblemMessage = 0x0C,
        RedirectMessage = 0x05,
        EchoMessage = 0x08,
        ReplyMessage = 0x00,
        UnknownMessage = 0xFF,
    }
}
