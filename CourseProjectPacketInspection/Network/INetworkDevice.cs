using System;
using System.Collections.Generic;
using System.Text;

namespace Network
{
    public interface INetworkDevice
    {
        public event Action<NetworkPacket>? PacketReceived;
        public void StartSniffing();
        public void SavePacketsToFile(string path, IEnumerable<byte[]> packets);
        public void StopSniffing();
    }
}
