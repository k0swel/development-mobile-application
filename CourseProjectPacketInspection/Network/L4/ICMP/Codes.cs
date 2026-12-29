using System;
using System.Collections.Generic;
using System.Text;

namespace Network.L4.ICMP
{
    public enum ICMPV4UnreachableCode: byte {
        NetUnreachable = 0x00,
        HostUnreachable = 0x01,
        ProtocolUnreachable = 0x02,
        PortUnreachable = 0x03,
        FragmentationNeeded = 0x04,
        SourceRouteFailed = 0x05
    }
    public enum ICMPV4TimeExceededMessageCode: byte
    {
        TimeExceededInTransmit=0x00,
        FragmentReassemblyExceeded=0x01,
    }
    public enum ICMPV4ParameterProblemMessageCode: byte
    {
        ParameterProblemMessage=0x00,
    }
    public enum ICMPV4RedirectMessageCodes: byte
    {
        RedirectDatagramsForTheNetwork=0x00,
        RedirectDatagramsForTheHost=0x01,
        RedirectDatagramsForTheTOSAndNetwork=0x02,
        RedirectDatagramsForTheTOSANDHost=0x03
    }
    public enum EchoMessageCode: byte
    {
        Single=0x00
    }
    public enum ReplyMessageCode: byte
    {
        Single = 0x00
    }
    public enum ICMPV4UnknownCode : byte {
        Unknown = 0xff
    }
}
