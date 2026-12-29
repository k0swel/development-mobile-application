using PacketDotNet;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using static SharpPcap.LibPcap.Sockaddr;

namespace Network.L3.ARP
{
    public record HardwareAddress {
        byte[] _address;
        public HardwareAddress(ReadOnlyMemory<byte> AddressByte) {
            _address = AddressByte.ToArray();
        }
        public sealed override string ToString()
        {
            string text = "";
            foreach (byte byte_es in _address)
            {
                if (text == "") text = $"{byte_es:X2}";
                else text = $"{text}:{byte_es:X2}";
            }
            return text;
        }
    }
    public record ProtocolAddress
    {
        byte[] _address;
        public ProtocolAddress(ReadOnlyMemory<byte> AddressByte) {
            _address = AddressByte.ToArray();
        }
        public sealed override string ToString()
        {
            string text = "";
            foreach (byte byte_es in _address)
            {
                if (text == "") { text = $"{byte_es}"; }
                else text = $"{text}.{byte_es}";
            }
            return text;
        }
    }
    public record ARPL3: IL3Packet
    {
        public  HardwareTypes HardwareType { get; set; }
        public ProtocolTypes ProtocolType { get; set; } // протокол type внутри арп пакета
        public byte HardwareSize { get; set; }
        public byte ProtocolSize { get; set; }
        public Opcodes Opcode { get; set; }
        public HardwareAddress SenderHardwareAddress { get; set; }
        public ProtocolAddress SenderProtocolAddress { get; set; }
        public HardwareAddress TargetHardwareAddress { get; set; }
        public ProtocolAddress TargetProtocolAddress { get; set; }
        private ReadOnlyMemory<byte> _header_data;
        public  ReadOnlyMemory<byte> HeaderData { get => _header_data; }
        private ReadOnlyMemory<byte> _payload_data;
        public  ReadOnlyMemory<byte>? PayloadData { get => _payload_data; }
        public ProtocolType? Protocol { get; init; } = null; // протокол нижележащий
        public EthernetType ProtocolBase { get; init; } // протокол непосредственно этой записи
        public string SourceAddress { get; set; }
        public string DestinationAddress { get; set; }

        public ARPL3(ReadOnlySpan<byte> headerData, ReadOnlySpan<byte> payloadData) {
            ushort hardware_type = BinaryPrimitives.ReadUInt16BigEndian(headerData.Slice(0, 2));
            ushort protocol_type = BinaryPrimitives.ReadUInt16BigEndian(headerData.Slice(2, 2));
            byte hardware_size = headerData[4];
            byte protocol_size = headerData[5];
            ushort opcode = BinaryPrimitives.ReadUInt16BigEndian(headerData.Slice(6, 2));
            //Opcodes opcode = Enum.IsDefined(typeof(Opcodes), BinaryPrimitives.ReadUInt16BigEndian(Data.Slice(6, 2))) ? (Opcodes)BinaryPrimitives.ReadUInt16BigEndian(Data.Slice(6, 2)) : throw new Exception("Неизвестный Opcode");
            byte[] sender_hardware_address = headerData.Slice(8, hardware_size).ToArray();
            byte[] sender_protocol_address = headerData.Slice(8+hardware_size, protocol_size).ToArray();
            byte[] target_hardware_address = headerData.Slice(8 + hardware_size+protocol_size, hardware_size).ToArray();
            byte[] target_protocol_address = headerData.Slice(8 + hardware_size + protocol_size+hardware_size, protocol_size).ToArray();
            //-
            HardwareType = Enum.IsDefined(typeof(HardwareTypes), hardware_type) ? (HardwareTypes)hardware_type : throw new Exception("Неизвестный Hardware Type");
            ProtocolType = Enum.IsDefined(typeof(ProtocolTypes), protocol_type) ? (ProtocolTypes)protocol_type : throw new Exception("Неизвестный Protocol Type");
            HardwareSize = hardware_size;
            ProtocolSize = protocol_size;
            Opcode = Enum.IsDefined(typeof(Opcodes), opcode) ? (Opcodes)opcode : throw new Exception("Неизвестный Opcode");
            SenderHardwareAddress = new(sender_hardware_address);
            SenderProtocolAddress = new(sender_protocol_address);
            TargetHardwareAddress = new(target_hardware_address);
            TargetProtocolAddress = new(target_protocol_address);
            // -
            _header_data = headerData.ToArray();
            _payload_data = payloadData.ToArray();
            // -
            ProtocolBase = EthernetType.Arp;
            //-

        }
    }
}
