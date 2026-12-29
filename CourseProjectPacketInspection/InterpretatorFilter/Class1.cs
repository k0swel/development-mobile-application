using NetworkInspector.Core;
using NetworkInspector.Core.Ids;
using NetworkInspector.Filter;
using NetworkInspector.Filter.Errors;
using NetworkInspector.Protocols;
using System.Diagnostics;
using System.Linq.Expressions;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InterpretatorFilter
{
    public class NetworkFilter : IDisposable
    {
        private Stack stack { get; set; }
        private Filter _filter { get; set; }
        public NetworkFilter(string _filter_text) {
            var builder = new StackBuilder(
                new NetworkInspector.Settings.SettingsManager(),
                new FrameInterfaceRegistry());
            builder.RegisterStandardProtocols();
            stack = builder.Build();
            var options = new FilterCompileOptions() { EnableMatchCache = false };
            var result = Filter.Compile(_filter_text, stack, options);
            var filter_result = result.TryGetValue(out Filter filter);
            var error_result = result.TryGetError(out FilterError error);
            if (filter_result == false && error_result == true)
            {
                throw new InterpretatorFilter.FitlerErrors(error.Kind, error.Message);
            }
            _filter = filter;
        }

        public bool IsMatch(string expression, byte[] packet)
        {
            Frame frame = Frame.Create(
                new NetworkInspector.Core.Ids.FrameId(0),
                new NetworkInspector.Values.Timestamp(0),
                packet,
                LinkType.Ethernet,
                FrameInterfaceId.Invalid,
                stack.FrameInterfaceRegistry).Value;

            ParseOptions options = new(); 
            if (!Packet.TryParse(new PacketId(0), stack, frame, in options,
                    out Packet? niPacket, out ParseFailure failure)
                || niPacket is null)
            {
                Debug.WriteLine($"Parse failed: {failure}"); return false;
            }
            if (!_filter.TryIsMatch(niPacket, out bool result, out FilterError? failure2))
            {
                throw new InterpretatorFilter.FitlerErrors(failure2.Kind, failure2.Message);
            }

            return result;
        }

        public void Dispose()
        {
            stack.Dispose();
        }
    }
}