using System;

namespace LaserHMI.Models
{
    public class TcpConfig : IConnectionConfig
    {
        public string IpAddress { get; set; } = "192.168.1.100";
        public int Port { get; set; } = 5000;
        public string Description => $"TCP: {IpAddress}:{Port}";
    }
}
