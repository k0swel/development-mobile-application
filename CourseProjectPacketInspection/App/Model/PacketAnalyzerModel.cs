using App.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
#if WINDOWS
using Windows.Storage.Pickers;
#endif
namespace App.Model
{
    internal class PacketAnalyzerModel
    {
        private PacketAnalyzerViewModule viewmodule;
        public PacketAnalyzerModel(PacketAnalyzerViewModule vm) {
            viewmodule = vm;
        }
        public async Task<string?> ChoosePathForPacketDump() {
#if WINDOWS
            if (viewmodule.View.Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window window)
                return null;

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
            if (hwnd == IntPtr.Zero) return null;

            var picker = new FileSavePicker { SuggestedFileName = "packet_dump" };
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
            picker.FileTypeChoices.Add("PCAP file", new List<string> { ".pcap" });
            var targetFile = await picker.PickSaveFileAsync();
            return targetFile?.Path;
#else
            return null;
#endif
        }
    }
}
