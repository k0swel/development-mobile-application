using Network.L3;
using Network.L4;
using PacketDotNet;
using PacketDotNet.Lldp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;

namespace Network
{
    
    public record NetworkPacket
    {
        public byte[] FrameBytes { get; }
        public EthernetPacket L2 { get; init; }
        public IL3Packet? L3 { get; init; }
        public IL4Packet? L4 { get; init; }
        public string Protocol => L3?.Protocol?.ToString() ?? L2.Type.ToString();
        private double _capture_time { get; set; }
        public double CaptureTime { get => _capture_time; set => _capture_time = value; }
        
        public NetworkPacket(byte[] frameBytes, EthernetPacket l2, IL3Packet? l3, IL4Packet? l4) {
            FrameBytes = frameBytes;
            L2 = l2;
            L3 = l3;
            L4 = l4;
        }

    }
}
