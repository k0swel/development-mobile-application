using App.Model;
using App.View;
using CommunityToolkit.Mvvm.Input;
using Network;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows.Input;

namespace App.ViewModel
{
    public partial class MainPageViewModel: INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<NetworkDevice> NetworkDevices { get; } = new(NetworkDeviceDiscover.GetAllNetworkDevices(only_with_ip: true)); // инициализируем список текущими устройствами, которое доступны в системе
        private NetworkDevice _selected_device;
        public NetworkDevice? SelectedDevice { get { return _selected_device; } set {
                _selected_device = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedDevice)));
                (ContinueCommand as Command)?.ChangeCanExecute();
            } }
        public ICommand AboutCommand { get; }
        public ICommand ContinueCommand { get; set; }
        public MainPage view;
        public MainPageModel Model { get; init; }

        public MainPageViewModel(MainPage page)
        {
            AboutCommand = new Command(AboutProgram.ShowWindow);
            view = page;

            ContinueCommand = new Command(execute: () =>
            {
                var view = new PacketAnalyzer(SelectedDevice) { Title = string.Empty };
                var PacketAnalyzeWindow = new Window(new NavigationPage(view)) { Height = 500, Width = 900, MinimumHeight = 500 , MinimumWidth = 900 };
                PacketAnalyzeWindow.Destroying += (_, _) => { view.Dispose(); };
                Application.Current?.OpenWindow(PacketAnalyzeWindow);
            },
            canExecute: () => { return SelectedDevice != null; }
            );
            Model = new();
        }
        [RelayCommand]
        public async Task OpenFileEventHandler() {
            try
            {
                var path = await Model.ChooseFileForPacketDump();
                if (string.IsNullOrEmpty(path)) return;

                var packets = await Task.Run(() => PcapReader.PcapReader.ReadAll(path));
                var analyzer = new PacketAnalyzer(packets) { Title = string.Empty };

                var window = new Window(new NavigationPage(analyzer))
                {
                    Title = Path.GetFileName(path),
                    Height = 500, Width = 900,
                    MinimumHeight = 500, MinimumWidth = 900
                };
                window.Destroying += (_, _) => analyzer.Dispose();
                Application.Current!.OpenWindow(window);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                await view.DisplayAlertAsync("Не удалось открыть PCAP", ex.Message, "OK");
            }
        }
    }
}
