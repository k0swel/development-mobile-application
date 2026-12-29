namespace Network.L3.ARP
{
    // https://www.iana.org/assignments/ieee-802-numbers/ieee-802-numbers.xhtml
    public enum ProtocolTypes : ushort
    {
        IPV4 = 0x0800,
        ARP = 0x0806,
        RARP = 0x8035,
        IPV6 = 0x86DD,

        PROFINET = 0x8892,       
        ETHERCAT = 0x88A4,        
        ETHERNET_IP = 0x80E1,      
        MODBUS_TCP = 0x0800,       
        POWERLINK = 0x88AB,       
        CC_LINK_IE = 0x8892,    

        TSN_8021Q = 0x8100,      
        TSN_8021Q_S = 0x88A8,      
        PTP_1588 = 0x88F7,         
        MVRP_8021Q = 0x88F5,       
        MMRP_8021Q = 0x88F6,     
        LLDP_8021AB = 0x88CC,       
        MACSEC_8021AE = 0x88E5,     

        MPLS_UNICAST = 0x8847,
        MPLS_MULTICAST = 0x8848,
        TRILL = 0x22F3,
        L2_IS_IS = 0x22F4,
        NSH = 0x894F,               
        TRANSPARENT_ETHERNET_BRIDGING = 0x6558,

        PPPOE_DISCOVERY = 0x8863,
        PPPOE_SESSION = 0x8864,
        PPP = 0x880B,
        RAW_FRAME_RELAY = 0x6559,

        EAPOL_8021X = 0x888E,    
        EPON_8023 = 0x8808,
        SLOW_PROTOCOLS = 0x8809,   
        GSMP = 0x880C,

        LOOPBACK = 0x9000,
        ATOMICS = 0x86DF,
        MCAP = 0x8861,
        HIPPI_FP = 0x8180,
        HIPPI_ST = 0x8181,

        LOCAL_EXPERIMENTAL_1 = 0x88B5,
        LOCAL_EXPERIMENTAL_2 = 0x88B6,
        OUI_EXTENDED = 0x88B7,

        RESERVED_MAX = 0xFFFF
    }
}