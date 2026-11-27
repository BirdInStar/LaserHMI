using System;

namespace LaserHMI.Models
{
    public class SerialConfig : IConnectionConfig
    {
        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 115200;
        public int DataBits { get; set; } = 8;
        public string Description => $"串口: {PortName} ({BaudRate})";
    }
}
