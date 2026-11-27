using LaserHMI.Models;
using System;

namespace LaserHMI.Services
{
    public class MockFetchLog : IFetchLog
    {
        public event Action<LogInfo> OnLogReceived;

        public void SendFetchCmd(string cmd)
        {
            LogType type = LogType.Info;

            if (cmd.Contains("报警") || cmd.Contains("故障") || cmd.Contains("异常"))
            {
                type = LogType.Fault; 
            }
            else if (cmd.Contains("偏高") || cmd.Contains("警告") || cmd.Contains("注意"))
            {
                type = LogType.Warning; 
            }

            OnLogReceived?.Invoke(new LogInfo { Type = type, Message = $"指令已下发: {cmd}" });
        }
    }
}
