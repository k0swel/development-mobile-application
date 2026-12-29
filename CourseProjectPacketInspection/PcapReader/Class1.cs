using Network;
using Network.L2.Parser;
using PacketDotNet;
using SharpPcap;
using SharpPcap.LibPcap;

namespace PcapReader;

public static class PcapReader
{
    public static List<NetworkPacket> ReadAll(string path)
    {
        using var reader = new CaptureFileReaderDevice(path);
        reader.Open(new DeviceConfiguration());
        if (reader.LinkType != LinkLayers.Ethernet)
            throw new InvalidDataException("Поддерживаются только файлы PCAP с кадрами Ethernet.");

        var packets = new List<NetworkPacket>();
        DateTime? start = null;
        while (true)
        {
            var status = reader.GetNextPacket(out var capture);
            if (status == GetPacketStatus.NoRemainingPackets)
                return packets;
            if (status != GetPacketStatus.PacketRead)
                throw new InvalidDataException($"Ошибка чтения PCAP после {packets.Count} пакетов ({status}).");

            var time = capture.Header.Timeval.Date;
            start ??= time;
            var packet = ParserL2.Parse(capture.Data.ToArray());
            if (packet == null) continue;
            packet.CaptureTime = (time - start.Value).TotalSeconds;
            packets.Add(packet);
        }
    }
}
