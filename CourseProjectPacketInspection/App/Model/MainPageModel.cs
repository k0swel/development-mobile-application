using System;
using System.Collections.Generic;
using System.Text;

namespace App.Model
{
    public class MainPageModel
    {

        public async Task<string?> ChooseFileForPacketDump()
        {
#if WINDOWS
            var types = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>> { [DevicePlatform.WinUI] = new[] { ".pcap" } });
            FileResult? targetFile = await FilePicker.Default.PickAsync(new PickOptions() { FileTypes = types, PickerTitle = "Выберите pcap файл для анализа пакетов" });
            return targetFile?.FullPath;
#else
            return null;
#endif
        }
    }
}
