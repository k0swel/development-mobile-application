using System;
using System.Collections.Generic;
using System.Text;
using System.Net.NetworkInformation;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace Network
{
    public static class NetworkDeviceDiscover
    {
        public static List<NetworkDevice> GetAllNetworkDevices(bool only_with_ip = false)
        {
            NetworkInterface[] adapters = NetworkInterface.GetAllNetworkInterfaces();

            List<NetworkDevice> adapters_my_struct = new List<NetworkDevice>(adapters.Length);

            foreach (NetworkInterface device in adapters)
            {
                IPInterfaceProperties ip_properties = device.GetIPProperties();
                PhysicalAddress mac_address = device.GetPhysicalAddress();
                if (only_with_ip == true)
                {
                    if (ip_properties.UnicastAddresses.Count > 0)
                    {
                        adapters_my_struct.Add(new NetworkDevice(name: device.Name, mac: mac_address,
                        id: device.Id,
                        ip_addresses: ip_properties.UnicastAddresses,
                        dns_server: ip_properties.DnsAddresses,
#if !MACOS
                        dhcp_server: !OperatingSystem.IsMacOS() ? ip_properties.DhcpServerAddresses : null));
#endif
                    }
                    continue;
                }
                else
                {
                    adapters_my_struct.Add(new NetworkDevice(name: device.Name, mac: mac_address,
                       id: device.Id,
                       ip_addresses: ip_properties.UnicastAddresses,
                       dns_server: ip_properties.DnsAddresses,
#if !MACOS
                       dhcp_server: !OperatingSystem.IsMacOS() ? ip_properties.DhcpServerAddresses : null));
#endif
                    continue;
                }
            }
            return adapters_my_struct;
        }
    }
}
