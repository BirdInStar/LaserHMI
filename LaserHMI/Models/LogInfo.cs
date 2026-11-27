using System;

namespace LaserHMI.Models
{
    public enum LogType { Info, Warning, Fault }
    public class LogInfo
    {
        public DateTime Time { get; set; } = DateTime.Now;
        public LogType Type { get; set; }
        public string Message { get; set; }
    }
}
