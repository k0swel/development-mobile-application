using Network;
using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;
            foreach (var device in NetworkDeviceDiscover.GetAllNetworkDevices()) {
                Console.WriteLine(device.ToString());
            }
        }
    }
}
