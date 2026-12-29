using App.Controls;
using App.Model;
using App.utils;
using App.View;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InterpretatorFilter;
using Network;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
namespace App.ViewModel
{
    public partial class PacketAnalyzerViewModule: INotifyPropertyChanged, IDisposable
    {
        public System.Windows.Input.ICommand AboutCommand { get; } = new Command(AboutProgram.ShowWindow);
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? property = null) {
            PropertyChanged?.Invoke(this, new(property));
        }

        private ObservableCollection<NetworkPacketViewModel> _packets = new();
        public INetworkDevice? SelectedDevice { get; set; }
        public PacketAnalyzer View { get; init; }
        private PacketAnalyzerModel Model { get; init; }

        public ObservableCollection<NetworkPacketViewModel> Packets { get { return _packets; } set { if (_packets == value) return; _packets = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Packets))); } }
        public IReadOnlyList<string> Operators { get; set; } = new[] { "arp", "tcp", "udp", "ip.src", "ip.dst", "tcp.port", "dns", "http", "tls", "eth.addr", "tcp.srcport", "tcp.dstport", "icmp" };
        public PacketAnalyzerViewModule(INetworkDevice selected_device, PacketAnalyzer view) {
            SelectedDevice = selected_device;
            View = view;
            Model = new(this);
        }
        public PacketAnalyzerViewModule(IReadOnlyList<NetworkPacket> packets, PacketAnalyzer view)
        {
            View = view;
            Model = new(this);
            _packets = new(packets.Select((packet, index) =>
                new NetworkPacketViewModel(packet, (uint)index + 1, this)));
        }

        public void StartSniffing() {
            if (SelectedDevice is null) return;
            SelectedDevice.PacketReceived += _new_packet_come_in;
            SelectedDevice.StartSniffing();
        }

        private void _new_packet_come_in(NetworkPacket packet)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                var row = new NetworkPacketViewModel(packet, (uint)Packets.Count + 1, this);
                Packets.Add(row);
                if (_filtered != null && _matches?.Invoke(row) == true)
                    _filtered.Add(row);
            });
        }

        private NetworkFilter? _filter;
        private Predicate<NetworkPacketViewModel>? _matches;
        private ObservableCollection<NetworkPacketViewModel>? _filtered;
        public ObservableCollection<NetworkPacketViewModel> VisiblePackets => _filtered ?? Packets;

        [RelayCommand]
        private void ApplyFilter(string? expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                CancelFilter();
                return;
            }

            var text = expression.Trim();
            NetworkFilter? next = null;
            try
            {
                Predicate<NetworkPacketViewModel> matches;
                if (text.Equals("icmp", StringComparison.OrdinalIgnoreCase))
                    matches = packet => packet.IsIcmpV4;
                else
                {
                    next = new NetworkFilter(text);
                    matches = packet => next.IsMatch(text, packet.RawPacket);
                }

                var rows = new ObservableCollection<NetworkPacketViewModel>(Packets.Where(p => matches(p)));
                _filter?.Dispose();
                _filter = next;
                _matches = matches;
                _filtered = rows;
                OnPropertyChanged(nameof(VisiblePackets));
            }
            catch (FitlerErrors)
            {
                next?.Dispose();
                (View.FindByName("InputField") as Controls.FilterInput)?.SetWarningBorder();
            }
        }

        [RelayCommand]
        private void CancelFilter()
        {
            _matches = null;
            _filter?.Dispose();
            _filter = null;
            _filtered = null;
            OnPropertyChanged(nameof(VisiblePackets));
        }

        [RelayCommand]
        private async Task SavePacketsToFile(IEnumerable<NetworkPacket> packets)
        {
            if (SelectedDevice is null) return;
            var path = await Model.ChoosePathForPacketDump();
            if (string.IsNullOrWhiteSpace(path)) return;
            SelectedDevice.SavePacketsToFile(path, Packets.Select((NetworkPacketViewModel packet_vm) => packet_vm.RawPacket));
        }
        private HexSymbol? _hoveredByte;

        [RelayCommand]
        private void MouseOverHexSymbol(HexSymbol? symbol)
        {
            if (ReferenceEquals(_hoveredByte, symbol)) return;
            if (_hoveredByte != null) _hoveredByte.IsHovered = false;
            _hoveredByte = symbol;
            if (symbol != null) symbol.IsHovered = true;
        }
        public void Dispose() {
            if (SelectedDevice != null)
            {
                SelectedDevice.PacketReceived -= _new_packet_come_in;
                SelectedDevice.StopSniffing();
            }
            _matches = null;
            _filter?.Dispose();
            Debug.WriteLine("Структура viewModel УНИЧТОЖЕНА!!");
        }
    }
}
