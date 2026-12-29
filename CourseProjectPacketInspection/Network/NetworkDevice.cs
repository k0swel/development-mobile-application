using Network.L2.Parser;
using Network.L4;
using Network.L4.ICMP.Parsers;
using PacketDotNet;
using SharpPcap;
using SharpPcap.LibPcap;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Network
{
    public record NetworkDevice(): INotifyPropertyChanged, INetworkDevice
    {
        public  string? Name { get; init; }
        public  string? Id { get; init; } 
        public ObservableCollection<IPAddressInformation> IpAddress { get; init; } = new();
        public List<IPAddress> DNS_Server { get; init; } = new();
        public List<IPAddress>? DHCP_Server { get; init; } = new();
        public PhysicalAddress MacAddress { get; } = new(new byte[] {0x67,0x67,0x67,0x67,0x67,0x67});
        private ulong total_bytes = 0;
        public event PropertyChangedEventHandler? PropertyChanged;
        public string _current_speed = "0";
        public string CurrentSpeed { get { return _current_speed; } set { _current_speed = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentSpeed))); } } // кбит/сек
        public CancellationTokenSource token = new CancellationTokenSource();
        private double SniffingStartTimeMilliSeconds = 0.0;
        public bool IsSniffing { get; set; }
        public event Action<NetworkPacket>? PacketReceived;
        public NetworkDevice(string name, string id, PhysicalAddress mac, IEnumerable<IPAddressInformation> ip_addresses, IEnumerable<IPAddress> dns_server, IEnumerable<IPAddress>? dhcp_server): this() {
           this.Name = name;
            this.Id = id;
            this.IpAddress = new(ip_addresses);
            this.IpAddress = new(this.IpAddress.OrderBy(x => x.Address.AddressFamily));
            this.DNS_Server = new(dns_server);
            this.MacAddress = mac;
            if (dhcp_server != null)
                this.DHCP_Server = new(dhcp_server);
            else this.DHCP_Server = null;
            Listen(); // снифаем пакеты в отдельном потоке
            Task.Run(() => MeasureSpeed(token.Token)); // измеряем скорость линка
        }
        ~NetworkDevice() {
            StopListening();
            token.Cancel();
        }
        private void Listen() {
            var link = CaptureDeviceList.Instance.FirstOrDefault(d =>
            {
                return d.Name.EndsWith(this.Id ?? "");
            }
            );
            if (link == null) {
                return;
            }
            link.Open(mode: DeviceModes.Promiscuous);
            link.OnPacketArrival += (_, packet) => { var packet_l2_size = packet.Data.Length; total_bytes += Convert.ToUInt64(packet_l2_size); };
            link.StartCapture();
        }
        private void StopListening() {
            var link = CaptureDeviceList.Instance.FirstOrDefault(d => d.Name.EndsWith(this.Id ?? ""));
            if (link == null)
            {
                return;
            }
            link.StopCapture();
        }
        private async void MeasureSpeed(CancellationToken token) {
            while (!token.IsCancellationRequested)
            {
                ulong bytes_one_sec_ago = total_bytes;
                await Task.Delay(1000);
                ulong bytes_now = total_bytes;
                ulong speed = bytes_now - bytes_one_sec_ago;
                CurrentSpeed = $"{speed*8/1000}";
            }
        }
        public void StartSniffing() {
            var link = CaptureDeviceList.Instance.FirstOrDefault(d =>
            {
                return d.Name.EndsWith(this.Id ?? "");
            }
            );
            if (link == null)
            {
                return;
            }
            this.SniffingStartTimeMilliSeconds = Convert.ToDouble(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            link.OnPacketArrival += _handler_append_packet_to_ui;
            IsSniffing = true;
        }
        private void _handler_append_packet_to_ui(object sender, PacketCapture packet)
        {
            var Data = packet.Data;
            var Packet = ParsingData(Data);
            if (Packet == null) return;
            Debug.WriteLine(Packet?.Protocol);
            if (Packet != null) {
                PacketReceived?.Invoke(Packet);
            }
        }
        public void StopSniffing()
        {
            var link = CaptureDeviceList.Instance.FirstOrDefault(d =>
            {
                return d.Name.EndsWith(this.Id ?? "");
            }
            );
            if (link == null)
            {
                return;
            }
            link.OnPacketArrival -= _handler_append_packet_to_ui;
            IsSniffing = false;
        }
        public NetworkPacket? ParsingData(ReadOnlySpan<byte> PacketData) {
            var packet = ParserL2.Parse(new(PacketData.ToArray())) with { CaptureTime = (Convert.ToDouble(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) - SniffingStartTimeMilliSeconds)/1000 };
            return packet ?? null;
        }
        public void SavePacketsToFile(string output_file, IEnumerable<byte[]> packet) {
            using var writer = new CaptureFileWriterDevice(output_file.ToString(), mode: FileMode.Create);
            writer.Open();
            foreach (var packet_entity in packet) {
                var bytes = packet_entity;
                writer.Write(bytes);
            }
            writer.Close();
        }
        public void SavePacketsToFile() {
            throw new NotImplementedException();
        }
    }
}

